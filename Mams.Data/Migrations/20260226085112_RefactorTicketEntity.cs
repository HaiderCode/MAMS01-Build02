using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mams.Data.Migrations
{
    /// <inheritdoc />
    public partial class RefactorTicketEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedUserOne",
                table: "ServiceTickets");

            migrationBuilder.RenameColumn(
                name: "RelatedAssetId",
                table: "ServiceTickets",
                newName: "AssignedUserTwoId");

            migrationBuilder.RenameColumn(
                name: "AssignedUserTwo",
                table: "ServiceTickets",
                newName: "AssignedUserOneId");

            migrationBuilder.AlterColumn<int>(
                name: "CreatedUserId",
                table: "ServiceTickets",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedDate",
                table: "ServiceTickets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "ServiceTickets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "ServiceTickets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MedicalAssetId",
                table: "ServiceTickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_AssignedUserOneId",
                table: "ServiceTickets",
                column: "AssignedUserOneId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_AssignedUserTwoId",
                table: "ServiceTickets",
                column: "AssignedUserTwoId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_CreatedUserId",
                table: "ServiceTickets",
                column: "CreatedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_MedicalAssetId",
                table: "ServiceTickets",
                column: "MedicalAssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTickets_MedicalAssets_MedicalAssetId",
                table: "ServiceTickets",
                column: "MedicalAssetId",
                principalTable: "MedicalAssets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTickets_Users_AssignedUserOneId",
                table: "ServiceTickets",
                column: "AssignedUserOneId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTickets_Users_AssignedUserTwoId",
                table: "ServiceTickets",
                column: "AssignedUserTwoId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTickets_Users_CreatedUserId",
                table: "ServiceTickets",
                column: "CreatedUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTickets_MedicalAssets_MedicalAssetId",
                table: "ServiceTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTickets_Users_AssignedUserOneId",
                table: "ServiceTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTickets_Users_AssignedUserTwoId",
                table: "ServiceTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTickets_Users_CreatedUserId",
                table: "ServiceTickets");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTickets_AssignedUserOneId",
                table: "ServiceTickets");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTickets_AssignedUserTwoId",
                table: "ServiceTickets");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTickets_CreatedUserId",
                table: "ServiceTickets");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTickets_MedicalAssetId",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "AssignedDate",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "MedicalAssetId",
                table: "ServiceTickets");

            migrationBuilder.RenameColumn(
                name: "AssignedUserTwoId",
                table: "ServiceTickets",
                newName: "RelatedAssetId");

            migrationBuilder.RenameColumn(
                name: "AssignedUserOneId",
                table: "ServiceTickets",
                newName: "AssignedUserTwo");

            migrationBuilder.AlterColumn<int>(
                name: "CreatedUserId",
                table: "ServiceTickets",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AssignedUserOne",
                table: "ServiceTickets",
                type: "int",
                nullable: true);
        }
    }
}
