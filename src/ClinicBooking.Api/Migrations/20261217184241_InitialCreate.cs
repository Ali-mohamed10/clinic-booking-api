using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicBooking.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clinics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    City = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    AddressLine = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clinics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClinicId = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    SlotDurationMinutes = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Doctors_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    StartsAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CancelledAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appointments_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorSchedules_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: true),
                    PatientId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Users_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Clinics",
                columns: new[] { "Id", "AddressLine", "City", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "Demo address, Giza", "Giza", "Nile Clinic", "+1 202 555 0101" },
                    { 2, "Demo address, Cairo", "Cairo", "Maadi Medical Center", "+1 202 555 0102" }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "DateOfBirth", "Email", "FullName", "Phone" },
                values: new object[,]
                {
                    { 1, new DateOnly(1990, 4, 12), "ahmed.mahmoud@example.com", "Ahmed Mahmoud", "+1 202 555 0111" },
                    { 2, new DateOnly(1995, 9, 3), "nour.ibrahim@example.com", "Nour Ibrahim", "+1 202 555 0112" },
                    { 3, new DateOnly(1987, 1, 27), "hassan.ali@example.com", "Hassan Ali", "+1 202 555 0113" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Bio", "ClinicId", "Email", "FullName", "IsActive", "SlotDurationMinutes", "Specialty" },
                values: new object[,]
                {
                    { 1, "Cardiologist with 12 years of experience in preventive cardiology.", 1, "sara.hassan@nileclinic.demo", "Dr. Sara Hassan", true, 30, "Cardiology" },
                    { 2, "Pediatrician, newborn and child development clinics.", 1, "omar.khaled@nileclinic.demo", "Dr. Omar Khaled", true, 20, "Pediatrics" },
                    { 3, "Dermatology and cosmetic skin treatments.", 2, "mona.adel@maadimc.demo", "Dr. Mona Adel", true, 30, "Dermatology" },
                    { 4, "Orthopedic surgery, sports injuries and joint care.", 2, "youssef.nabil@maadimc.demo", "Dr. Youssef Nabil", true, 45, "Orthopedics" }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "CancellationReason", "CancelledAtUtc", "CreatedAtUtc", "DoctorId", "EndsAt", "Notes", "PatientId", "StartsAt", "Status" },
                values: new object[,]
                {
                    { 1, null, null, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2027, 1, 14, 10, 30, 0, 0, DateTimeKind.Utc), "Follow-up on blood pressure readings.", 1, new DateTime(2027, 1, 14, 10, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { 2, "Patient rescheduled.", new DateTime(2026, 12, 3, 11, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 2, 9, 30, 0, 0, DateTimeKind.Utc), 2, new DateTime(2027, 1, 17, 10, 20, 0, 0, DateTimeKind.Utc), null, 2, new DateTime(2027, 1, 17, 10, 0, 0, 0, DateTimeKind.Utc), 2 }
                });

            migrationBuilder.InsertData(
                table: "DoctorSchedules",
                columns: new[] { "Id", "DayOfWeek", "DoctorId", "EndTime", "StartTime" },
                values: new object[,]
                {
                    { 1, 0, 1, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 2, 1, 1, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 3, 2, 1, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 4, 3, 1, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 5, 4, 1, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 6, 6, 2, new TimeSpan(0, 14, 0, 0, 0), new TimeSpan(0, 10, 0, 0, 0) },
                    { 7, 0, 2, new TimeSpan(0, 14, 0, 0, 0), new TimeSpan(0, 10, 0, 0, 0) },
                    { 8, 1, 2, new TimeSpan(0, 20, 0, 0, 0), new TimeSpan(0, 16, 0, 0, 0) },
                    { 9, 2, 2, new TimeSpan(0, 14, 0, 0, 0), new TimeSpan(0, 10, 0, 0, 0) },
                    { 10, 1, 3, new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 12, 0, 0, 0) },
                    { 11, 3, 3, new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 12, 0, 0, 0) },
                    { 12, 4, 3, new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 12, 0, 0, 0) },
                    { 13, 0, 4, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 14, 0, 4, new TimeSpan(0, 20, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0) },
                    { 15, 2, 4, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorId_StartsAt_NotCancelled",
                table: "Appointments",
                columns: new[] { "DoctorId", "StartsAt" },
                unique: true,
                filter: "[Status] <> 2");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId_StartsAt",
                table: "Appointments",
                columns: new[] { "PatientId", "StartsAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_ClinicId",
                table: "Doctors",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_Email",
                table: "Doctors",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSchedules_DoctorId_DayOfWeek_StartTime",
                table: "DoctorSchedules",
                columns: new[] { "DoctorId", "DayOfWeek", "StartTime" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Email",
                table: "Patients",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_DoctorId",
                table: "Users",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_PatientId",
                table: "Users",
                column: "PatientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "DoctorSchedules");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Clinics");
        }
    }
}
