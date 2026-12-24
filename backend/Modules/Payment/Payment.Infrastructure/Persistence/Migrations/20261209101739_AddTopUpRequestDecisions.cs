using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTopUpRequestDecisions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Decision_AdministratorId",
                schema: "payment",
                table: "TopUpRequests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Decision_DecidedAt",
                schema: "payment",
                table: "TopUpRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Decision_DepositId",
                schema: "payment",
                table: "TopUpRequests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Decision_RejectionReason",
                schema: "payment",
                table: "TopUpRequests",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Decision_AdministratorId",
                schema: "payment",
                table: "TopUpRequests");

            migrationBuilder.DropColumn(
                name: "Decision_DecidedAt",
                schema: "payment",
                table: "TopUpRequests");

            migrationBuilder.DropColumn(
                name: "Decision_DepositId",
                schema: "payment",
                table: "TopUpRequests");

            migrationBuilder.DropColumn(
                name: "Decision_RejectionReason",
                schema: "payment",
                table: "TopUpRequests");
        }
    }
}
