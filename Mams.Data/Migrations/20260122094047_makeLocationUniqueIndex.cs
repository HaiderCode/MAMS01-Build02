using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mams.Data.Migrations
{
    /// <inheritdoc />
    public partial class makeLocationUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Locations_Building_Wing_Block_Floor_Room",
                table: "Locations",
                columns: new[] { "Building", "Wing", "Block", "Floor", "Room" },
                unique: true,
                filter: "[Wing] IS NOT NULL AND [Block] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Locations_Building_Wing_Block_Floor_Room",
                table: "Locations");
        }
    }
}
