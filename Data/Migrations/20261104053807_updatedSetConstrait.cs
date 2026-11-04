using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _001241528_Mason_Tehrani_Capstone.Data.Migrations
{
    /// <inheritdoc />
    public partial class updatedSetConstrait : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Set_SetCode",
                table: "Set");

            migrationBuilder.DropIndex(
                name: "IX_Set_SetName",
                table: "Set");

            migrationBuilder.CreateIndex(
                name: "IX_Set_SetName_SetCode",
                table: "Set",
                columns: new[] { "SetName", "SetCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Set_SetName_SetCode",
                table: "Set");

            migrationBuilder.CreateIndex(
                name: "IX_Set_SetCode",
                table: "Set",
                column: "SetCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Set_SetName",
                table: "Set",
                column: "SetName",
                unique: true);
        }
    }
}
