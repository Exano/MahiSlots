import {
  Engine,
  Scene,
  ArcRotateCamera,
  HemisphericLight,
  PointLight,
  Vector3,
  Color3,
  Color4,
  MeshBuilder,
  StandardMaterial,
  DynamicTexture,
  GlowLayer,
  ParticleSystem,
  DefaultRenderingPipeline,
  type Mesh,
} from '@babylonjs/core';
import type { SymbolType, PaylineResult } from '../types/api';
import { SYMBOL_COLORS } from './symbolColors';
import { drawSymbol } from './symbolRenderer';

const REELS = 5;
const ROWS = 4;
const SYMBOL_SIZE = 1.0;
const REEL_GAP = 0.15;
const ROW_GAP = 0.1;
const CELL_HEIGHT = SYMBOL_SIZE + ROW_GAP;
const BUFFER_ROWS = 3;
const POOL_SIZE = ROWS + BUFFER_ROWS;
const STRIP_HEIGHT = POOL_SIZE * CELL_HEIGHT;   // modular ring circumference
const REEL_STAGGER_MS = 300;
const SPIN_SPEED = 16;
const SPIN_BASE_MS = 800;
const LAND_DURATION_MS = 580;

const ALL_SYMBOLS: SymbolType[] = ['J', 'Q', 'K', 'A', 'Premium1', 'Premium2', 'Premium3', 'Premium4', 'Wild', 'Scatter'];

export interface SlotMachineAPI {
  spinReels: (grid: SymbolType[][], winningPaylines: PaylineResult[], onComplete?: () => void) => void;
  resize: () => void;
  dispose: () => void;
  getReelPositions: () => number[][];
  getConstants: () => { CELL_HEIGHT: number; ROWS: number; POOL_SIZE: number };
}

