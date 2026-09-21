using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityMasterclass.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageCompany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Messages tablosuna CompanyId ekle.
            migrationBuilder.AddColumn<string>(
                name: "CompanyId",
                table: "Messages",
                type: "nvarchar(450)",
                nullable: true);

            // =========================================
            // ESKİ MESAJLARI TENANT'A BAĞLA
            // =========================================
            // Sadece gönderen ve alıcı aynı firmadaysa
            // CompanyId değerini dolduruyoruz.
            migrationBuilder.Sql(@"
        UPDATE m
        SET m.CompanyId = sender.CompanyId
        FROM Messages m
        INNER JOIN AspNetUsers sender
            ON m.SenderId = sender.Id
        INNER JOIN AspNetUsers receiver
            ON m.ReceiverId = receiver.Id
        WHERE sender.CompanyId IS NOT NULL
          AND sender.CompanyId = receiver.CompanyId
          AND m.CompanyId IS NULL;
    ");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_CompanyId",
                table: "Messages",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Companies_CompanyId",
                table: "Messages",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Companies_CompanyId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_CompanyId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Messages");
        }
    }
}
