using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restoranko.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesRepresentativeToPriceReminderMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RelatedSalesRepresentativeId",
                table: "PriceReminderMessages",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.CreateIndex(
                name: "IX_PriceReminderMessages_RelatedSalesRepresentativeId",
                table: "PriceReminderMessages",
                column: "RelatedSalesRepresentativeId");

            migrationBuilder.AddForeignKey(
                name: "FK_PriceReminderMessages_SalesRepresentatives_RelatedSalesRepre~",
                table: "PriceReminderMessages",
                column: "RelatedSalesRepresentativeId",
                principalTable: "SalesRepresentatives",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PriceReminderMessages_SalesRepresentatives_RelatedSalesRepre~",
                table: "PriceReminderMessages");

            migrationBuilder.DropIndex(
                name: "IX_PriceReminderMessages_RelatedSalesRepresentativeId",
                table: "PriceReminderMessages");

            migrationBuilder.DropColumn(
                name: "RelatedSalesRepresentativeId",
                table: "PriceReminderMessages");
        }
    }
}
