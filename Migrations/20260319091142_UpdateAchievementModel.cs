using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevNest.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAchievementModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileUrl",
                table: "Achievements");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "Achievements",
                newName: "StartYear");

            migrationBuilder.RenameColumn(
                name: "ShortDescription",
                table: "Achievements",
                newName: "Company");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndYear",
                table: "Achievements",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndYear",
                table: "Achievements");

            migrationBuilder.RenameColumn(
                name: "StartYear",
                table: "Achievements",
                newName: "Year");

            migrationBuilder.RenameColumn(
                name: "Company",
                table: "Achievements",
                newName: "ShortDescription");

            migrationBuilder.AddColumn<string>(
                name: "FileUrl",
                table: "Achievements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
