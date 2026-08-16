using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restoranko.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderDraftIndexAndSupplierOrderNavigation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create the replacement index before dropping the old one - MySQL needs some index
            // covering RestaurantId at all times to back the Orders -> Restaurants FK, and the new
            // composite index (RestaurantId first) satisfies that just as well.
            migrationBuilder.CreateIndex(
                name: "IX_Orders_RestaurantId_CreatedByUserId_Status",
                table: "Orders",
                columns: new[] { "RestaurantId", "CreatedByUserId", "Status" });

            migrationBuilder.DropIndex(
                name: "IX_Orders_RestaurantId",
                table: "Orders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Orders_RestaurantId",
                table: "Orders",
                column: "RestaurantId");

            migrationBuilder.DropIndex(
                name: "IX_Orders_RestaurantId_CreatedByUserId_Status",
                table: "Orders");
        }
    }
}
