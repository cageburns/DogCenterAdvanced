using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DogCenterAdvanced.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateServiceDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Monthly subscription including unlimited daycare and overnight stays, plus a 5% discount on all other services. The subscription covers one specific dog, which is selected during enrollment.");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1008,
                column: "Description",
                value: "Practical first aid training for dog owners. Registration: Please select one of your registered dogs when enrolling. This is required for administrative purposes only. Dogs do not need to attend.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Monthly subscription including unlimited daycare and overnight stays, plus a 5% discount on all other services.");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1008,
                column: "Description",
                value: "Practical first aid training for dog owners.");
        }
    }
}
