using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class aaannn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionItems_Medicines_MedicineId1",
                table: "PrescriptionItems");

            migrationBuilder.DropIndex(
                name: "IX_PrescriptionItems_MedicineId1",
                table: "PrescriptionItems");

            migrationBuilder.DropColumn(
                name: "MedicineId1",
                table: "PrescriptionItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MedicineId1",
                table: "PrescriptionItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionItems_MedicineId1",
                table: "PrescriptionItems",
                column: "MedicineId1");

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionItems_Medicines_MedicineId1",
                table: "PrescriptionItems",
                column: "MedicineId1",
                principalTable: "Medicines",
                principalColumn: "Id");
        }
    }
}
