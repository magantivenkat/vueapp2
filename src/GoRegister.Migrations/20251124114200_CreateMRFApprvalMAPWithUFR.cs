using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoRegister.Migrations
{
    public partial class CreateMRFApprvalMAPWithUFR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserFormResponseId",
                table: "MRFApprovalActionDetails",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MRFApprvalMAPWithUFR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserFormResponseId = table.Column<int>(type: "int", nullable: false),
                    UserGUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientGUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MRFApprvalMAPWithUFR", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MRFApprvalMAPWithUFR");

            migrationBuilder.DropColumn(
                name: "UserFormResponseId",
                table: "MRFApprovalActionDetails");
        }
    }
}
