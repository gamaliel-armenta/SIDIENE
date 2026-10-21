using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIDIENE.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPasswordHashPersonal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ApellidoMaterno",
                table: "Personal",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Personal",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UltimoLogin",
                table: "Personal",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personal_Correo",
                table: "Personal",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personal_Estado",
                table: "Personal",
                column: "Estado");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Personal_Correo",
                table: "Personal");

            migrationBuilder.DropIndex(
                name: "IX_Personal_Estado",
                table: "Personal");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Personal");

            migrationBuilder.DropColumn(
                name: "UltimoLogin",
                table: "Personal");

            migrationBuilder.AlterColumn<string>(
                name: "ApellidoMaterno",
                table: "Personal",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
