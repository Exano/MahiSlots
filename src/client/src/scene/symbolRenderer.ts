import type { SymbolType } from '../types/api';

/**
 * Draws a premium slot machine symbol on a 2D canvas context.
 * Each symbol is rendered at the given size (typically 256x256)
 * with gradients, shadows, and detailed iconography.
 */
export function drawSymbol(ctx: CanvasRenderingContext2D, symbol: SymbolType, size: number): void {
  const s = size;
  const cx = s / 2;
  const cy = s / 2;

  // Dark rounded-rect background with subtle color tint
  ctx.clearRect(0, 0, s, s);
  drawRoundedRect(ctx, 4, 4, s - 8, s - 8, 20);
  const bgGrad = ctx.createLinearGradient(0, 0, 0, s);
  bgGrad.addColorStop(0, '#1e1e35');
  bgGrad.addColorStop(1, '#0f0f22');
  ctx.fillStyle = bgGrad;
  ctx.fill();

  // Draw icon based on symbol type
  switch (symbol) {
    case 'J': drawDiamond(ctx, cx, cy, s); break;
    case 'Q': drawCrown(ctx, cx, cy, s); break;
    case 'K': drawShield(ctx, cx, cy, s); break;
    case 'A': drawAceSpade(ctx, cx, cy, s); break;
    case 'Premium1': drawGoldBar(ctx, cx, cy, s); break;
    case 'Premium2': drawEmerald(ctx, cx, cy, s); break;
    case 'Premium3': drawLucky7(ctx, cx, cy, s); break;
    case 'Premium4': drawRubyHeart(ctx, cx, cy, s); break;
    case 'Wild': drawWildStar(ctx, cx, cy, s); break;
    case 'Scatter': drawBonusCoin(ctx, cx, cy, s); break;
  }

  // Bold border glow — thicker, brighter for visibility
  const glowColor = GLOW_COLORS[symbol];
  drawRoundedRect(ctx, 4, 4, s - 8, s - 8, 20);
  ctx.strokeStyle = glowColor;
  ctx.lineWidth = 3;
  ctx.shadowColor = glowColor;
  ctx.shadowBlur = 14;
  ctx.stroke();
  ctx.shadowBlur = 0;

  // Second pass for extra glow punch
  drawRoundedRect(ctx, 6, 6, s - 12, s - 12, 18);
  ctx.strokeStyle = glowColor;
  ctx.lineWidth = 1;
  ctx.globalAlpha = 0.4;
  ctx.shadowColor = glowColor;
  ctx.shadowBlur = 20;
  ctx.stroke();
  ctx.shadowBlur = 0;
  ctx.globalAlpha = 1.0;
}

const GLOW_COLORS: Record<SymbolType, string> = {
  J: '#4488ff',
  Q: '#cc44ff',
  K: '#44cc44',
  A: '#ff4444',
  Premium1: '#ffd700',
  Premium2: '#00e5cc',
  Premium3: '#ff8800',
  Premium4: '#cc0066',
  Wild: '#ffffff',
  Scatter: '#ff44cc',
};

function drawRoundedRect(ctx: CanvasRenderingContext2D, x: number, y: number, w: number, h: number, r: number) {
  ctx.beginPath();
  ctx.moveTo(x + r, y);
  ctx.lineTo(x + w - r, y);
  ctx.quadraticCurveTo(x + w, y, x + w, y + r);
  ctx.lineTo(x + w, y + h - r);
  ctx.quadraticCurveTo(x + w, y + h, x + w - r, y + h);
  ctx.lineTo(x + r, y + h);
  ctx.quadraticCurveTo(x, y + h, x, y + h - r);
  ctx.lineTo(x, y + r);
  ctx.quadraticCurveTo(x, y, x + r, y);
  ctx.closePath();
}

