using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ekinox.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAddressesJson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AddressesJson",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddressesJson",
                table: "Users");
        }
    }
}
