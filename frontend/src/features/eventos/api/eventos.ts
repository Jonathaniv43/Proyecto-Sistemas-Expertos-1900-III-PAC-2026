import { api } from '@/shared/api'
import { TIEMPO_SUBIDA_MS } from '@/shared/archivos'
import type {
  CrearMedidaRequest,
  EstadisticasEventos,
  Evento,
  EventoDetalle,
  FiltrosEventos,
  MedidaCorrectiva,
  Persona,
  RegistrarInvestigacionRequest,
  ReportarEventoRequest,
  RiesgoDeMatriz,
  RiesgoDelEvento,
} from '../types/eventos'

/** Reporta un evento de forma anónima (HU-047) con evidencias en el mismo multipart. */
export function reportarEvento(
  datos: ReportarEventoRequest,
  archivos: { archivo: File; codigoTipo: string }[],
  onProgreso?: (porcentaje: number) => void,
) {
  const form = new FormData()
  form.append('tipo', datos.tipo)
  if (datos.estadoEnfermedad) form.append('estadoEnfermedad', datos.estadoEnfermedad)
  form.append('esGrave', String(datos.esGrave))
  form.append('fechaHoraEvento', datos.fechaHoraEvento)
  if (datos.lugar) form.append('lugar', datos.lugar)
  form.append('descripcion', datos.descripcion)
  for (const item of archivos) {
    form.append('archivos', item.archivo)
    form.append('codigosTipoArchivo', item.codigoTipo)
  }
  return api
    .post<Evento>('/eventos', form, {
      timeout: TIEMPO_SUBIDA_MS,
      onUploadProgress: (e) => {
        if (onProgreso && e.total) onProgreso(Math.round((e.loaded / e.total) * 100))
      },
    })
    .then((r) => r.data)
}

/** Eventos de la empresa, el último recibido primero, con filtros (admin y Responsable SST). */
export const listarEventos = (signal: AbortSignal, filtros: FiltrosEventos = {}) =>
  api.get<Evento[]>('/eventos', { signal, params: filtros }).then((r) => r.data)

export const obtenerEvento = (signal: AbortSignal, id: string) => api.get<EventoDetalle>(`/eventos/${id}`, { signal }).then((r) => r.data)

/**
 * Registra o corrige la investigación (HU-049); el evento queda en investigación. 400 `eventos.investigador_invalido`
 * o `eventos.fecha_investigacion_invalida`; 409 `eventos.terminado`.
 */
export const registrarInvestigacion = (id: string, datos: RegistrarInvestigacionRequest) =>
  api.put<EventoDetalle>(`/eventos/${id}/investigacion`, datos).then((r) => r.data)

/** Cierra el evento. 409 `eventos.sin_investigacion` o `eventos.sin_medidas` (RN-28). */
export const cerrarEvento = (id: string) => api.post<EventoDetalle>(`/eventos/${id}/cierre`).then((r) => r.data)

/** Descarta un reporte falso, duplicado o inválido, con motivo opcional (RN-28). */
export const descartarEvento = (id: string, motivo: string) =>
  api.patch<EventoDetalle>(`/eventos/${id}/descarte`, { motivo: motivo.trim() || undefined }).then((r) => r.data)

/**
 * Quiénes pueden investigar o ser responsables de una medida: las mismas personas que pueden tener tareas del plan
 * (vínculos activos, sin encuestados).
 */
export const listarPersonas = (signal: AbortSignal) =>
  api.get<Persona[]>('/plan-trabajo/responsables', { signal }).then((r) => r.data)

/** Medidas correctivas del evento con su avance (HU-050): las abiertas primero, por fecha límite. */
export const listarMedidas = (signal: AbortSignal, id: string) =>
  api.get<MedidaCorrectiva[]>(`/eventos/${id}/medidas-correctivas`, { signal }).then((r) => r.data)

/**
 * Agrega una medida, que queda como tarea del plan con origen en el evento. 400 `eventos.responsable_invalido` o
 * `eventos.fecha_pasada`; 409 `eventos.terminado`.
 */
export const crearMedida = (id: string, datos: CrearMedidaRequest) =>
  api.post<MedidaCorrectiva>(`/eventos/${id}/medidas-correctivas`, datos).then((r) => r.data)

/** Riesgos que el evento reveló y los que se reevaluaron a raíz de él (HU-051). */
export const listarRiesgosDelEvento = (signal: AbortSignal, id: string) =>
  api.get<RiesgoDelEvento[]>(`/eventos/${id}/riesgos`, { signal }).then((r) => r.data)

/** Riesgos de la matriz (confirmados), para elegir cuál reevaluar tras el evento. */
export const listarRiesgosDeMatriz = (signal: AbortSignal) => api.get<RiesgoDeMatriz[]>('/riesgos', { signal }).then((r) => r.data)

/** Cuántos eventos hubo entre dos fechas (aaaa-mm-dd, incluidas), por tipo, gravedad y mes (HU-052). */
export const obtenerEstadisticas = (signal: AbortSignal, periodo: { desde: string; hasta: string }) =>
  api.get<EstadisticasEventos>('/eventos/estadisticas', { signal, params: periodo }).then((r) => r.data)
