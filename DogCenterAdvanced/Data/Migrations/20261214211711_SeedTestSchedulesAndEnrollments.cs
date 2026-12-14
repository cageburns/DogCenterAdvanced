using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DogCenterAdvanced.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestSchedulesAndEnrollments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Schedules",
                columns: new[] { "Id", "Capacity", "EndsAt", "Location", "Notes", "ServiceId", "StartsAt" },
                values: new object[,]
                {
                    { 1001, 10, new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), "Training Field", null, 1001, new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1002, 1, new DateTime(2026, 12, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), "Grooming Salon", null, 1003, new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003, 8, new DateTime(2026, 12, 12, 11, 30, 0, 0, DateTimeKind.Unspecified), "Training Field", null, 1002, new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1004, 8, new DateTime(2026, 12, 18, 19, 0, 0, 0, DateTimeKind.Unspecified), "Training Field", null, 1002, new DateTime(2026, 12, 18, 17, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 1005, 1, new DateTime(2026, 12, 19, 12, 0, 0, 0, DateTimeKind.Unspecified), "Grooming Salon", null, 1003, new DateTime(2026, 12, 19, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1006, 10, new DateTime(2026, 12, 20, 20, 0, 0, 0, DateTimeKind.Unspecified), "Daycare Area", null, 1006, new DateTime(2026, 12, 20, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1007, 10, new DateTime(2026, 12, 22, 7, 0, 0, 0, DateTimeKind.Unspecified), "Dog Hotel", null, 1005, new DateTime(2026, 12, 21, 19, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1008, 1, new DateTime(2026, 12, 22, 11, 0, 0, 0, DateTimeKind.Unspecified), "Consultation Room", null, 1007, new DateTime(2026, 12, 22, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1009, 1, new DateTime(2026, 12, 23, 13, 0, 0, 0, DateTimeKind.Unspecified), "Grooming Salon", null, 1004, new DateTime(2026, 12, 23, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1010, 10, new DateTime(2026, 12, 24, 11, 0, 0, 0, DateTimeKind.Unspecified), "Training Field", null, 1001, new DateTime(2026, 12, 24, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1011, 10, new DateTime(2026, 12, 25, 20, 0, 0, 0, DateTimeKind.Unspecified), "Daycare Area", null, 1006, new DateTime(2026, 12, 25, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1012, 12, new DateTime(2026, 12, 29, 17, 0, 0, 0, DateTimeKind.Unspecified), "Seminar Room", null, 1008, new DateTime(2026, 12, 29, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1013, 1, new DateTime(2027, 1, 9, 13, 0, 0, 0, DateTimeKind.Unspecified), "Grooming Salon", null, 1004, new DateTime(2027, 1, 9, 10, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "DogSchedules",
                columns: new[] { "DogId", "ScheduleId", "HasAttended", "Status" },
                values: new object[,]
                {
                    { 1, 1001, true, 1 },
                    { 1, 1002, false, 1 },
                    { 1, 1003, false, 2 },
                    { 1, 1004, false, 1 },
                    { 1, 1006, false, 1 },
                    { 1, 1008, false, 0 },
                    { 1, 1009, false, 2 },
                    { 1001, 1004, false, 1 },
                    { 1002, 1004, false, 1 },
                    { 1003, 1005, false, 0 },
                    { 1004, 1006, false, 1 },
                    { 1005, 1006, false, 1 },
                    { 1006, 1009, false, 1 },
                    { 1007, 1010, false, 1 },
                    { 1008, 1010, false, 1 },
                    { 1009, 1011, false, 1 },
                    { 1010, 1011, false, 1 },
                    { 1011, 1013, false, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1, 1001 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1, 1002 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1, 1003 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1, 1004 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1, 1006 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1, 1008 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1, 1009 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1001, 1004 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1002, 1004 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1003, 1005 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1004, 1006 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1005, 1006 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1006, 1009 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1007, 1010 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1008, 1010 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1009, 1011 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1010, 1011 });

            migrationBuilder.DeleteData(
                table: "DogSchedules",
                keyColumns: new[] { "DogId", "ScheduleId" },
                keyValues: new object[] { 1011, 1013 });

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1013);
        }
    }
}
