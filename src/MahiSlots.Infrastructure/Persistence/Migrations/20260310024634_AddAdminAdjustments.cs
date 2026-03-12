using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MahiSlots.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminAdjustments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "admin_adjustments",
                columns: table => new
                {
                    adjustment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    admin_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_wallet_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<long>(type: "bigint", nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admin_adjustments", x => x.adjustment_id);
                    table.ForeignKey(
                        name: "FK_admin_adjustments_users_admin_user_id",
                        column: x => x.admin_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_admin_adjustments_wallets_target_wallet_id",
                        column: x => x.target_wallet_id,
                        principalTable: "wallets",
                        principalColumn: "wallet_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_admin_adjustments_admin_user_id",
                table: "admin_adjustments",
                column: "admin_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_admin_adjustments_target_wallet_id",
                table: "admin_adjustments",
                column: "target_wallet_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admin_adjustments");
        }
    }
}
