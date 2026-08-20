using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restoranko.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MovePhoneNumberToRestaurantUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add the new column first and copy existing values across before dropping the old
            // columns - the scaffolded migration dropped RestaurantManagers/RestaurantChainAdmins
            // PhoneNumber before RestaurantUsers.PhoneNumber existed to receive it, which would
            // have silently wiped every existing phone number.
            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "RestaurantUsers",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql(@"
                UPDATE RestaurantUsers ru
                INNER JOIN RestaurantManagers rm ON ru.Id = rm.Id
                SET ru.PhoneNumber = rm.PhoneNumber;
            ");

            migrationBuilder.Sql(@"
                UPDATE RestaurantUsers ru
                INNER JOIN RestaurantChainAdmins rca ON ru.Id = rca.Id
                SET ru.PhoneNumber = rca.PhoneNumber;
            ");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "RestaurantManagers");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "RestaurantChainAdmins");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "RestaurantManagers",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "RestaurantChainAdmins",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql(@"
                UPDATE RestaurantManagers rm
                INNER JOIN RestaurantUsers ru ON rm.Id = ru.Id
                SET rm.PhoneNumber = ru.PhoneNumber;
            ");

            migrationBuilder.Sql(@"
                UPDATE RestaurantChainAdmins rca
                INNER JOIN RestaurantUsers ru ON rca.Id = ru.Id
                SET rca.PhoneNumber = ru.PhoneNumber;
            ");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "RestaurantUsers");
        }
    }
}
