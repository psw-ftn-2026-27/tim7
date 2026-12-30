using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSafePurchaseOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SafePurchaseOptions",
                schema: "payment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TourId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SafePurchaseOptions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SafePurchaseOptions_AuthorId",
                schema: "payment",
                table: "SafePurchaseOptions",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_SafePurchaseOptions_TourId",
                schema: "payment",
                table: "SafePurchaseOptions",
                column: "TourId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SafePurchaseOptions",
                schema: "payment");
        }
    }
}
