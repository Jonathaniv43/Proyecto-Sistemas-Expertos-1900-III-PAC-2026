using Norvia.Domain.Entities.Accidentes;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Application.Features.Eventos.ReportarEvento;

public interface IReportarEventoRepositorio
{
    void Agregar(Accidente evento);

    // Métodos de archivos: no necesitan TipoArchivoCatalogo (ya validado por ArchivoValidator).
    void AgregarArchivo(Archivo archivo);
    void AgregarEnlace(ArchivoAccidente enlace);
}