// --- J: Blue Diamond Gem ---
function drawDiamond(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  const r = s * 0.3;
  ctx.save();

  // Main diamond shape
  ctx.beginPath();
  ctx.moveTo(cx, cy - r);
  ctx.lineTo(cx + r, cy);
  ctx.lineTo(cx, cy + r);
  ctx.lineTo(cx - r, cy);
  ctx.closePath();

  const grad = ctx.createLinearGradient(cx - r, cy - r, cx + r, cy + r);
  grad.addColorStop(0, '#2266dd');
  grad.addColorStop(0.4, '#55aaff');
  grad.addColorStop(0.6, '#3388ee');
  grad.addColorStop(1, '#1144aa');
  ctx.fillStyle = grad;
  ctx.shadowColor = '#4488ff';
  ctx.shadowBlur = 12;
  ctx.fill();
  ctx.shadowBlur = 0;

  // Facet lines
  ctx.strokeStyle = 'rgba(255,255,255,0.3)';
  ctx.lineWidth = 1.5;
  ctx.beginPath();
  ctx.moveTo(cx - r * 0.5, cy - r * 0.3);
  ctx.lineTo(cx, cy - r);
  ctx.lineTo(cx + r * 0.5, cy - r * 0.3);
  ctx.stroke();
  ctx.beginPath();
  ctx.moveTo(cx - r * 0.5, cy - r * 0.3);
  ctx.lineTo(cx, cy + r);
  ctx.stroke();
  ctx.beginPath();
  ctx.moveTo(cx + r * 0.5, cy - r * 0.3);
  ctx.lineTo(cx, cy + r);
  ctx.stroke();

  // White highlight
  ctx.beginPath();
  ctx.moveTo(cx - r * 0.15, cy - r * 0.6);
  ctx.lineTo(cx + r * 0.1, cy - r * 0.35);
  ctx.lineTo(cx - r * 0.05, cy - r * 0.25);
  ctx.closePath();
  ctx.fillStyle = 'rgba(255,255,255,0.5)';
  ctx.fill();

  ctx.restore();
}

// --- Q: Purple Crown ---
function drawCrown(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  const w = s * 0.55;
  const h = s * 0.4;
  ctx.save();

  // Crown body
  ctx.beginPath();
  ctx.moveTo(cx - w / 2, cy + h * 0.3);
  ctx.lineTo(cx - w / 2, cy - h * 0.1);
  ctx.lineTo(cx - w * 0.25, cy + h * 0.05);
  ctx.lineTo(cx, cy - h * 0.5);
  ctx.lineTo(cx + w * 0.25, cy + h * 0.05);
  ctx.lineTo(cx + w / 2, cy - h * 0.1);
  ctx.lineTo(cx + w / 2, cy + h * 0.3);
  ctx.closePath();

  const grad = ctx.createLinearGradient(cx, cy - h * 0.5, cx, cy + h * 0.3);
  grad.addColorStop(0, '#bb44ee');
  grad.addColorStop(0.5, '#9922cc');
  grad.addColorStop(1, '#6611aa');
  ctx.fillStyle = grad;
  ctx.shadowColor = '#cc44ff';
  ctx.shadowBlur = 10;
  ctx.fill();
  ctx.shadowBlur = 0;

  // Gold tips
  const tips = [
    [cx - w / 2, cy - h * 0.1],
    [cx, cy - h * 0.5],
    [cx + w / 2, cy - h * 0.1],
  ];
  for (const [tx, ty] of tips) {
    ctx.beginPath();
    ctx.arc(tx, ty, s * 0.025, 0, Math.PI * 2);
    ctx.fillStyle = '#ffd700';
    ctx.fill();
  }

  // Crown base band
  ctx.fillStyle = '#ffd700';
  ctx.fillRect(cx - w / 2, cy + h * 0.2, w, s * 0.03);

  // Center jewel
  ctx.beginPath();
  ctx.arc(cx, cy + h * 0.05, s * 0.035, 0, Math.PI * 2);
  ctx.fillStyle = '#ff4488';
  ctx.fill();
  ctx.strokeStyle = '#ffd700';
  ctx.lineWidth = 1.5;
  ctx.stroke();

  ctx.restore();
}

