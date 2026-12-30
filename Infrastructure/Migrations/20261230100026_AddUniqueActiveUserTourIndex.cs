using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MetroGuide.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueActiveUserTourIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "UX_UserTours_Active_AccountId_TourId",
                table: "UserTours",
                columns: new[] { "AccountId", "TourId" },
                unique: true,
                filter: "\"Status\" = 'InProgress'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_UserTours_Active_AccountId_TourId",
                table: "UserTours");
        }
    }
}
