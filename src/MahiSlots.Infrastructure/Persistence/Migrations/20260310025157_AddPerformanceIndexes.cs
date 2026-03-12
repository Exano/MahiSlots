using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MahiSlots.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_wallet_ledger_entries_wallet_id_idempotency_key",
                table: "wallet_ledger_entries",
                columns: new[] { "wallet_id", "idempotency_key" },
                unique: true,
                filter: "idempotency_key IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_game_config_versions_active",
                table: "game_config_versions",
                column: "is_active",
                filter: "is_active = true");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_wallet_ledger_entries_wallet_id_idempotency_key",
                table: "wallet_ledger_entries");

            migrationBuilder.DropIndex(
                name: "ix_game_config_versions_active",
                table: "game_config_versions");
        }
    }
}
