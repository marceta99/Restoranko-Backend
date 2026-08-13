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
            migrationBuilder.DropIndex(
                name: "IX_Orders_RestaurantId",
                table: "Orders");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_RestaurantId_CreatedByUserId_Status",
                table: "Orders",
                columns: new[] { "RestaurantId", "CreatedByUserId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_RestaurantId_CreatedByUserId_Status",
                table: "Orders");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_RestaurantId",
                table: "Orders",
                column: "RestaurantId");
        }
    }
}
