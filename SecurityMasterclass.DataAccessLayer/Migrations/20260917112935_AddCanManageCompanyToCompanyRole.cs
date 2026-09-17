using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityMasterclass.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddCanManageCompanyToCompanyRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanManageCompany",
                table: "CompanyRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanManageCompany",
                table: "CompanyRoles");
        }
    }
}
