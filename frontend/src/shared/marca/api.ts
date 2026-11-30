import { api } from '@/shared/api'
import type { MarcaEmpresa, TipoLogo } from './types'

/** HU-121 (18 § Color y logo de la empresa). */
export const obtenerMarca = (signal?: AbortSignal) => api.get<MarcaEmpresa>('/empresas/marca', { signal }).then((r) => r.data)

export const actualizarColorMarca = (colorMarca: string) =>
  api.put<MarcaEmpresa>('/empresas/marca/color', { colorMarca }).then((r) => r.data)

export function subirLogo(tipo: TipoLogo, archivo: File) {
  const datos = new FormData()
  datos.append('tipo', tipo)
  datos.append('archivo', archivo)
  return api.post<MarcaEmpresa>('/empresas/marca/logos', datos, { timeout: 120_000 }).then((r) => r.data)
}

export const quitarLogo = (tipo: TipoLogo) =>
  api.patch<MarcaEmpresa>(`/empresas/marca/logos/${tipo}/estado`, { activo: false }).then((r) => r.data)

export const restablecerMarca = () => api.post<MarcaEmpresa>('/empresas/marca/restablecimiento').then((r) => r.data)
