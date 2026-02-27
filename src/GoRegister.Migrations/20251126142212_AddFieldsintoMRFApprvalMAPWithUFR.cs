using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoRegister.Migrations
{
    public partial class AddFieldsintoMRFApprvalMAPWithUFR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "MRFApprvalMAPWithUFR",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "MRFApprvalMAPWithUFR",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "MRFApprvalMAPWithUFR",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "MRFApprvalMAPWithUFR");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "MRFApprvalMAPWithUFR");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "MRFApprvalMAPWithUFR");
        }
    }
}
