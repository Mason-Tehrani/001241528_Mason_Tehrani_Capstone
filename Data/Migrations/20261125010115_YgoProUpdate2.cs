using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _001241528_Mason_Tehrani_Capstone.Data.Migrations
{
    /// <inheritdoc />
    public partial class YgoProUpdate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HumanReadableType",
                table: "YgoProCards",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HumanReadableType",
                table: "YgoProCards");
        }
    }
}
