import { api } from '@/shared/api'
import type {
  DocumentoDetalle,
  DocumentoResumen,
  DocumentoVigente,
  DocumentoVigenteResumen,
  GenerarDocumentoRequest,
  ImpresionDocumentosVigentes,
  PlantillaDisponible,
  VersionResumen,
} from '../types/documentos'

/** Plantillas del rubro de la empresa (HU-070). 409 `documentos.sin_rubro` si el perfil no tiene rubro. */
export const listarPlantillas = (signal: AbortSignal) =>
  api.get<PlantillaDisponible[]>('/documentos/plantillas', { signal }).then((r) => r.data)

/**
 * Genera el borrador desde una plantilla (HU-070). 404 `documentos.plantilla_no_disponible` si la desactivaron o ya
 * no es del rubro; 409 `documentos.sin_rubro`.
 */
export const generarDocumento = (datos: GenerarDocumentoRequest) =>
  api.post<DocumentoDetalle>('/documentos/generacion', datos).then((r) => r.data)

/** Reemplaza el contenido del borrador (HU-071). 409 `documentos.sin_borrador` si ya no hay borrador (RN-50). */
export const editarBorrador = (id: string, contenido: string) =>
  api.put<DocumentoDetalle>(`/documentos/${id}/borrador`, { contenido }).then((r) => r.data)

/**
 * Aprueba el borrador y lo deja vigente (HU-072); si es una política, Norvia avisa a los vínculos activos (RN-75).
 * 409 `documentos.por_completar` si quedan datos por completar y `documentos.sin_borrador` si ya no hay borrador.
 */
export const aprobarDocumento = (id: string) =>
  api.post<DocumentoDetalle>(`/documentos/${id}/aprobacion`).then((r) => r.data)

/**
 * Crea una versión nueva en borrador copiando el contenido de la vigente (HU-073, RN-50).
 * 409 `documentos.ya_tiene_borrador` si ya existe un borrador; `documentos.sin_vigente` si no hay versión vigente.
 */
export const crearVersionNueva = (id: string) =>
  api.post<DocumentoDetalle>(`/documentos/${id}/versiones`).then((r) => r.data)

/** Historial de versiones del documento, de la más reciente a la primera (HU-073). */
export const listarVersiones = (signal: AbortSignal, id: string) =>
  api.get<VersionResumen[]>(`/documentos/${id}/versiones`, { signal }).then((r) => r.data)

/** Consulta una versión concreta de un documento (HU-073). 404 si no existe o pertenece a otra empresa. */
export const obtenerVersion = (signal: AbortSignal, id: string, versionId: string) =>
  api.get<DocumentoDetalle>(`/documentos/${id}/versiones/${versionId}`, { signal }).then((r) => r.data)

export const listarDocumentos = (signal: AbortSignal) => api.get<DocumentoResumen[]>('/documentos', { signal }).then((r) => r.data)

export const obtenerDocumento = (signal: AbortSignal, id: string) =>
  api.get<DocumentoDetalle>(`/documentos/${id}`, { signal }).then((r) => r.data)

/** Documentos vigentes de la empresa (HU-074), para todas las personas; `buscar` filtra por título. */
export const listarVigentes = (signal: AbortSignal, buscar: string) =>
  api.get<DocumentoVigenteResumen[]>('/documentos/vigentes', { signal, params: buscar ? { buscar } : {} }).then((r) => r.data)

/** La versión vigente de un documento (HU-074). 404 si no existe o solo tiene un borrador. */
export const obtenerVigente = (signal: AbortSignal, id: string) =>
  api.get<DocumentoVigente>(`/documentos/vigentes/${id}`, { signal }).then((r) => r.data)

/** Todas las versiones vigentes con los datos de la empresa, para imprimirlas juntas (HU-076). Admin y Responsable SST. */
export const obtenerImpresionVigentes = (signal: AbortSignal) =>
  api.get<ImpresionDocumentosVigentes>('/documentos/vigentes/impresion', { signal }).then((r) => r.data)
