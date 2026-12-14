using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wkd_adventure.Migrations
{
    /// <inheritdoc />
    public partial class updateAdmins : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Admins_AccountName",
                table: "Admins",
                column: "AccountName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Admins_AccountName",
                table: "Admins");
        }
    }
}
