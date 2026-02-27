using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoRegister.Migrations
{
    public partial class reminderemaildbchanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApproverLink",
                table: "MRFApprvalMAPWithUFR",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApproveRejectResponse",
                table: "MRFApprovalActionDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HttpCode",
                table: "MRFApprovalActionDetails",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApproverLink",
                table: "MRFApprvalMAPWithUFR");

            migrationBuilder.DropColumn(
                name: "ApproveRejectResponse",
                table: "MRFApprovalActionDetails");

            migrationBuilder.DropColumn(
                name: "HttpCode",
                table: "MRFApprovalActionDetails");
        }
    }
}
