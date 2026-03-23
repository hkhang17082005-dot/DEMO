using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_webs.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFieldQuestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Shuffle",
                table: "Questions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Shuffle",
                table: "Questions");
        }
    }
}
