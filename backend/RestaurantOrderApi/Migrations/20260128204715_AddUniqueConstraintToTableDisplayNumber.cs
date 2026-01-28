using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantOrderApi.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueConstraintToTableDisplayNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Tables_AccessCode",
                table: "Tables",
                column: "AccessCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tables_DisplayNumber",
                table: "Tables",
                column: "DisplayNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tables_AccessCode",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_DisplayNumber",
                table: "Tables");
        }
    }
}
