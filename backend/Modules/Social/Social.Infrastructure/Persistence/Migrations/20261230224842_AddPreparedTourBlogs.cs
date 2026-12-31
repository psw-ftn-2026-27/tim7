using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Social.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPreparedTourBlogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Sections",
                schema: "social",
                table: "Blogs",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TourId",
                schema: "social",
                table: "Blogs",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PreparedTourBlogs",
                schema: "social",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    TourExecutionId = table.Column<Guid>(type: "uuid", nullable: false),
                    TourId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    UnassignedImages = table.Column<List<string>>(type: "text[]", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreparedTourBlogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreparedTourBlogSections",
                schema: "social",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    KeyPointId = table.Column<Guid>(type: "uuid", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    KeyPointName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Location_Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Location_Longitude = table.Column<double>(type: "double precision", nullable: false),
                    IsPublic = table.Column<bool>(type: "boolean", nullable: false),
                    Sentence = table.Column<string>(type: "text", nullable: true),
                    Images = table.Column<List<string>>(type: "text[]", nullable: false),
                    PreparedTourBlogId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreparedTourBlogSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreparedTourBlogSections_PreparedTourBlogs_PreparedTourBlog~",
                        column: x => x.PreparedTourBlogId,
                        principalSchema: "social",
                        principalTable: "PreparedTourBlogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PreparedTourBlogs_TourExecutionId",
                schema: "social",
                table: "PreparedTourBlogs",
                column: "TourExecutionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PreparedTourBlogSections_PreparedTourBlogId",
                schema: "social",
                table: "PreparedTourBlogSections",
                column: "PreparedTourBlogId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PreparedTourBlogSections",
                schema: "social");

            migrationBuilder.DropTable(
                name: "PreparedTourBlogs",
                schema: "social");

            migrationBuilder.DropColumn(
                name: "Sections",
                schema: "social",
                table: "Blogs");

            migrationBuilder.DropColumn(
                name: "TourId",
                schema: "social",
                table: "Blogs");
        }
    }
}