export function createSlotMachineScene(canvas: HTMLCanvasElement): SlotMachineAPI {
  const engine = new Engine(canvas, true, { preserveDrawingBuffer: true, stencil: true });
  const scene = new Scene(engine);
  scene.clearColor = new Color4(0.02, 0.02, 0.06, 1);

  const camera = new ArcRotateCamera('cam', -Math.PI / 2, Math.PI / 2, 8.5, Vector3.Zero(), scene);

  const hemiLight = new HemisphericLight('hemi', new Vector3(0, 1, 0), scene);
  hemiLight.intensity = 0.55;
  hemiLight.diffuse = new Color3(0.9, 0.9, 1.0);

  const pointLight = new PointLight('point', new Vector3(0, 3, -3), scene);
  pointLight.intensity = 1.0;
  pointLight.diffuse = new Color3(1, 0.95, 0.8);

  const pipeline = new DefaultRenderingPipeline('hdr', true, scene, [camera]);
  pipeline.bloomEnabled = true;
  pipeline.bloomThreshold = 0.6;
  pipeline.bloomWeight = 0.4;
  pipeline.bloomKernel = 64;
  pipeline.fxaaEnabled = true;
  pipeline.chromaticAberrationEnabled = true;
  pipeline.chromaticAberration.aberrationAmount = 0.4;
  pipeline.grainEnabled = true;
  pipeline.grain.intensity = 3;
  pipeline.grain.animated = true;
  pipeline.imageProcessingEnabled = true;
  pipeline.imageProcessing.contrast = 1.15;
  pipeline.imageProcessing.exposure = 1.05;
  pipeline.imageProcessing.vignetteEnabled = true;
  pipeline.imageProcessing.vignetteWeight = 0.25;

  const glowLayer = new GlowLayer('glow', scene, {
    mainTextureFixedSize: 512,
    blurKernelSize: 32,
  });
  glowLayer.intensity = 0.0;

  const cabinet = MeshBuilder.CreateBox('cabinet', { width: 7, height: 5.5, depth: 0.3 }, scene);
  cabinet.position = new Vector3(0, 0, 0.3);
  const cabinetMat = new StandardMaterial('cabinetMat', scene);
  cabinetMat.diffuseColor = new Color3(0.05, 0.03, 0.1);
  cabinetMat.specularColor = new Color3(0.05, 0.05, 0.05);
  cabinet.material = cabinetMat;

  const frame = MeshBuilder.CreateBox('frame', { width: 7.3, height: 5.8, depth: 0.1 }, scene);
  frame.position = new Vector3(0, 0, 0.1);
  const frameMat = new StandardMaterial('frameMat', scene);
  frameMat.diffuseColor = new Color3(0.7, 0.55, 0.1);
  frameMat.emissiveColor = new Color3(0.2, 0.15, 0.03);
  frameMat.specularColor = new Color3(1, 0.9, 0.3);
  frameMat.specularPower = 32;
  frame.material = frameMat;

  // --- Layout constants ---
  const symbolMeshes: Mesh[][] = [];
  const totalWidth = REELS * SYMBOL_SIZE + (REELS - 1) * REEL_GAP;
  const totalHeight = ROWS * SYMBOL_SIZE + (ROWS - 1) * ROW_GAP;
  const startX = -totalWidth / 2 + SYMBOL_SIZE / 2;
  const startY = totalHeight / 2 - SYMBOL_SIZE / 2;
  const topY = startY + BUFFER_ROWS * CELL_HEIGHT; // highest mesh position in the modular ring

  // --- Symbol cell backgrounds (visible rows only) ---
  for (let reel = 0; reel < REELS; reel++) {
    for (let row = 0; row < ROWS; row++) {
      const bg = MeshBuilder.CreatePlane(`bg_${reel}_${row}`, { size: SYMBOL_SIZE * 0.92 }, scene);
      bg.position = new Vector3(
        startX + reel * (SYMBOL_SIZE + REEL_GAP),
        startY - row * CELL_HEIGHT,
        0.18,
      );
      const bgMat = new StandardMaterial(`bgMat_${reel}_${row}`, scene);
      bgMat.diffuseColor = new Color3(0.03, 0.02, 0.06);
      bgMat.specularColor = Color3.Black();
      bgMat.backFaceCulling = false;
      bg.material = bgMat;
    }
  }

  // --- Texture pool: one pre-rendered texture per symbol type (zero alloc during spin) ---
  const texturePool = new Map<SymbolType, DynamicTexture>();
  for (const sym of ALL_SYMBOLS) {
    const tex = new DynamicTexture(`pool_${sym}`, { width: 256, height: 256 }, scene, true);
    const ctx = tex.getContext() as unknown as CanvasRenderingContext2D;
    drawSymbol(ctx, sym, 256);
    tex.update();
    texturePool.set(sym, tex);
  }

  // --- Symbol meshes: POOL_SIZE per reel (ROWS visible + BUFFER_ROWS above mask) ---
  const originalY: number[][] = [];
  for (let reel = 0; reel < REELS; reel++) {
    symbolMeshes[reel] = [];
    originalY[reel] = [];
    for (let i = 0; i < POOL_SIZE; i++) {
      const tile = MeshBuilder.CreatePlane(`sym_${reel}_${i}`, { size: SYMBOL_SIZE * 0.88 }, scene);
      let yPos: number;
      if (i < ROWS) {
        yPos = startY - i * CELL_HEIGHT;
        originalY[reel][i] = yPos;
      } else {
        yPos = startY + (i - ROWS + 1) * CELL_HEIGHT;
      }
      tile.position = new Vector3(
        startX + reel * (SYMBOL_SIZE + REEL_GAP),
        yPos,
        0,
      );
      const mat = new StandardMaterial(`symMat_${reel}_${i}`, scene);
      mat.diffuseColor = new Color3(0.12, 0.12, 0.18);
      mat.specularColor = new Color3(0.2, 0.2, 0.2);
      mat.backFaceCulling = false;
      tile.material = mat;
      symbolMeshes[reel][i] = tile;
    }
  }

  // --- Reel dividers ---
  for (let i = 1; i < REELS; i++) {
    const divX = startX + (i - 1) * (SYMBOL_SIZE + REEL_GAP) + SYMBOL_SIZE / 2 + REEL_GAP / 2;
    const divider = MeshBuilder.CreateBox(`div_${i}`, { width: 0.035, height: totalHeight + 0.3, depth: 0.06 }, scene);
    divider.position = new Vector3(divX, 0, -0.05);
    const divMat = new StandardMaterial(`divMat_${i}`, scene);
    divMat.diffuseColor = new Color3(0.55, 0.45, 0.1);
    divMat.emissiveColor = new Color3(0.35, 0.28, 0.06);
    divMat.specularColor = new Color3(0.9, 0.8, 0.2);
    divider.material = divMat;
  }

  // --- Neon trim ---
  const trimWidth = totalWidth + 0.6;
  for (const yPos of [totalHeight / 2 + 0.35, -totalHeight / 2 - 0.35]) {
    const trim = MeshBuilder.CreateBox(`trim_${yPos > 0 ? 'top' : 'bot'}`, { width: trimWidth, height: 0.05, depth: 0.05 }, scene);
    trim.position = new Vector3(0, yPos, -0.05);
    const trimMat = new StandardMaterial(`trimMat_${yPos > 0 ? 'top' : 'bot'}`, scene);
    trimMat.diffuseColor = new Color3(0.9, 0.75, 0.3);
    trimMat.emissiveColor = new Color3(0.7, 0.55, 0.18);
    trim.material = trimMat;
  }

  // --- Reel overflow masks ---
  const maskWidth = totalWidth + 2;
  const maskHeight = 5;
  const halfSym = SYMBOL_SIZE * 0.88 / 2;
  const reelTop = startY + halfSym + 0.02;
  const reelBot = startY - (ROWS - 1) * CELL_HEIGHT - halfSym - 0.02;
  const maskMat = new StandardMaterial('maskMat', scene);
  maskMat.diffuseColor = new Color3(0.02, 0.02, 0.06);
  maskMat.specularColor = Color3.Black();
  maskMat.emissiveColor = Color3.Black();
  maskMat.disableLighting = true;

  const topMask = MeshBuilder.CreateBox('topMask', { width: maskWidth, height: maskHeight, depth: 1.2 }, scene);
  topMask.position = new Vector3(0, reelTop + maskHeight / 2, -0.5);
  topMask.material = maskMat;

  const botMask = MeshBuilder.CreateBox('botMask', { width: maskWidth, height: maskHeight, depth: 1.2 }, scene);
  botMask.position = new Vector3(0, reelBot - maskHeight / 2, -0.5);
  botMask.material = maskMat;

  engine.runRenderLoop(() => scene.render());

  // --- Zero-alloc helpers (mutate in place, reuse pooled textures) ---

  function applySymbol(mesh: Mesh, symbol: SymbolType) {
    const mat = mesh.material as StandardMaterial;
    const [r, g, b] = SYMBOL_COLORS[symbol] ?? [0.5, 0.5, 0.5];
    mat.diffuseColor.set(r * 0.35, g * 0.35, b * 0.35);
    mat.emissiveColor.set(r * 0.2, g * 0.2, b * 0.2);
    const tex = texturePool.get(symbol)!;
    mat.diffuseTexture = tex;
    mat.emissiveTexture = tex;
  }

  function setGrid(grid: SymbolType[][]) {
    for (let reel = 0; reel < REELS; reel++) {
      for (let row = 0; row < ROWS; row++) {
        if (grid[reel]?.[row] !== undefined) {
          applySymbol(symbolMeshes[reel][row], grid[reel][row]);
        }
      }
    }
  }

  setGrid(createPlaceholderGrid());

  let glowTimeout: ReturnType<typeof setTimeout> | null = null;
  let glowAnimInterval: ReturnType<typeof setInterval> | null = null;
  let activeSpinObserver: ReturnType<typeof scene.onBeforeRenderObservable.add> | null = null;

  // --- Pre-allocated per-reel scroll state (reused across spins, zero GC) ---
  const scrollOffsets = new Float64Array(REELS);
  const prevRawPos: Float64Array[] = Array.from({ length: REELS }, () => new Float64Array(POOL_SIZE));

  function spinReels(grid: SymbolType[][], winningPaylines: PaylineResult[], onComplete?: () => void) {
    // Reset glow
    glowLayer.intensity = 0;
    glowLayer.customEmissiveColorSelector = undefined;
    if (glowTimeout) { clearTimeout(glowTimeout); glowTimeout = null; }
    if (glowAnimInterval) { clearInterval(glowAnimInterval); glowAnimInterval = null; }

    if (activeSpinObserver) {
      scene.onBeforeRenderObservable.remove(activeSpinObserver);
      activeSpinObserver = null;
    }

    // Initialise scroll state & apply random textures to every pool mesh
    for (let reel = 0; reel < REELS; reel++) {
      scrollOffsets[reel] = 0;
      for (let i = 0; i < POOL_SIZE; i++) {
        const rawPos = i * CELL_HEIGHT;
        symbolMeshes[reel][i].position.y = topY - rawPos;
        prevRawPos[reel][i] = rawPos;
        applySymbol(symbolMeshes[reel][i], ALL_SYMBOLS[Math.floor(Math.random() * ALL_SYMBOLS.length)]);
      }
    }

    // ---------------------------------------------------------------
    // UNIFIED MODULAR APPROACH: Both scrolling AND landing use the
    // same position formula:
    //   rawPos = (index * CELL_HEIGHT + scrollOffset) % STRIP_HEIGHT
    //   meshY  = topY - rawPos
    //
    // Landing simply decelerates scrollOffset to an aligned target
    // via cubic ease-out. There is NEVER a teleport or phase break.
    // Gaps are mathematically impossible.
    // ---------------------------------------------------------------

    type ReelPhase = 'scrolling' | 'landing' | 'done';
    interface ReelState {
      phase: ReelPhase;
      stopTime: number;
      landStartTime: number;
      landStartOffset: number;
      landTargetOffset: number;
      landDurationMs: number;
    }

    const spinStartTime = performance.now();
    const reelStates: ReelState[] = Array.from({ length: REELS }, (_, reel) => ({
      phase: 'scrolling' as ReelPhase,
      stopTime: spinStartTime + SPIN_BASE_MS + reel * REEL_STAGGER_MS,
      landStartTime: 0,
      landStartOffset: 0,
      landTargetOffset: 0,
      landDurationMs: LAND_DURATION_MS,
    }));

    // Single observer — handles scrolling AND landing for all reels
    activeSpinObserver = scene.onBeforeRenderObservable.add(() => {
      const dt = engine.getDeltaTime() / 1000;
      const now = performance.now();
      let allDone = true;

      for (let reel = 0; reel < REELS; reel++) {
        const state = reelStates[reel];

        if (state.phase === 'done') continue;
        allDone = false;

        if (state.phase === 'scrolling') {
          scrollOffsets[reel] += SPIN_SPEED * dt;

          // Transition to landing when scheduled time arrives
          if (now >= state.stopTime) {
            state.phase = 'landing';
            state.landStartTime = now;
            state.landStartOffset = scrollOffsets[reel];

            // Find nearest aligned target: offset where mesh i maps to row i
            // Alignment: targetOffset % STRIP_HEIGHT === BUFFER_ROWS * CELL_HEIGHT
            const alignValue = BUFFER_ROWS * CELL_HEIGHT;
            const rem = scrollOffsets[reel] % STRIP_HEIGHT;
            let aligned = scrollOffsets[reel] - rem + alignValue;
            if (aligned <= scrollOffsets[reel]) aligned += STRIP_HEIGHT;
            state.landTargetOffset = aligned;

            const dist = state.landTargetOffset - state.landStartOffset;
            // Dynamic duration: cubic ease-out f'(0)=3 → v₀ = dist*3/duration
            // Match scrolling speed so the transition is seamless
            state.landDurationMs = Math.max(LAND_DURATION_MS, (dist * 3000) / SPIN_SPEED);

            // Apply final symbols NOW while scroll is still fast (swap is imperceptible).
            // At the aligned target, mesh i maps directly to row i.
            for (let row = 0; row < ROWS; row++) {
              applySymbol(symbolMeshes[reel][row], grid[reel][row]);
            }
          }

          // Modular positioning + symbol recycling on wrap
          for (let i = 0; i < POOL_SIZE; i++) {
            const rawPos = (i * CELL_HEIGHT + scrollOffsets[reel]) % STRIP_HEIGHT;
            symbolMeshes[reel][i].position.y = topY - rawPos;

            if (rawPos < prevRawPos[reel][i] - CELL_HEIGHT * 0.5) {
              applySymbol(
                symbolMeshes[reel][i],
                ALL_SYMBOLS[Math.floor(Math.random() * ALL_SYMBOLS.length)],
              );
            }
            prevRawPos[reel][i] = rawPos;
          }
        } else if (state.phase === 'landing') {
          const elapsed = now - state.landStartTime;
          const t = Math.min(elapsed / state.landDurationMs, 1);
          const eased = 1 - Math.pow(1 - t, 3);

          // Ease the offset — same modular formula, no teleporting
          scrollOffsets[reel] =
            state.landStartOffset + (state.landTargetOffset - state.landStartOffset) * eased;

          for (let i = 0; i < POOL_SIZE; i++) {
            const rawPos = (i * CELL_HEIGHT + scrollOffsets[reel]) % STRIP_HEIGHT;
            symbolMeshes[reel][i].position.y = topY - rawPos;
          }

          if (t >= 1) {
            state.phase = 'done';

            // Snap to exact aligned offset
            scrollOffsets[reel] = state.landTargetOffset;
            for (let i = 0; i < POOL_SIZE; i++) {
              const rawPos = (i * CELL_HEIGHT + state.landTargetOffset) % STRIP_HEIGHT;
              symbolMeshes[reel][i].position.y = topY - rawPos;
            }

            // Per-reel gold flash (display meshes only)
            for (let r = 0; r < ROWS; r++) {
              const mat = symbolMeshes[reel][r].material as StandardMaterial;
              const origR = mat.emissiveColor.r;
              const origG = mat.emissiveColor.g;
              const origB = mat.emissiveColor.b;
              mat.emissiveColor.set(1.0, 0.9, 0.5);
              setTimeout(() => { mat.emissiveColor.set(origR, origG, origB); }, 100);
            }
          }
        }
      }

      if (allDone) {
        scene.onBeforeRenderObservable.remove(activeSpinObserver!);
        activeSpinObserver = null;

        highlightWins(symbolMeshes, winningPaylines, glowLayer);

        if (winningPaylines.length > 0) {
          const totalWin = winningPaylines.reduce((sum, p) => sum + p.amount, 0);
          emitWinParticles(scene, totalWin > 500 ? 'big' : 'small');
        }

        onComplete?.();
      }
    });
  }

  function resize() {
    engine.resize();
  }

  function dispose() {
    if (glowTimeout) clearTimeout(glowTimeout);
    if (glowAnimInterval) clearInterval(glowAnimInterval);
    if (activeSpinObserver) scene.onBeforeRenderObservable.remove(activeSpinObserver);
    for (const tex of texturePool.values()) tex.dispose();
    texturePool.clear();
    engine.stopRenderLoop();
    scene.dispose();
    engine.dispose();
  }

  function highlightWins(meshes: Mesh[][], paylines: PaylineResult[], glow: GlowLayer) {
    if (paylines.length === 0) return;

    const winMeshes = new Set<Mesh>();
    for (const payline of paylines) {
      for (const pos of payline.positions) {
        const [reel, row] = pos;
        if (reel < REELS && row < ROWS) {
          winMeshes.add(meshes[reel][row]);
        }
      }
    }

    glow.customEmissiveColorSelector = (mesh, _subMesh, _material, result) => {
      if (winMeshes.has(mesh as Mesh)) {
        result.set(1, 0.85, 0.3, 1);
      } else {
        result.set(0, 0, 0, 0);
      }
    };

    let glowPhase = 0;
    glow.intensity = 0.8;
    glowAnimInterval = setInterval(() => {
      glowPhase += 0.1;
      glow.intensity = 0.4 + 0.4 * (0.5 + 0.5 * Math.sin(glowPhase));
    }, 16);

    glowTimeout = setTimeout(() => {
      if (glowAnimInterval) { clearInterval(glowAnimInterval); glowAnimInterval = null; }
      glow.intensity = 0;
      glow.customEmissiveColorSelector = undefined;
    }, 2500);
  }

  function getReelPositions(): number[][] {
    return symbolMeshes.map(reel => reel.map(mesh => mesh.position.y));
  }

  function getConstants() {
    return { CELL_HEIGHT, ROWS, POOL_SIZE };
  }

  return { spinReels, resize, dispose, getReelPositions, getConstants };
}


