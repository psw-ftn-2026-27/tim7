using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exploration.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTourNarrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TourNarrations",
                schema: "exploration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TourId = table.Column<Guid>(type: "uuid", nullable: false),
                    VoiceSettings_Voice = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VoiceSettings_Speed = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourNarrations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AudioRecordings",
                schema: "exploration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    KeyPointId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false),
                    VoiceSettings_Voice = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VoiceSettings_Speed = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    GeneratedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    File = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TourNarrationId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AudioRecordings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AudioRecordings_TourNarrations_TourNarrationId",
                        column: x => x.TourNarrationId,
                        principalSchema: "exploration",
                        principalTable: "TourNarrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AudioRecordings_TourNarrationId",
                schema: "exploration",
                table: "AudioRecordings",
                column: "TourNarrationId");

            migrationBuilder.CreateIndex(
                name: "IX_TourNarrations_TourId",
                schema: "exploration",
                table: "TourNarrations",
                column: "TourId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AudioRecordings",
                schema: "exploration");

            migrationBuilder.DropTable(
                name: "TourNarrations",
                schema: "exploration");
        }
    }
}
