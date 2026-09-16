using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityMasterclass.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCompanyRoleStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoles_Companies_CompanyId",
                table: "AspNetRoles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_CompanyId",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "AspNetRoles");

            migrationBuilder.AddColumn<int>(
                name: "CompanyRoleId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CompanyRoleId",
                table: "AspNetUsers",
                column: "CompanyRoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_CompanyRoles_CompanyRoleId",
                table: "AspNetUsers",
                column: "CompanyRoleId",
                principalTable: "CompanyRoles",
                principalColumn: "CompanyRoleId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_CompanyRoles_CompanyRoleId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_CompanyRoleId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CompanyRoleId",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "CompanyId",
                table: "AspNetRoles",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_CompanyId",
                table: "AspNetRoles",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoles_Companies_CompanyId",
                table: "AspNetRoles",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
