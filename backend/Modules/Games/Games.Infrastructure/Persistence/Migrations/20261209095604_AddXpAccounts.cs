using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddXpAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "XpAccounts",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XpAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EarnedTitles",
                schema: "games",
                columns: table => new
                {
                    XpAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    EarnedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EarnedTitles", x => new { x.XpAccountId, x.Id });
                    table.ForeignKey(
                        name: "FK_EarnedTitles_XpAccounts_XpAccountId",
                        column: x => x.XpAccountId,
                        principalSchema: "games",
                        principalTable: "XpAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "XpGains",
                schema: "games",
                columns: table => new
                {
                    XpAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Amount = table.Column<int>(type: "integer", nullable: false),
                    GainedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XpGains", x => new { x.XpAccountId, x.Id });
                    table.ForeignKey(
                        name: "FK_XpGains_XpAccounts_XpAccountId",
                        column: x => x.XpAccountId,
                        principalSchema: "games",
                        principalTable: "XpAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_XpAccounts_UserId",
                schema: "games",
                table: "XpAccounts",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EarnedTitles",
                schema: "games");

            migrationBuilder.DropTable(
                name: "XpGains",
                schema: "games");

            migrationBuilder.DropTable(
                name: "XpAccounts",
                schema: "games");
        }
    }
}
