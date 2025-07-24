using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Emp.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddemailInTblEmployee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "TblEmployee",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Lastlogin",
                table: "TblEmployee",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "TblEmployee",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "TblEmployee");

            migrationBuilder.DropColumn(
                name: "Lastlogin",
                table: "TblEmployee");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "TblEmployee");
        }
    }
}
