using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RpgApp.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUnusedColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gold",
                table: "Characters");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Gold",
                table: "Characters",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