// --- K: Green Shield with Star ---
function drawShield(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  const w = s * 0.4;
  const h = s * 0.5;
  ctx.save();

  // Shield shape
  ctx.beginPath();
  ctx.moveTo(cx, cy - h * 0.5);
  ctx.quadraticCurveTo(cx + w * 0.6, cy - h * 0.45, cx + w * 0.5, cy - h * 0.1);
  ctx.quadraticCurveTo(cx + w * 0.45, cy + h * 0.2, cx, cy + h * 0.5);
  ctx.quadraticCurveTo(cx - w * 0.45, cy + h * 0.2, cx - w * 0.5, cy - h * 0.1);
  ctx.quadraticCurveTo(cx - w * 0.6, cy - h * 0.45, cx, cy - h * 0.5);
  ctx.closePath();

  const grad = ctx.createLinearGradient(cx, cy - h * 0.5, cx, cy + h * 0.5);
  grad.addColorStop(0, '#33cc55');
  grad.addColorStop(0.5, '#22aa44');
  grad.addColorStop(1, '#117733');
  ctx.fillStyle = grad;
  ctx.shadowColor = '#44cc44';
  ctx.shadowBlur = 10;
  ctx.fill();
  ctx.shadowBlur = 0;

  // Gold border
  ctx.strokeStyle = '#daa520';
  ctx.lineWidth = 3;
  ctx.stroke();

  // Star in center
  drawStar(ctx, cx, cy, 5, s * 0.1, s * 0.05);
  ctx.fillStyle = '#ffd700';
  ctx.fill();
  ctx.strokeStyle = '#b8860b';
  ctx.lineWidth = 1;
  ctx.stroke();

  ctx.restore();
}

// --- A: Red Ace Spade ---
function drawAceSpade(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  const r = s * 0.22;
  ctx.save();

  // Spade shape
  ctx.beginPath();
  ctx.moveTo(cx, cy - r * 1.3);
  ctx.bezierCurveTo(cx - r * 0.3, cy - r * 1.1, cx - r * 1.3, cy - r * 0.5, cx - r * 1.0, cy + r * 0.1);
  ctx.bezierCurveTo(cx - r * 0.8, cy + r * 0.5, cx - r * 0.2, cy + r * 0.4, cx, cy + r * 0.15);
  ctx.bezierCurveTo(cx + r * 0.2, cy + r * 0.4, cx + r * 0.8, cy + r * 0.5, cx + r * 1.0, cy + r * 0.1);
  ctx.bezierCurveTo(cx + r * 1.3, cy - r * 0.5, cx + r * 0.3, cy - r * 1.1, cx, cy - r * 1.3);
  ctx.closePath();

  const grad = ctx.createRadialGradient(cx, cy - r * 0.3, 0, cx, cy, r * 1.5);
  grad.addColorStop(0, '#ff4444');
  grad.addColorStop(0.7, '#cc2222');
  grad.addColorStop(1, '#881111');
  ctx.fillStyle = grad;
  ctx.shadowColor = '#ff4444';
  ctx.shadowBlur = 10;
  ctx.fill();
  ctx.shadowBlur = 0;

  // Stem
  ctx.fillStyle = '#cc2222';
  ctx.fillRect(cx - s * 0.02, cy + r * 0.1, s * 0.04, r * 0.7);

  // Dark outline
  ctx.strokeStyle = '#440000';
  ctx.lineWidth = 2;
  ctx.beginPath();
  ctx.moveTo(cx, cy - r * 1.3);
  ctx.bezierCurveTo(cx - r * 0.3, cy - r * 1.1, cx - r * 1.3, cy - r * 0.5, cx - r * 1.0, cy + r * 0.1);
  ctx.bezierCurveTo(cx - r * 0.8, cy + r * 0.5, cx - r * 0.2, cy + r * 0.4, cx, cy + r * 0.15);
  ctx.bezierCurveTo(cx + r * 0.2, cy + r * 0.4, cx + r * 0.8, cy + r * 0.5, cx + r * 1.0, cy + r * 0.1);
  ctx.bezierCurveTo(cx + r * 1.3, cy - r * 0.5, cx + r * 0.3, cy - r * 1.1, cx, cy - r * 1.3);
  ctx.stroke();

  ctx.restore();
}

