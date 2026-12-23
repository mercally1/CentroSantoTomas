using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CentroSantoTomas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NewFieldsMaestro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreatedAt",
                table: "Maestros",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateUpdatedAt",
                table: "Maestros",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateCreatedAt",
                table: "Maestros");

            migrationBuilder.DropColumn(
                name: "DateUpdatedAt",
                table: "Maestros");
        }
    }
}
