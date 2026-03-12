using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MahiSlots.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSpinsAndGameConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "game_config_versions",
                columns: table => new
                {
                    game_config_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    config_payload = table.Column<string>(type: "jsonb", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_config_versions", x => x.game_config_version_id);
                });

            migrationBuilder.CreateTable(
                name: "jackpot_pool",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    current_value = table.Column<long>(type: "bigint", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jackpot_pool", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "spins",
                columns: table => new
                {
                    spin_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    machine_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    wager_amount = table.Column<long>(type: "bigint", nullable: false),
                    total_win_amount = table.Column<long>(type: "bigint", nullable: false),
                    game_config_version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    final_grid_payload = table.Column<string>(type: "jsonb", nullable: true),
                    winning_paylines_payload = table.Column<string>(type: "jsonb", nullable: true),
                    idempotency_key = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    free_spins_awarded = table.Column<int>(type: "integer", nullable: false),
                    remaining_free_spins = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_spins", x => x.spin_id);
                    table.ForeignKey(
                        name: "FK_spins_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_spins_user_id_created_at_desc",
                table: "spins",
                columns: new[] { "user_id", "created_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_spins_user_id_idempotency_key",
                table: "spins",
                columns: new[] { "user_id", "idempotency_key" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "game_config_versions");

            migrationBuilder.DropTable(
                name: "jackpot_pool");

            migrationBuilder.DropTable(
                name: "spins");
        }
    }
}