// --- Premium1: Gold Bar / Ingot ---
function drawGoldBar(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  const w = s * 0.5;
  const h = s * 0.28;
  ctx.save();

  // 3D top face
  ctx.beginPath();
  ctx.moveTo(cx - w * 0.35, cy - h * 0.4);
  ctx.lineTo(cx + w * 0.35, cy - h * 0.4);
  ctx.lineTo(cx + w * 0.5, cy - h * 0.05);
  ctx.lineTo(cx - w * 0.5, cy - h * 0.05);
  ctx.closePath();
  const topGrad = ctx.createLinearGradient(cx, cy - h * 0.5, cx, cy);
  topGrad.addColorStop(0, '#ffe066');
  topGrad.addColorStop(0.5, '#ffd700');
  topGrad.addColorStop(1, '#ccaa00');
  ctx.fillStyle = topGrad;
  ctx.fill();

  // Front face
  ctx.beginPath();
  ctx.moveTo(cx - w * 0.5, cy - h * 0.05);
  ctx.lineTo(cx + w * 0.5, cy - h * 0.05);
  ctx.lineTo(cx + w * 0.5, cy + h * 0.55);
  ctx.lineTo(cx - w * 0.5, cy + h * 0.55);
  ctx.closePath();
  const frontGrad = ctx.createLinearGradient(cx, cy - h * 0.1, cx, cy + h * 0.6);
  frontGrad.addColorStop(0, '#daa520');
  frontGrad.addColorStop(0.5, '#b8860b');
  frontGrad.addColorStop(1, '#8b6914');
  ctx.fillStyle = frontGrad;
  ctx.shadowColor = '#ffd700';
  ctx.shadowBlur = 12;
  ctx.fill();
  ctx.shadowBlur = 0;

  // Beveled edges
  ctx.strokeStyle = '#ffe066';
  ctx.lineWidth = 1.5;
  ctx.beginPath();
  ctx.moveTo(cx - w * 0.35, cy - h * 0.4);
  ctx.lineTo(cx + w * 0.35, cy - h * 0.4);
  ctx.lineTo(cx + w * 0.5, cy - h * 0.05);
  ctx.lineTo(cx + w * 0.5, cy + h * 0.55);
  ctx.lineTo(cx - w * 0.5, cy + h * 0.55);
  ctx.lineTo(cx - w * 0.5, cy - h * 0.05);
  ctx.closePath();
  ctx.stroke();

  // "GOLD" text
  ctx.fillStyle = '#ffe066';
  ctx.font = `bold ${s * 0.08}px Arial`;
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.fillText('GOLD', cx, cy + h * 0.25);

  ctx.restore();
}

// --- Premium2: Emerald (Faceted Octagon) ---
function drawEmerald(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  const r = s * 0.28;
  ctx.save();

  // Octagon
  ctx.beginPath();
  for (let i = 0; i < 8; i++) {
    const angle = (Math.PI * 2 * i) / 8 - Math.PI / 8;
    const x = cx + Math.cos(angle) * r;
    const y = cy + Math.sin(angle) * r;
    if (i === 0) ctx.moveTo(x, y);
    else ctx.lineTo(x, y);
  }
  ctx.closePath();

  const grad = ctx.createRadialGradient(cx - r * 0.2, cy - r * 0.2, 0, cx, cy, r);
  grad.addColorStop(0, '#66ffcc');
  grad.addColorStop(0.4, '#00e5aa');
  grad.addColorStop(0.7, '#00bb88');
  grad.addColorStop(1, '#008866');
  ctx.fillStyle = grad;
  ctx.shadowColor = '#00e5cc';
  ctx.shadowBlur = 12;
  ctx.fill();
  ctx.shadowBlur = 0;

  // Facet lines from center
  ctx.strokeStyle = 'rgba(255,255,255,0.2)';
  ctx.lineWidth = 1;
  for (let i = 0; i < 8; i++) {
    const angle = (Math.PI * 2 * i) / 8 - Math.PI / 8;
    ctx.beginPath();
    ctx.moveTo(cx, cy);
    ctx.lineTo(cx + Math.cos(angle) * r, cy + Math.sin(angle) * r);
    ctx.stroke();
  }

  // Inner octagon
  const ir = r * 0.5;
  ctx.beginPath();
  for (let i = 0; i < 8; i++) {
    const angle = (Math.PI * 2 * i) / 8 - Math.PI / 8;
    const x = cx + Math.cos(angle) * ir;
    const y = cy + Math.sin(angle) * ir;
    if (i === 0) ctx.moveTo(x, y);
    else ctx.lineTo(x, y);
  }
  ctx.closePath();
  ctx.strokeStyle = 'rgba(255,255,255,0.25)';
  ctx.stroke();

  // Highlight
  ctx.beginPath();
  ctx.ellipse(cx - r * 0.15, cy - r * 0.2, r * 0.15, r * 0.08, -0.5, 0, Math.PI * 2);
  ctx.fillStyle = 'rgba(255,255,255,0.4)';
  ctx.fill();

  ctx.restore();
}

