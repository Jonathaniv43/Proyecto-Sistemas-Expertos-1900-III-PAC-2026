import { api } from '@/shared/api'
import type { Panel } from '../types/panel'

/** GET /api/panel (HU-087): riesgos, plan, eventos del año y documentos. */
export const obtenerPanel = (signal: AbortSignal) => api.get<Panel>('/panel', { signal }).then((r) => r.data)
