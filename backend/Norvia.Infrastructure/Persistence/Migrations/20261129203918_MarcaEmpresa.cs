using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Norvia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MarcaEmpresa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_TipoArchivoCatalogo_Recurso",
                table: "TipoArchivo");

            migrationBuilder.AddColumn<string>(
                name: "ColorMarca",
                table: "Empresa",
                type: "character(7)",
                fixedLength: true,
                maxLength: 7,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ArchivoEmpresa",
                columns: table => new
                {
                    EmpresaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ArchivoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivoEmpresa", x => new { x.EmpresaId, x.ArchivoId });
                    table.ForeignKey(
                        name: "FK_ArchivoEmpresa_Archivo_EmpresaId_ArchivoId",
                        columns: x => new { x.EmpresaId, x.ArchivoId },
                        principalTable: "Archivo",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArchivoEmpresa_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_TipoArchivoCatalogo_Recurso",
                table: "TipoArchivo",
                sql: "\"Recurso\" IN ('tarea', 'accidente', 'documento', 'vinculo', 'empresa')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Empresa_ColorMarca",
                table: "Empresa",
                sql: "\"ColorMarca\" ~ '^#[0-9A-F]{6}$'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArchivoEmpresa");

            migrationBuilder.DropCheckConstraint(
                name: "CK_TipoArchivoCatalogo_Recurso",
                table: "TipoArchivo");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Empresa_ColorMarca",
                table: "Empresa");

            migrationBuilder.DropColumn(
                name: "ColorMarca",
                table: "Empresa");

            migrationBuilder.AddCheckConstraint(
                name: "CK_TipoArchivoCatalogo_Recurso",
                table: "TipoArchivo",
                sql: "\"Recurso\" IN ('tarea', 'accidente', 'documento', 'vinculo')");
        }
    }
}
