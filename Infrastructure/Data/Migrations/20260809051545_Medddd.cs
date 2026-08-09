using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Medddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PharmacyInventories_Medicines_MedicineId",
                table: "PharmacyInventories");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyInventories_MedicineId",
                table: "PharmacyInventories",
                column: "MedicineId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PharmacyInventories_Medicines_MedicineId",
                table: "PharmacyInventories",
                column: "MedicineId",
                principalTable: "Medicines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PharmacyInventories_Medicines_MedicineId",
                table: "PharmacyInventories");

            migrationBuilder.DropIndex(
                name: "IX_PharmacyInventories_MedicineId",
                table: "PharmacyInventories");

            migrationBuilder.AddForeignKey(
                name: "FK_PharmacyInventories_Medicines_MedicineId",
                table: "PharmacyInventories",
                column: "MedicineId",
                principalTable: "Medicines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
