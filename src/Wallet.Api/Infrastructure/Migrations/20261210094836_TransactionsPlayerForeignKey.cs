using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wallet.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TransactionsPlayerForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "fk_transactions_accounts_player_id",
                table: "transactions",
                column: "player_id",
                principalTable: "accounts",
                principalColumn: "player_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_transactions_accounts_player_id",
                table: "transactions");
        }
    }
}
