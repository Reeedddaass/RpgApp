using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RpgApp.Migrations
{
    /// <inheritdoc />
    public partial class AddRoundCharacterIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AttackerId",
                table: "BattleRounds",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TargetId",
                table: "BattleRounds",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttackerId",
                table: "BattleRounds");

            migrationBuilder.DropColumn(
                name: "TargetId",
                table: "BattleRounds");
        }
    }
}
