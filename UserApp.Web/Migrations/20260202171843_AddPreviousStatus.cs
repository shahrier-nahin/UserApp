using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserApp.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddPreviousStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PreviousStatus",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PreviousStatus",
                table: "AspNetUsers");
        }
    }
}
