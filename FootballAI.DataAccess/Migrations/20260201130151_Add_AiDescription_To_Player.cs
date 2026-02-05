using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootballAI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Add_AiDescription_To_Player : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiDescription",
                table: "Players",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiDescription",
                table: "Players");
        }
    }
}
