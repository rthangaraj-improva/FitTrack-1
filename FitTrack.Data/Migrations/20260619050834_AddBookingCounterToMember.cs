using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitTrack.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingCounterToMember : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAtOrNearLimit",
                table: "Members",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "WeeklyBookingCount",
                table: "Members",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAtOrNearLimit",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "WeeklyBookingCount",
                table: "Members");
        }
    }
}
