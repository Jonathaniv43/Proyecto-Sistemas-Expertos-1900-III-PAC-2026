import { useSyncExternalStore } from 'react'
import { obtenerMarca } from './api'
import { aplicarMarca } from './escala'
import type { MarcaEmpresa } from './types'

/**
 * Marca vigente de la sesión de empresa (HU-121). Al establecerla se aplica a toda la app sobre `<html>`: las
 * variables `--color-brand-*` (y las del botón si lleva texto oscuro). Sin sesión de empresa, null: tema de Norvia.
 */
let actual: MarcaEmpresa | null = null
const oyentes = new Set<() => void>()
let recargando: Promise<void> | null = null
let ultimaRecarga = 0

function establecer(marca: MarcaEmpresa | null) {
  actual = marca
  aplicarMarca(document.documentElement, marca?.colorMarca ?? null)
  oyentes.forEach((o) => o())
}

export const estadoMarca = {
  obtener: () => actual,
  suscribir(oyente: () => void) {
    oyentes.add(oyente)
    return () => oyentes.delete(oyente)
  },
  /** Tras guardar en la pantalla Color y logo: la app de quien configura cambia en el acto. */
  establecer,
  /** Al terminar la sesión: vuelve el tema de Norvia. */
  limpiar: () => establecer(null),
  /**
   * Lee la marca de la empresa de la sesión. Si falla, la app sigue con el tema de Norvia: la marca no es
   * imprescindible para trabajar. Si se llama de nuevo en menos de un minuto (p. ej. porque la URL del logo venció),
   * no repite la petición.
   */
  cargar(): Promise<void> {
    if (recargando) return recargando
    if (Date.now() - ultimaRecarga < 60_000 && actual) return Promise.resolve()
    ultimaRecarga = Date.now()
    recargando = obtenerMarca()
      .then(establecer)
      .catch(() => undefined)
      .finally(() => (recargando = null))
    return recargando
  },
}

export const useMarca = () => useSyncExternalStore(estadoMarca.suscribir, estadoMarca.obtener)

/** Logo para el modo actual: la versión oscura en modo oscuro, si existe; si no, la clara. */
export function logoSegunModo(marca: MarcaEmpresa | null) {
  if (!marca) return null
  const oscuro = typeof document !== 'undefined' && document.documentElement.dataset.theme === 'dark'
  return (oscuro ? (marca.logoOscuro ?? marca.logoClaro) : marca.logoClaro) ?? null
}
