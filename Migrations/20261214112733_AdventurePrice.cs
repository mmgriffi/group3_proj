using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wkd_adventure.Migrations
{
    /// <inheritdoc />
    public partial class AdventurePrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "AdventureType",
                type: "decimal(8,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "AdventureType");
        }
    }
}
