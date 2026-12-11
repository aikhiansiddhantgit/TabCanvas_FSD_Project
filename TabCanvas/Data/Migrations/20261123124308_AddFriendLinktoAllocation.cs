using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TabCanvas.Migrations
{
    /// <inheritdoc />
    public partial class AddFriendLinktoAllocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FriendEmailId",
                table: "ParticipantAllocations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FriendUserId",
                table: "ParticipantAllocations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FriendEmailId",
                table: "ParticipantAllocations");

            migrationBuilder.DropColumn(
                name: "FriendUserId",
                table: "ParticipantAllocations");
        }
    }
}
