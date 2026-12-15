using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DogCenterAdvanced.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTestAccountPasswords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a28ac982-4c10-4d94-a680-3b530e05cbe7",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDYaM6rP+g4hkHgIHlnkbBm7j+SA/D5L2PQ2XtyJ9H5jyy5SAI4ZxkoZhq5Kyl83XQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "b4043e96-89b4-4b8a-b272-7ed67c62bbde",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJQKcRL6nuDQXbdQuTFTce6eVOKVWVepiz1MNsp3CU6+zKqTYamEDAKLQKM8rOLqXw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d757e28d-94d5-461a-97d9-df7f1158abdf",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIzP3XZMOs3VCzoUha+5NKgGcB3iHwNW9upUBqlHgRT+SjsKklrnkk2s3/7ZdJCzYQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a28ac982-4c10-4d94-a680-3b530e05cbe7",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECyGWDJFvXM0JrwQpZSBlQolHB7h88IFXfob0J0PF9T93YvN7paIt8GTp8u3rsoxKw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "b4043e96-89b4-4b8a-b272-7ed67c62bbde",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENKXVQtedvWmXP/hhqmccVopN/S2RONp+Y1reXS2YctPQaE9E1k7GrzW53mUVyiS+Q==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d757e28d-94d5-461a-97d9-df7f1158abdf",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEB4dHY+28z4qlLPMVhC1+Myj0Y81fzbi+UzBSaDvMLBv586tuLE7YhRvpiQ+QHdRVA==");
        }
    }
}
