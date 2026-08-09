using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class annnnn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrescriptionImageUrl",
                table: "Prescriptions");

            migrationBuilder.AddColumn<string>(
                name: "PrescriptionImageUrl",
                table: "Visits",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrescriptionImageUrl",
                table: "Visits");

            migrationBuilder.AddColumn<string>(
                name: "PrescriptionImageUrl",
                table: "Prescriptions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
