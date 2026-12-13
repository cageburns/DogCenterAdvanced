using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DogCenterAdvanced.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "a28ac982-4c10-4d94-a680-3b530e05cbe7", 0, "c5b173fb-f2e0-40c9-92e8-d39eb6b915f9", "admin@dogcenter.test", true, false, null, "ADMIN@DOGCENTER.TEST", "ADMIN@DOGCENTER.TEST", "AQAAAAIAAYagAAAAECyGWDJFvXM0JrwQpZSBlQolHB7h88IFXfob0J0PF9T93YvN7paIt8GTp8u3rsoxKw==", null, false, "f79b3781-afda-4443-930a-b724c206497f", false, "admin@dogcenter.test" },
                    { "b4043e96-89b4-4b8a-b272-7ed67c62bbde", 0, "856e6f05-5d23-468e-9fd2-cd6fb8b04e15", "user@dogcenter.test", true, false, null, "USER@DOGCENTER.TEST", "USER@DOGCENTER.TEST", "AQAAAAIAAYagAAAAENKXVQtedvWmXP/hhqmccVopN/S2RONp+Y1reXS2YctPQaE9E1k7GrzW53mUVyiS+Q==", null, false, "959bfc68-5609-4d88-b682-8e64c68aa9fd", false, "user@dogcenter.test" },
                    { "d757e28d-94d5-461a-97d9-df7f1158abdf", 0, "334814d0-83e4-4d28-a93d-07dc7bfa5092", "doctor@dogcenter.test", true, false, null, "DOCTOR@DOGCENTER.TEST", "DOCTOR@DOGCENTER.TEST", "AQAAAAIAAYagAAAAEB4dHY+28z4qlLPMVhC1+Myj0Y81fzbi+UzBSaDvMLBv586tuLE7YhRvpiQ+QHdRVA==", null, false, "321020b7-203c-411e-b456-337149e8c1f6", false, "doctor@dogcenter.test" }
                });

            migrationBuilder.UpdateData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1,
                column: "IdentityUserId",
                value: "b4043e96-89b4-4b8a-b272-7ed67c62bbde");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1,
                column: "IdentityUserId",
                value: null);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a28ac982-4c10-4d94-a680-3b530e05cbe7");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "b4043e96-89b4-4b8a-b272-7ed67c62bbde");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d757e28d-94d5-461a-97d9-df7f1158abdf");
        }
    }
}
