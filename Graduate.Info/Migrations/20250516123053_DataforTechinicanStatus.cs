using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Graduate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DataforTechinicanStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Technicians",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Technicians");
        }
    }
}
