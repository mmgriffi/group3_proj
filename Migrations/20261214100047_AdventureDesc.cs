using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wkd_adventure.Migrations
{
    /// <inheritdoc />
    public partial class AdventureDesc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "AdventureType",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "AdventureType");
        }
    }
}
