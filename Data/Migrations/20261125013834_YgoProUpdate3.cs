using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _001241528_Mason_Tehrani_Capstone.Data.Migrations
{
    public partial class YgoProUpdate3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add ImageId to YgoProImages
            migrationBuilder.AddColumn<int>(
                name: "ImageId",
                table: "YgoProImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Remove primary key constraint
            migrationBuilder.DropPrimaryKey(
                name: "PK_YgoProCards",
                table: "YgoProCards");

            // Remove existing identity column
            migrationBuilder.DropColumn(
                name: "Id",
                table: "YgoProCards");

            // Recreate Id without the identity property
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "YgoProCards",
                type: "int",
                nullable: false);

            // Restore primary key constraint
            migrationBuilder.AddPrimaryKey(
                name: "PK_YgoProCards",
                table: "YgoProCards",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove ImageId
            migrationBuilder.DropColumn(
                name: "ImageId",
                table: "YgoProImages");

            // Remove primary key constraint
            migrationBuilder.DropPrimaryKey(
                name: "PK_YgoProCards",
                table: "YgoProCards");

            // Remove non-identity column
            migrationBuilder.DropColumn(
                name: "Id",
                table: "YgoProCards");

            // Recreate Id with identity enabled
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "YgoProCards",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            // Restore primary key constraint
            migrationBuilder.AddPrimaryKey(
                name: "PK_YgoProCards",
                table: "YgoProCards",
                column: "Id");
        }
    }
}