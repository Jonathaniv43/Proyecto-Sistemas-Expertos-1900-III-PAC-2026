using Norvia.Application.Features.Eventos.ReportarEvento;
using Norvia.Domain.Entities.Accidentes;
using Norvia.Domain.Entities.Archivos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Eventos;

public sealed class ReportarEventoRepositorio(NorviaDbContext db) : IReportarEventoRepositorio
{
    public void Agregar(Accidente evento) => db.Accidente.Add(evento);

    public void AgregarArchivo(Archivo archivo) => db.Archivo.Add(archivo);

    public void AgregarEnlace(ArchivoAccidente enlace) => db.ArchivoAccidente.Add(enlace);
}
