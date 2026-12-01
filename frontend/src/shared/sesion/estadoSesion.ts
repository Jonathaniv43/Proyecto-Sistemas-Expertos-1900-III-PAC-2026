import { api, renovarSesion, sesion, type MotivoFinSesion, type UsuarioSesion } from '@/shared/api'

/**
 * Estado de la sesión para la interfaz.
 * - `verificando`: al abrir la app con sesionId, mientras se renueva el access con la cookie.
 * - `sin_conexion`: hay sesionId pero no se pudo hablar con el backend; se puede reintentar.
 * - `activa` / `sin_sesion`.
 */
export type EstadoSesion =
  | { estado: 'verificando' }
  | { estado: 'sin_conexion' }
  /**
   * `rtn`: empresa de la sesión que terminó, si había una (para no volver a una página de otra empresa).
   * `plataforma`: la sesión que terminó era del staff de Norvia; el próximo ingreso es por /plataforma.
   */
  | { estado: 'sin_sesion'; motivo?: MotivoFinSesion; rtn?: string; plataforma?: boolean }
  | { estado: 'activa'; usuario: UsuarioSesion }

let actual: EstadoSesion = sesion.haySesionPersistida() ? { estado: 'verificando' } : { estado: 'sin_sesion' }
let ultimoMotivo: MotivoFinSesion | undefined
const oyentes = new Set<() => void>()

function fijar(nuevo: EstadoSesion) {
  actual = nuevo
  oyentes.forEach((oyente) => oyente())
}

sesion.alTerminar((motivo) => {
  ultimoMotivo = motivo
})

sesion.alCambiar(() => {
  const usuario = sesion.obtenerUsuario()
  if (usuario) fijar({ estado: 'activa', usuario })
  else {
    // Si la sesión que termina era del staff, se recuerda para llevarlo a su propio login (/plataforma).
    const eraPlataforma = actual.estado === 'activa' ? actual.usuario.tipo === 'plataforma' : actual.estado === 'sin_sesion' && actual.plataforma
    fijar({ estado: 'sin_sesion', motivo: ultimoMotivo, rtn: sesion.empresaTerminada()?.rtn, plataforma: eraPlataforma || undefined })
  }
})

export const estadoSesion = {
  obtener: () => actual,
  suscribir(oyente: () => void) {
    oyentes.add(oyente)
    return () => {
      oyentes.delete(oyente)
    }
  },
}

/**
 * Al abrir o recargar la app: si hay sesionId, pide un access token nuevo (la cookie HttpOnly viaja sola).
 * Se llama una vez desde app/ (y de nuevo con "Reintentar" si no hubo conexión).
 */
export async function restaurarSesion() {
  if (sesion.obtenerAccessToken() || !sesion.haySesionPersistida()) return
  fijar({ estado: 'verificando' })
  const resultado = await renovarSesion()
  if (resultado === 'rechazada') sesion.terminar('expirada')
  else if (resultado === 'sin_conexion') fijar({ estado: 'sin_conexion' })
}

/** Cierra la sesión en el backend (borra el refresh, RN-66) y en el navegador. */
export async function cerrarSesion() {
  try {
    await api.post('/auth/logout')
  } catch {
    // Aunque el backend no responda, la sesión local se cierra igual.
  } finally {
    sesion.terminar('cerrada')
  }
}
