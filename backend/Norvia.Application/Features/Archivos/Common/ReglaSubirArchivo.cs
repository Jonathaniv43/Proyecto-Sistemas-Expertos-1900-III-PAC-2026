using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.Common;

/// <summary>
/// Reglas de acceso para saber si el vínculo actual puede subir archivos a un recurso (D14, Fase 2).
/// El backend decide qué botones se ven: el frontend consulta esta lógica a través de PuedeSubir
/// en ListaArchivosResponseDto.
/// </summary>
public static class ReglaSubirArchivo
{
    public static bool PuedeSubirEnTarea(short rolId, Guid vinculoId, Guid? tareaResponsableId, EstadoTarea estadoTarea) =>
        estadoTarea != EstadoTarea.Completada && (
            rolId is Rol.AdminEmpresaId or Rol.ResponsableSstId ||
            (rolId is Rol.ColaboradorId && tareaResponsableId == vinculoId));

    // Fase 2: solo quien reporta adjunta, y solo al reportar (en el mismo POST). Nunca después.
    public static bool PuedeSubirEnEvento() => false;

    public static bool PuedeSubirEnDocumento(short rolId, bool tieneVersionBorrador) =>
        (rolId is Rol.AdminEmpresaId or Rol.ResponsableSstId) && tieneVersionBorrador;

    public static bool PuedeSubirEnVinculo(short rolId, Guid vinculoId, Guid vinculoEnlaceId) =>
        rolId is Rol.AdminEmpresaId or Rol.ResponsableSstId ||
        vinculoEnlaceId == vinculoId;
}
