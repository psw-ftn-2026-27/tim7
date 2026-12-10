using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDiscountedCartPrices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Price",
                schema: "payment",
                table: "OrderItems",
                newName: "OriginalPrice");

            migrationBuilder.AddColumn<int>(
                name: "PaidPrice",
                schema: "payment",
                table: "PurchaseTokens",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DiscountedPrice",
                schema: "payment",
                table: "OrderItems",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaidPrice",
                schema: "payment",
                table: "PurchaseTokens");

            migrationBuilder.DropColumn(
                name: "DiscountedPrice",
                schema: "payment",
                table: "OrderItems");

            migrationBuilder.RenameColumn(
                name: "OriginalPrice",
                schema: "payment",
                table: "OrderItems",
                newName: "Price");
        }
    }
}
