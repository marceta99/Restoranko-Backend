using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restoranko.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRestaurantManagerAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RestaurantManagerAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ManagerId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RestaurantId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestaurantManagerAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RestaurantManagerAssignments_RestaurantManagers_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "RestaurantManagers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RestaurantManagerAssignments_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantManagerAssignments_ManagerId_RestaurantId",
                table: "RestaurantManagerAssignments",
                columns: new[] { "ManagerId", "RestaurantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantManagerAssignments_RestaurantId",
                table: "RestaurantManagerAssignments",
                column: "RestaurantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RestaurantManagerAssignments");
        }
    }
}