// --- Premium3: Lucky 7 ---
function drawLucky7(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  ctx.save();

  const fontSize = s * 0.45;
  ctx.font = `900 ${fontSize}px "Arial Black", Arial`;
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';

  // Outer stroke
  ctx.strokeStyle = '#882200';
  ctx.lineWidth = 6;
  ctx.strokeText('7', cx, cy);

  // Fill with gradient
  const grad = ctx.createLinearGradient(cx, cy - fontSize * 0.4, cx, cy + fontSize * 0.4);
  grad.addColorStop(0, '#ffaa00');
  grad.addColorStop(0.3, '#ff7700');
  grad.addColorStop(0.7, '#ff5500');
  grad.addColorStop(1, '#cc3300');
  ctx.fillStyle = grad;
  ctx.shadowColor = '#ff8800';
  ctx.shadowBlur = 15;
  ctx.fillText('7', cx, cy);
  ctx.shadowBlur = 0;

  // Inner highlight stroke
  ctx.strokeStyle = 'rgba(255,255,200,0.4)';
  ctx.lineWidth = 1.5;
  ctx.strokeText('7', cx - 1, cy - 1);

  ctx.restore();
}

// --- Premium4: Ruby Heart (Faceted) ---
function drawRubyHeart(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  const r = s * 0.22;
  ctx.save();

  // Heart shape
  ctx.beginPath();
  ctx.moveTo(cx, cy + r * 1.1);
  ctx.bezierCurveTo(cx - r * 1.6, cy + r * 0.2, cx - r * 1.4, cy - r * 0.9, cx - r * 0.5, cy - r * 0.9);
  ctx.bezierCurveTo(cx - r * 0.1, cy - r * 0.9, cx, cy - r * 0.5, cx, cy - r * 0.3);
  ctx.bezierCurveTo(cx, cy - r * 0.5, cx + r * 0.1, cy - r * 0.9, cx + r * 0.5, cy - r * 0.9);
  ctx.bezierCurveTo(cx + r * 1.4, cy - r * 0.9, cx + r * 1.6, cy + r * 0.2, cx, cy + r * 1.1);
  ctx.closePath();

  const grad = ctx.createRadialGradient(cx - r * 0.2, cy - r * 0.3, 0, cx, cy, r * 1.5);
  grad.addColorStop(0, '#ff3377');
  grad.addColorStop(0.4, '#cc0044');
  grad.addColorStop(0.8, '#990033');
  grad.addColorStop(1, '#660022');
  ctx.fillStyle = grad;
  ctx.shadowColor = '#cc0066';
  ctx.shadowBlur = 12;
  ctx.fill();
  ctx.shadowBlur = 0;

  // Facet lines
  ctx.strokeStyle = 'rgba(255,255,255,0.15)';
  ctx.lineWidth = 1;
  ctx.beginPath();
  ctx.moveTo(cx, cy - r * 0.3);
  ctx.lineTo(cx - r * 0.7, cy - r * 0.5);
  ctx.stroke();
  ctx.beginPath();
  ctx.moveTo(cx, cy - r * 0.3);
  ctx.lineTo(cx + r * 0.7, cy - r * 0.5);
  ctx.stroke();
  ctx.beginPath();
  ctx.moveTo(cx, cy - r * 0.3);
  ctx.lineTo(cx, cy + r * 1.1);
  ctx.stroke();

  // Gem highlight
  ctx.beginPath();
  ctx.ellipse(cx - r * 0.3, cy - r * 0.5, r * 0.15, r * 0.08, -0.6, 0, Math.PI * 2);
  ctx.fillStyle = 'rgba(255,255,255,0.45)';
  ctx.fill();

  ctx.restore();
}

