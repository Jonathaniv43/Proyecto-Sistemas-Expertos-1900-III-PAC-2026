import { api } from '@/shared/api'
import type { Archivo, ListaArchivos, RecursoArchivo, TipoPermitido, UrlDescarga } from './types'

const SUBIDA_MS = 120_000

export const listarTiposArchivo = (signal: AbortSignal, recurso: RecursoArchivo) =>
  api.get<TipoPermitido[]>('/tipos-archivo', { signal, params: { recurso } }).then((r) => r.data)

export const listarArchivos = (signal: AbortSignal, ruta: string) =>
  api.get<ListaArchivos>(ruta, { signal }).then((r) => r.data)

export const subirArchivo = (
  ruta: string,
  archivo: File,
  codigoTipoArchivo: string,
  onProgreso?: (porcentaje: number) => void,
) => {
  const datos = new FormData()
  datos.append('archivo', archivo)
  datos.append('codigoTipoArchivo', codigoTipoArchivo)
  return api
    .post<Archivo>(ruta, datos, {
      timeout: SUBIDA_MS,
      onUploadProgress: (e) => {
        if (onProgreso && e.total) onProgreso(Math.round((e.loaded / e.total) * 100))
      },
    })
    .then((r) => r.data)
}

export const urlDescarga = (id: string) => api.get<UrlDescarga>(`/archivos/${id}/descarga`).then((r) => r.data)

export const desactivarArchivo = (id: string) => api.patch(`/archivos/${id}/estado`)

export const TIEMPO_SUBIDA_MS = SUBIDA_MS
