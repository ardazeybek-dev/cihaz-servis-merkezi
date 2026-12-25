using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CihazServis.Infrastructure.Veri.Migrations
{
    /// <inheritdoc />
    public partial class TurkceArama : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "KurumAdi",
                schema: "servis",
                table: "ServisTalepleri",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                collation: "Turkish_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AdSoyad",
                schema: "servis",
                table: "ServisTalepleri",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                collation: "Turkish_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "KurumAdi",
                schema: "servis",
                table: "ServisTalepleri",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldCollation: "Turkish_CI_AS");

            migrationBuilder.AlterColumn<string>(
                name: "AdSoyad",
                schema: "servis",
                table: "ServisTalepleri",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldCollation: "Turkish_CI_AS");
        }
    }
}
