import { api } from '@/shared/api'
import type { Panel, VencimientosMes } from '../types/panel'

/** GET /api/panel (HU-087): riesgos, plan, eventos del año y documentos. */
export const obtenerPanel = (signal: AbortSignal) => api.get<Panel>('/panel', { signal }).then((r) => r.data)

/** GET /api/panel/vencimientos (HU-089): las tareas que vencen en el mes (yyyy-MM) y los recordatorios. */
export const obtenerVencimientos = (signal: AbortSignal, mes: string) =>
  api.get<VencimientosMes>('/panel/vencimientos', { params: { mes }, signal }).then((r) => r.data)
