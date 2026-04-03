using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BhutanStay.Db.Migrations
{
    public partial class Property_Account_No_Name_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "account_name",
                table: "property",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "account_no",
                table: "property",
                type: "character varying(15)",
                maxLength: 15,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "account_name",
                table: "property");

            migrationBuilder.DropColumn(
                name: "account_no",
                table: "property");
        }
    }
}
