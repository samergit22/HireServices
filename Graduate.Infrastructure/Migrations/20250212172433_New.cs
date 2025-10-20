using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Graduate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class New : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Auditable_AspNetUsers_CreatedById",
                table: "Auditable");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditable_AspNetUsers_UpdatedById",
                table: "Auditable");

            migrationBuilder.DropForeignKey(
                name: "FK_Technicians_Auditable_JobId",
                table: "Technicians");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Auditable",
                table: "Auditable");

            migrationBuilder.DropIndex(
                name: "IX_Auditable_CreatedById",
                table: "Auditable");

            migrationBuilder.DropIndex(
                name: "IX_Auditable_UpdatedById",
                table: "Auditable");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Auditable");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Auditable");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "Auditable");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Auditable");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Auditable");

            migrationBuilder.RenameTable(
                name: "Auditable",
                newName: "Job");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Job",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Dscription",
                table: "Job",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Job",
                table: "Job",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Technicians_Job_JobId",
                table: "Technicians",
                column: "JobId",
                principalTable: "Job",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Technicians_Job_JobId",
                table: "Technicians");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Job",
                table: "Job");

            migrationBuilder.RenameTable(
                name: "Job",
                newName: "Auditable");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Auditable",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Dscription",
                table: "Auditable",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Auditable",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Auditable",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "Auditable",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "Auditable",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Auditable",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Auditable",
                table: "Auditable",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Auditable_CreatedById",
                table: "Auditable",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Auditable_UpdatedById",
                table: "Auditable",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Auditable_AspNetUsers_CreatedById",
                table: "Auditable",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditable_AspNetUsers_UpdatedById",
                table: "Auditable",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Technicians_Auditable_JobId",
                table: "Technicians",
                column: "JobId",
                principalTable: "Auditable",
                principalColumn: "Id");
        }
    }
}
