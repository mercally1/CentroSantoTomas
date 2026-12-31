using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CentroSantoTomas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAssignedSubject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedSubject",
                table: "Maestros");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedSubject",
                table: "Maestros",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
