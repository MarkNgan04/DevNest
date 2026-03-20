using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevNest.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCertificateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Year",
                table: "Certificates",
                newName: "StartYear");

            migrationBuilder.RenameColumn(
                name: "ShortDescription",
                table: "Certificates",
                newName: "TechStack");

            migrationBuilder.AddColumn<string>(
                name: "Company",
                table: "Certificates",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Certificates",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndYear",
                table: "Certificates",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Company",
                table: "Certificates");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Certificates");

            migrationBuilder.DropColumn(
                name: "EndYear",
                table: "Certificates");

            migrationBuilder.RenameColumn(
                name: "TechStack",
                table: "Certificates",
                newName: "ShortDescription");

            migrationBuilder.RenameColumn(
                name: "StartYear",
                table: "Certificates",
                newName: "Year");
        }
    }
}
