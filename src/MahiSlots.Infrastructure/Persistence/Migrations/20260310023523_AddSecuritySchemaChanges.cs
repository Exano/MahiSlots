using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MahiSlots.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSecuritySchemaChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "idempotency_key",
                table: "wallet_ledger_entries",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_wallet_balance_nonnegative",
                table: "wallets",
                sql: "current_balance >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_wallet_balance_nonnegative",
                table: "wallets");

            migrationBuilder.DropColumn(
                name: "idempotency_key",
                table: "wallet_ledger_entries");
        }
    }
}
