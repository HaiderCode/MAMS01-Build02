using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mams.Data.Migrations
{
    /// <inheritdoc />
    public partial class MDepartmentEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_DepartmentRepresentatives_DepartmentRepresentativeEntityId",
                table: "Departments");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_DepartmentRepresentatives_DepartmentRepresentativeEntityId",
                table: "Departments",
                column: "DepartmentRepresentativeEntityId",
                principalTable: "DepartmentRepresentatives",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_DepartmentRepresentatives_DepartmentRepresentativeEntityId",
                table: "Departments");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_DepartmentRepresentatives_DepartmentRepresentativeEntityId",
                table: "Departments",
                column: "DepartmentRepresentativeEntityId",
                principalTable: "DepartmentRepresentatives",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
