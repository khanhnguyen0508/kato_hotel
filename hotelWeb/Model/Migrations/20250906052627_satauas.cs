using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelWeb.Migrations
{
    /// <inheritdoc />
    public partial class satauas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoomStatusId",
                table: "Rooms",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoomStatusId",
                table: "Rooms");
        }
    }
}
