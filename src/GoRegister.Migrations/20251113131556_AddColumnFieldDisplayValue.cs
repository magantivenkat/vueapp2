using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoRegister.Migrations
{
    public partial class AddColumnFieldDisplayValue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EnableApproval",
                table: "MRFClientResponseDetails",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FieldDisplayValue",
                table: "MRFApprovalRuleDetails",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnableApproval",
                table: "MRFClientResponseDetails");

            migrationBuilder.DropColumn(
                name: "FieldDisplayValue",
                table: "MRFApprovalRuleDetails");
        }
    }
}
