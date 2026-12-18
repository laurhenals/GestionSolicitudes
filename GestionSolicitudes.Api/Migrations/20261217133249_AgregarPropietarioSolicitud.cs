using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionSolicitudes.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarPropietarioSolicitud : Migration
    {
        /// <inheritdoc />

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "Solicitudes",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(
                @"UPDATE ""Solicitudes""
                  SET ""UsuarioId"" = 1
                  WHERE ""UsuarioId"" IS NULL;");

            migrationBuilder.AlterColumn<int>(
                name: "UsuarioId",
                table: "Solicitudes",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Solicitudes_UsuarioId",
                table: "Solicitudes",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Solicitudes_Usuarios_UsuarioId",
                table: "Solicitudes",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Solicitudes_Usuarios_UsuarioId",
                table: "Solicitudes");

            migrationBuilder.DropIndex(
                name: "IX_Solicitudes_UsuarioId",
                table: "Solicitudes");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "Solicitudes");
        }
    }
}
