using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exploration.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTourOriginZone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OriginZone_Column",
                schema: "exploration",
                table: "Tours",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OriginZone_Row",
                schema: "exploration",
                table: "Tours",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OriginZone_Column",
                schema: "exploration",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "OriginZone_Row",
                schema: "exploration",
                table: "Tours");
        }
    }
}
