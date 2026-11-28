using Norvia.Application.Common.Resultados;
using Norvia.Domain.Entities.Acceso;

namespace Norvia.Application.Features.Archivos.Common;

/// <summary>
/// Reglas de acceso para desactivar un archivo, extraídas de DesactivarArchivoServicio para reutilizarlas
/// al calcular PuedeDesactivar en las listas (D14, plan-almacenamiento.md, Fase 2).
/// </summary>
public static class ReglaDesactivarArchivo
{
    /// <summary>Devuelve null si el vínculo puede desactivar; un Error específico si no.</summary>
    public static Error? VerificarAcceso(ContextoArchivo contexto, short rolId, Guid vinculoId) =>
        contexto switch
        {
            ContextoArchivoTarea ctx when ctx.TareaCompletada => Errores.TareaCompletada,
            ContextoArchivoTarea ctx when rolId is Rol.ColaboradorId && ctx.ResponsableId != vinculoId =>
                Errores.TareaAjena,

            // Solo responsable_sst puede desactivar evidencia de evento (Fase 2: admin solo ve).
            ContextoArchivoEvento _ when rolId is not Rol.ResponsableSstId => Errores.AccesoDenegado,

            ContextoArchivoDocumento ctx when rolId is Rol.ColaboradorId or Rol.EncuestadoId &&
                ctx.EstaVigente => Errores.DocumentoVigente,
            ContextoArchivoDocumento _ when rolId is Rol.ColaboradorId or Rol.EncuestadoId =>
                Errores.AccesoDenegado,

            ContextoArchivoVinculo ctx when rolId is Rol.ColaboradorId or Rol.EncuestadoId &&
                ctx.VinculoEmpresaId != vinculoId => Errores.VinculoAjeno,

            _ when rolId is Rol.EncuestadoId => Errores.AccesoDenegado,
            _ => null
        };

    /// <summary>Versión booleana para calcular el campo PuedeDesactivar en listados.</summary>
    public static bool PuedeDesactivar(ContextoArchivo contexto, short rolId, Guid vinculoId) =>
        VerificarAcceso(contexto, rolId, vinculoId) is null;
}
