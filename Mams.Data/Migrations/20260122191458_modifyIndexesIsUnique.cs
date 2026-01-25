using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mams.Data.Migrations
{
    /// <inheritdoc />
    public partial class modifyIndexesIsUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Dashboards_Category_Action_OwnerPermission",
                table: "Dashboards");

            migrationBuilder.DropIndex(
                name: "IX_Dashboards_Label",
                table: "Dashboards");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalAssets_SerialNumber",
                table: "MedicalAssets",
                column: "SerialNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dashboards_Category_Label_Action_OwnerPermission",
                table: "Dashboards",
                columns: new[] { "Category", "Label", "Action", "OwnerPermission" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MedicalAssets_SerialNumber",
                table: "MedicalAssets");

            migrationBuilder.DropIndex(
                name: "IX_Dashboards_Category_Label_Action_OwnerPermission",
                table: "Dashboards");

            migrationBuilder.CreateIndex(
                name: "IX_Dashboards_Category_Action_OwnerPermission",
                table: "Dashboards",
                columns: new[] { "Category", "Action", "OwnerPermission" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dashboards_Label",
                table: "Dashboards",
                column: "Label");
        }
    }
}
