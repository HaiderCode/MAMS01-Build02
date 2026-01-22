using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mams.Data.Migrations
{
    /// <inheritdoc />
    public partial class modifyTheDepartmentRelationToLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Departments_DepartmentEntityId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAssets_Locations_LocationEntityId",
                table: "MedicalAssets");

            migrationBuilder.AlterColumn<int>(
                name: "LocationEntityId",
                table: "MedicalAssets",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentEntityId",
                table: "Locations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Wing",
                table: "Locations",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Departments_DepartmentEntityId",
                table: "Locations",
                column: "DepartmentEntityId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAssets_Locations_LocationEntityId",
                table: "MedicalAssets",
                column: "LocationEntityId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Departments_DepartmentEntityId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAssets_Locations_LocationEntityId",
                table: "MedicalAssets");

            migrationBuilder.DropColumn(
                name: "Wing",
                table: "Locations");

            migrationBuilder.AlterColumn<int>(
                name: "LocationEntityId",
                table: "MedicalAssets",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentEntityId",
                table: "Locations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Departments_DepartmentEntityId",
                table: "Locations",
                column: "DepartmentEntityId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAssets_Locations_LocationEntityId",
                table: "MedicalAssets",
                column: "LocationEntityId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