// --- Wild: Rainbow Star Burst ---
function drawWildStar(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  ctx.save();

  // Rainbow rays behind
  const rayCount = 12;
  for (let i = 0; i < rayCount; i++) {
    const angle = (Math.PI * 2 * i) / rayCount;
    const hue = (360 * i) / rayCount;
    ctx.beginPath();
    ctx.moveTo(cx, cy);
    const x1 = cx + Math.cos(angle - 0.15) * s * 0.38;
    const y1 = cy + Math.sin(angle - 0.15) * s * 0.38;
    const x2 = cx + Math.cos(angle + 0.15) * s * 0.38;
    const y2 = cy + Math.sin(angle + 0.15) * s * 0.38;
    ctx.lineTo(x1, y1);
    ctx.lineTo(x2, y2);
    ctx.closePath();
    ctx.fillStyle = `hsla(${hue}, 100%, 60%, 0.5)`;
    ctx.fill();
  }

  // Center star
  drawStar(ctx, cx, cy, 6, s * 0.18, s * 0.08);
  const starGrad = ctx.createRadialGradient(cx, cy, 0, cx, cy, s * 0.18);
  starGrad.addColorStop(0, '#ffffff');
  starGrad.addColorStop(0.4, '#ffffaa');
  starGrad.addColorStop(1, '#ffdd44');
  ctx.fillStyle = starGrad;
  ctx.shadowColor = '#ffffff';
  ctx.shadowBlur = 15;
  ctx.fill();
  ctx.shadowBlur = 0;

  // "WILD" text
  ctx.fillStyle = '#ffffff';
  ctx.font = `bold ${s * 0.09}px Arial`;
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.strokeStyle = '#000000';
  ctx.lineWidth = 2;
  ctx.strokeText('WILD', cx, cy + s * 0.3);
  ctx.fillText('WILD', cx, cy + s * 0.3);

  ctx.restore();
}

// --- Scatter: Bonus Coin ---
function drawBonusCoin(ctx: CanvasRenderingContext2D, cx: number, cy: number, s: number) {
  const r = s * 0.3;
  ctx.save();

  // Outer coin ring
  ctx.beginPath();
  ctx.arc(cx, cy, r, 0, Math.PI * 2);
  const outerGrad = ctx.createRadialGradient(cx - r * 0.2, cy - r * 0.2, 0, cx, cy, r);
  outerGrad.addColorStop(0, '#ffd700');
  outerGrad.addColorStop(0.7, '#daa520');
  outerGrad.addColorStop(1, '#b8860b');
  ctx.fillStyle = outerGrad;
  ctx.shadowColor = '#ff44cc';
  ctx.shadowBlur = 15;
  ctx.fill();
  ctx.shadowBlur = 0;

  // Inner coin face
  ctx.beginPath();
  ctx.arc(cx, cy, r * 0.8, 0, Math.PI * 2);
  const innerGrad = ctx.createRadialGradient(cx - r * 0.15, cy - r * 0.15, 0, cx, cy, r * 0.8);
  innerGrad.addColorStop(0, '#ffe066');
  innerGrad.addColorStop(0.5, '#ffd700');
  innerGrad.addColorStop(1, '#cc9900');
  ctx.fillStyle = innerGrad;
  ctx.fill();

  // Hot pink border glow
  ctx.beginPath();
  ctx.arc(cx, cy, r, 0, Math.PI * 2);
  ctx.strokeStyle = '#ff44cc';
  ctx.lineWidth = 2.5;
  ctx.stroke();

  // "BONUS" text
  ctx.fillStyle = '#882200';
  ctx.font = `bold ${s * 0.075}px Arial`;
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.fillText('BONUS', cx, cy);

  // Star decorations top and bottom
  for (const yOff of [-r * 0.45, r * 0.45]) {
    drawStar(ctx, cx, cy + yOff, 5, s * 0.025, s * 0.012);
    ctx.fillStyle = '#882200';
    ctx.fill();
  }

  ctx.restore();
}

// --- Utility: Star shape ---
function drawStar(ctx: CanvasRenderingContext2D, cx: number, cy: number, points: number, outerR: number, innerR: number) {
  ctx.beginPath();
  for (let i = 0; i < points * 2; i++) {
    const angle = (Math.PI * i) / points - Math.PI / 2;
    const r = i % 2 === 0 ? outerR : innerR;
    const x = cx + Math.cos(angle) * r;
    const y = cy + Math.sin(angle) * r;
    if (i === 0) ctx.moveTo(x, y);
    else ctx.lineTo(x, y);
  }
  ctx.closePath();
}
