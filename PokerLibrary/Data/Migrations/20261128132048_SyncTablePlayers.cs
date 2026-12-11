using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokerLibrary.Data.Migrations
{
    /// <inheritdoc />
    public partial class SyncTablePlayers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "playerId",
                table: "table",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TableId",
                table: "player",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_player_TableId",
                table: "player",
                column: "TableId");

            migrationBuilder.AddForeignKey(
                name: "FK_player_table_TableId",
                table: "player",
                column: "TableId",
                principalTable: "table",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_player_table_TableId",
                table: "player");

            migrationBuilder.DropIndex(
                name: "IX_player_TableId",
                table: "player");

            migrationBuilder.DropColumn(
                name: "playerId",
                table: "table");

            migrationBuilder.DropColumn(
                name: "TableId",
                table: "player");
        }
    }
}
