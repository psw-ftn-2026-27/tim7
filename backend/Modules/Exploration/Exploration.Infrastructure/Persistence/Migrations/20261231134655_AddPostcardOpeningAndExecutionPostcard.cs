using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exploration.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPostcardOpeningAndExecutionPostcard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PostcardId",
                schema: "exploration",
                table: "TourExecutions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OpenedAt",
                schema: "exploration",
                table: "Postcards",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PostcardId",
                schema: "exploration",
                table: "TourExecutions");

            migrationBuilder.DropColumn(
                name: "OpenedAt",
                schema: "exploration",
                table: "Postcards");
        }
    }
}
