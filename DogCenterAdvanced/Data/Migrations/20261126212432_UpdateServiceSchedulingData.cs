using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DogCenterAdvanced.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateServiceSchedulingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1001,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { 10, 60 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1002,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { 8, 90 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1003,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { 1, 120 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1004,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { 1, 180 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1005,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { 10, 720 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1006,
                columns: new[] { "Capacity", "Description", "DurationMinutes", "Price", "ServiceName" },
                values: new object[] { 10, "A day of supervised care, playtime, exercise, and socialization in a safe and welcoming environment.", 720, 35m, "Daycare" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1007,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { 1, 60 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1008,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { 12, 480 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1001,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1002,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1003,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1004,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1005,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1006,
                columns: new[] { "Capacity", "Description", "DurationMinutes", "Price", "ServiceName" },
                values: new object[] { null, "Weekend accommodation with supervised activities and daily exercise.", null, 85m, "Weekend Boarding" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1007,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1008,
                columns: new[] { "Capacity", "DurationMinutes" },
                values: new object[] { null, null });
        }
    }
}
