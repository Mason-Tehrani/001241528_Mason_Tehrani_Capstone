using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _001241528_Mason_Tehrani_Capstone.Data.Migrations
{
    /// <inheritdoc />
    public partial class cardUserIdUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AlterColumn<Guid>(
            //    name: "UserAccountId",
            //    table: "Cards",
            //    type: "uniqueidentifier",
            //    nullable: false,
            //    oldClrType: typeof(int),
            //    oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AlterColumn<int>(
            //    name: "UserAccountId",
            //    table: "Cards",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(Guid),
            //    oldType: "uniqueidentifier");
        }
    }
}
