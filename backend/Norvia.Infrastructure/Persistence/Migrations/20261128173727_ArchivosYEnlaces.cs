using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Norvia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ArchivosYEnlaces : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TipoArchivo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Recurso = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    TiposContenido = table.Column<string[]>(type: "text[]", nullable: false),
                    TamanoMaximoMb = table.Column<int>(type: "integer", nullable: false),
                    MaximoPorRecurso = table.Column<int>(type: "integer", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoArchivo", x => x.Id);
                    table.CheckConstraint("CK_TipoArchivoCatalogo_Recurso", "\"Recurso\" IN ('tarea', 'accidente', 'documento', 'vinculo')");
                });

            migrationBuilder.CreateTable(
                name: "Archivo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uuid", nullable: false),
                    TipoArchivoId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClaveObjeto = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    NombreOriginal = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                    TipoContenido = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TamanoBytes = table.Column<long>(type: "bigint", nullable: false),
                    HashSha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    SubidoPorId = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaSubida = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Archivo", x => x.Id);
                    table.UniqueConstraint("AK_Archivo_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_Archivo_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Archivo_TipoArchivo_TipoArchivoId",
                        column: x => x.TipoArchivoId,
                        principalTable: "TipoArchivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Archivo_VinculoEmpresa_EmpresaId_SubidoPorId",
                        columns: x => new { x.EmpresaId, x.SubidoPorId },
                        principalTable: "VinculoEmpresa",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ArchivoAccidente",
                columns: table => new
                {
                    EmpresaId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccidenteId = table.Column<Guid>(type: "uuid", nullable: false),
                    ArchivoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivoAccidente", x => new { x.EmpresaId, x.AccidenteId, x.ArchivoId });
                    table.ForeignKey(
                        name: "FK_ArchivoAccidente_Accidente_EmpresaId_AccidenteId",
                        columns: x => new { x.EmpresaId, x.AccidenteId },
                        principalTable: "Accidente",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArchivoAccidente_Archivo_EmpresaId_ArchivoId",
                        columns: x => new { x.EmpresaId, x.ArchivoId },
                        principalTable: "Archivo",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ArchivoDocumento",
                columns: table => new
                {
                    EmpresaId = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentoId = table.Column<Guid>(type: "uuid", nullable: false),
                    ArchivoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivoDocumento", x => new { x.EmpresaId, x.DocumentoId, x.ArchivoId });
                    table.ForeignKey(
                        name: "FK_ArchivoDocumento_Archivo_EmpresaId_ArchivoId",
                        columns: x => new { x.EmpresaId, x.ArchivoId },
                        principalTable: "Archivo",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArchivoDocumento_Documento_EmpresaId_DocumentoId",
                        columns: x => new { x.EmpresaId, x.DocumentoId },
                        principalTable: "Documento",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ArchivoTarea",
                columns: table => new
                {
                    EmpresaId = table.Column<Guid>(type: "uuid", nullable: false),
                    TareaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ArchivoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivoTarea", x => new { x.EmpresaId, x.TareaId, x.ArchivoId });
                    table.ForeignKey(
                        name: "FK_ArchivoTarea_Archivo_EmpresaId_ArchivoId",
                        columns: x => new { x.EmpresaId, x.ArchivoId },
                        principalTable: "Archivo",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArchivoTarea_Tarea_EmpresaId_TareaId",
                        columns: x => new { x.EmpresaId, x.TareaId },
                        principalTable: "Tarea",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ArchivoVinculo",
                columns: table => new
                {
                    EmpresaId = table.Column<Guid>(type: "uuid", nullable: false),
                    VinculoEmpresaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ArchivoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivoVinculo", x => new { x.EmpresaId, x.VinculoEmpresaId, x.ArchivoId });
                    table.ForeignKey(
                        name: "FK_ArchivoVinculo_Archivo_EmpresaId_ArchivoId",
                        columns: x => new { x.EmpresaId, x.ArchivoId },
                        principalTable: "Archivo",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArchivoVinculo_VinculoEmpresa_EmpresaId_VinculoEmpresaId",
                        columns: x => new { x.EmpresaId, x.VinculoEmpresaId },
                        principalTable: "VinculoEmpresa",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Archivo_EmpresaId_SubidoPorId",
                table: "Archivo",
                columns: new[] { "EmpresaId", "SubidoPorId" });

            migrationBuilder.CreateIndex(
                name: "IX_Archivo_EmpresaId_TipoArchivoId_Activo",
                table: "Archivo",
                columns: new[] { "EmpresaId", "TipoArchivoId", "Activo" });

            migrationBuilder.CreateIndex(
                name: "IX_Archivo_TipoArchivoId",
                table: "Archivo",
                column: "TipoArchivoId");

            migrationBuilder.CreateIndex(
                name: "IX_ArchivoAccidente_EmpresaId_ArchivoId",
                table: "ArchivoAccidente",
                columns: new[] { "EmpresaId", "ArchivoId" });

            migrationBuilder.CreateIndex(
                name: "IX_ArchivoDocumento_EmpresaId_ArchivoId",
                table: "ArchivoDocumento",
                columns: new[] { "EmpresaId", "ArchivoId" });

            migrationBuilder.CreateIndex(
                name: "IX_ArchivoTarea_EmpresaId_ArchivoId",
                table: "ArchivoTarea",
                columns: new[] { "EmpresaId", "ArchivoId" });

            migrationBuilder.CreateIndex(
                name: "IX_ArchivoVinculo_EmpresaId_ArchivoId",
                table: "ArchivoVinculo",
                columns: new[] { "EmpresaId", "ArchivoId" });

            migrationBuilder.CreateIndex(
                name: "IX_TipoArchivo_Codigo",
                table: "TipoArchivo",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArchivoAccidente");

            migrationBuilder.DropTable(
                name: "ArchivoDocumento");

            migrationBuilder.DropTable(
                name: "ArchivoTarea");

            migrationBuilder.DropTable(
                name: "ArchivoVinculo");

            migrationBuilder.DropTable(
                name: "Archivo");

            migrationBuilder.DropTable(
                name: "TipoArchivo");
        }
    }
}
