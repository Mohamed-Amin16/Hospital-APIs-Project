using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class PerformedByRadiologistIddddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "RadiologyRequests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "LabRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyRequests_PerformedByRadiologistId",
                table: "RadiologyRequests",
                column: "PerformedByRadiologistId");

            migrationBuilder.CreateIndex(
                name: "IX_LabRequest_PerformedByLabTechnicianId",
                table: "LabRequest",
                column: "PerformedByLabTechnicianId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabRequest_Employees_PerformedByLabTechnicianId",
                table: "LabRequest",
                column: "PerformedByLabTechnicianId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RadiologyRequests_Employees_PerformedByRadiologistId",
                table: "RadiologyRequests",
                column: "PerformedByRadiologistId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabRequest_Employees_PerformedByLabTechnicianId",
                table: "LabRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_RadiologyRequests_Employees_PerformedByRadiologistId",
                table: "RadiologyRequests");

            migrationBuilder.DropIndex(
                name: "IX_RadiologyRequests_PerformedByRadiologistId",
                table: "RadiologyRequests");

            migrationBuilder.DropIndex(
                name: "IX_LabRequest_PerformedByLabTechnicianId",
                table: "LabRequest");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "RadiologyRequests");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "LabRequest");
        }
    }
}
