using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Norvia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class IndiceTareasPorFechaLimite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Tarea_EmpresaId_FechaLimite",
                table: "Tarea",
                columns: new[] { "EmpresaId", "FechaLimite" },
                filter: "\"Estado\" IN ('pendiente', 'en_progreso')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tarea_EmpresaId_FechaLimite",
                table: "Tarea");
        }
    }
}
