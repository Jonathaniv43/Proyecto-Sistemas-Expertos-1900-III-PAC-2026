namespace Norvia.Application.Features.Archivos.Common;

/// <summary>Discriminador del recurso al que pertenece un Archivo, para aplicar las reglas de acceso fino.</summary>
public abstract record ContextoArchivo;

public sealed record ContextoArchivoTarea(
    Guid TareaId, Guid? ResponsableId, bool TareaCompletada) : ContextoArchivo;

public sealed record ContextoArchivoEvento(Guid AccidenteId) : ContextoArchivo;

public sealed record ContextoArchivoDocumento(Guid DocumentoId, bool EstaVigente) : ContextoArchivo;

public sealed record ContextoArchivoVinculo(Guid VinculoEmpresaId, bool EsFotografia) : ContextoArchivo;
