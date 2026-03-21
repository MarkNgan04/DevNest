using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevNest.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedProjectsModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ShortDescription",
                table: "Projects",
                newName: "WorkType");

            migrationBuilder.RenameColumn(
                name: "Link",
                table: "Projects",
                newName: "ProjectType");

            migrationBuilder.RenameColumn(
                name: "DateCreated",
                table: "Projects",
                newName: "StartYear");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndYear",
                table: "Projects",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "FileUrl",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Info",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndYear",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "FileUrl",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Info",
                table: "Projects");

            migrationBuilder.RenameColumn(
                name: "WorkType",
                table: "Projects",
                newName: "ShortDescription");

            migrationBuilder.RenameColumn(
                name: "StartYear",
                table: "Projects",
                newName: "DateCreated");

            migrationBuilder.RenameColumn(
                name: "ProjectType",
                table: "Projects",
                newName: "Link");
        }
    }
}