function emitWinParticles(scene: Scene, intensity: 'small' | 'big') {
  const count = intensity === 'big' ? 500 : 150;
  const ps = new ParticleSystem('winParticles', count, scene);

  const particleTex = new DynamicTexture('particleTex', { width: 16, height: 16 }, scene, false);
  const pCtx = particleTex.getContext() as unknown as CanvasRenderingContext2D;
  const radGrad = pCtx.createRadialGradient(8, 8, 0, 8, 8, 8);
  radGrad.addColorStop(0, 'rgba(255,255,255,1)');
  radGrad.addColorStop(0.5, 'rgba(255,255,200,0.8)');
  radGrad.addColorStop(1, 'rgba(255,200,0,0)');
  pCtx.fillStyle = radGrad;
  pCtx.fillRect(0, 0, 16, 16);
  particleTex.update();
  ps.particleTexture = particleTex;

  ps.emitter = new Vector3(0, 0.5, -0.5);
  ps.minEmitBox = new Vector3(-2, -0.5, 0);
  ps.maxEmitBox = new Vector3(2, 0.5, 0);

  ps.color1 = new Color4(1, 0.9, 0.3, 1);
  ps.color2 = new Color4(1, 0.7, 0.1, 1);
  ps.colorDead = new Color4(1, 0.4, 0, 0);

  ps.minSize = 0.06;
  ps.maxSize = intensity === 'big' ? 0.2 : 0.12;
  ps.minLifeTime = 1.0;
  ps.maxLifeTime = 2.0;
  ps.emitRate = intensity === 'big' ? 300 : 100;
  ps.gravity = new Vector3(0, -2.5, 0);
  ps.direction1 = new Vector3(-3, 5, -1);
  ps.direction2 = new Vector3(3, 8, 1);
  ps.minEmitPower = 1.5;
  ps.maxEmitPower = intensity === 'big' ? 4 : 2.5;
  ps.updateSpeed = 0.01;
  ps.blendMode = ParticleSystem.BLENDMODE_ADD;

  ps.start();

  setTimeout(() => {
    ps.stop();
    setTimeout(() => {
      ps.dispose();
      particleTex.dispose();
    }, 2500);
  }, intensity === 'big' ? 3500 : 2000);
}

function createPlaceholderGrid(): SymbolType[][] {
  const grid: SymbolType[][] = [];
  for (let reel = 0; reel < REELS; reel++) {
    grid[reel] = [];
    for (let row = 0; row < ROWS; row++) {
      grid[reel][row] = ALL_SYMBOLS[(reel * ROWS + row) % ALL_SYMBOLS.length];
    }
  }
  return grid;
}
