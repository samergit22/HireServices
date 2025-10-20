using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Graduate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NewsS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Review_Technicians_UserId",
                table: "Review");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Technicians",
                table: "Technicians");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Technicians",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "TechnicianId",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Technicians",
                table: "Technicians",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Technicians_UserId",
                table: "Technicians",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Review_TechnicianId",
                table: "Review",
                column: "TechnicianId");

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Technicians_TechnicianId",
                table: "Review",
                column: "TechnicianId",
                principalTable: "Technicians",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Review_Technicians_TechnicianId",
                table: "Review");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Technicians",
                table: "Technicians");

            migrationBuilder.DropIndex(
                name: "IX_Technicians_UserId",
                table: "Technicians");

            migrationBuilder.DropIndex(
                name: "IX_Review_TechnicianId",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Technicians");

            migrationBuilder.DropColumn(
                name: "TechnicianId",
                table: "Review");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Technicians",
                table: "Technicians",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Technicians_UserId",
                table: "Review",
                column: "UserId",
                principalTable: "Technicians",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
