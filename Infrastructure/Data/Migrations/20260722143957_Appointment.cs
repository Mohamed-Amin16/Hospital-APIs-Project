using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Appointment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Doctors_DoctorId",
                table: "Appointment");

            migrationBuilder.RenameColumn(
                name: "DoctorId",
                table: "Appointment",
                newName: "DoctorScheduleId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointment_DoctorId",
                table: "Appointment",
                newName: "IX_Appointment_DoctorScheduleId");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Appointment",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CreatedByEmployeeId",
                table: "Appointment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_CreatedByEmployeeId",
                table: "Appointment",
                column: "CreatedByEmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_DoctorSchedules_DoctorScheduleId",
                table: "Appointment",
                column: "DoctorScheduleId",
                principalTable: "DoctorSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Employees_CreatedByEmployeeId",
                table: "Appointment",
                column: "CreatedByEmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_DoctorSchedules_DoctorScheduleId",
                table: "Appointment");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Employees_CreatedByEmployeeId",
                table: "Appointment");

            migrationBuilder.DropIndex(
                name: "IX_Appointment_CreatedByEmployeeId",
                table: "Appointment");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Appointment");

            migrationBuilder.DropColumn(
                name: "CreatedByEmployeeId",
                table: "Appointment");

            migrationBuilder.RenameColumn(
                name: "DoctorScheduleId",
                table: "Appointment",
                newName: "DoctorId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointment_DoctorScheduleId",
                table: "Appointment",
                newName: "IX_Appointment_DoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Doctors_DoctorId",
                table: "Appointment",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
