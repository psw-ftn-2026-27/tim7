using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Shared.Infrastructure.Jobs.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduledJobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "jobs");

            migrationBuilder.CreateTable(
                name: "ScheduledJobs",
                schema: "jobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Key_Kind = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Key_SubjectId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RunAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduledJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScheduledJobAttempts",
                schema: "jobs",
                columns: table => new
                {
                    ScheduledJobId = table.Column<Guid>(type: "uuid", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    At = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Error = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduledJobAttempts", x => new { x.ScheduledJobId, x.Id });
                    table.ForeignKey(
                        name: "FK_ScheduledJobAttempts_ScheduledJobs_ScheduledJobId",
                        column: x => x.ScheduledJobId,
                        principalSchema: "jobs",
                        principalTable: "ScheduledJobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScheduledJobs_Key_Kind_Key_SubjectId",
                schema: "jobs",
                table: "ScheduledJobs",
                columns: new[] { "Key_Kind", "Key_SubjectId" },
                unique: true,
                filter: "\"Status\" = 'Waiting'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScheduledJobAttempts",
                schema: "jobs");

            migrationBuilder.DropTable(
                name: "ScheduledJobs",
                schema: "jobs");
        }
    }
}
