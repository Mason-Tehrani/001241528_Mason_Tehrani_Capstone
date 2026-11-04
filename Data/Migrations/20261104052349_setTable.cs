using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _001241528_Mason_Tehrani_Capstone.Data.Migrations
{
    /// <inheritdoc />
    public partial class setTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Set",
                columns: table => new
                {
                    CardEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SetName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SetCode = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Set", x => x.CardEntryId);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Set");
        }
    }
}
