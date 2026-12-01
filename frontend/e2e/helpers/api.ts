import fs from 'node:fs'
import path from 'node:path'
import { e2eRoot } from './paths'

/** Misma URL y JSONL que `Norvia.E2E` (`frontend/e2e/correos.jsonl`, gitignored). */
export const apiUrl = () => 'http://127.0.0.1:5167/api'
export const capturaPath = () => path.join(e2eRoot, 'correos.jsonl')

export const PASSWORD_E2E = 'Admin#Pruebas2026'
export const PASSWORD_ROL = 'Temporal#2026'

/** Igual que `Cookies__RefreshName` en Norvia.E2E / la API. */
export const NOMBRE_COOKIE_REFRESH = 'norvia_refresh'

export type SesionLoginE2E = {
  accessToken: string
  expiresIn: number
  refresh: { name: string; value: string }
}

export type EscenarioE2E = {
  idEmpresa: string
  razonSocial: string
  rtn: string
  adminEmail: string
  adminPassword: string
  sstEmail: string
  sstPassword: string
  encuestadoEmail: string
  encuestadoPassword: string
  encuestaId?: string
}

export async function apiJson<T>(
  method: string,
  ruta: string,
  body?: unknown,
  token?: string,
): Promise<T> {
  const headers: Record<string, string> = { Accept: 'application/json' }
  if (body !== undefined) headers['Content-Type'] = 'application/json'
  if (token) headers.Authorization = `Bearer ${token}`
  const res = await fetch(`${apiUrl()}${ruta}`, {
    method,
    headers,
    body: body === undefined ? undefined : JSON.stringify(body),
  })
  const texto = await res.text()
  if (!res.ok) throw new Error(`${method} ${ruta} → ${res.status}: ${texto}`)
  return texto ? (JSON.parse(texto) as T) : (undefined as T)
}

/** Lee el último código de 6 dígitos del HTML capturado para ese correo. */
export function codigoActivacion(email: string): string {
  const ruta = capturaPath()
  if (!fs.existsSync(ruta)) throw new Error(`No hay captura de correo en ${ruta}`)
  const lineas = fs.readFileSync(ruta, 'utf8').trim().split(/\r?\n/).filter(Boolean)
  for (let i = lineas.length - 1; i >= 0; i--) {
    const fila = JSON.parse(lineas[i]) as { destino: string; cuerpoHtml: string }
    if (fila.destino.toLowerCase() !== email.toLowerCase()) continue
    const m = fila.cuerpoHtml.match(/>(\d{6})</)
    if (m) return m[1]
  }
  throw new Error(`No se encontró código de activación para ${email}`)
}

export async function verificarCuenta(email: string, password: string) {
  const codigo = codigoActivacion(email)
  await apiJson('POST', '/auth/cuenta/verificar', {
    email,
    codigo,
    contrasenaNueva: password,
    contrasenaNuevaRepetida: password,
  })
}

function extraerCookieRefresh(headers: Headers): { name: string; value: string } {
  const lineas =
    typeof headers.getSetCookie === 'function'
      ? headers.getSetCookie()
      : (headers.get('set-cookie') ? [headers.get('set-cookie')!] : [])
  for (const raw of lineas) {
    const par = raw.split(';')[0]
    const eq = par.indexOf('=')
    if (eq < 0) continue
    const name = par.slice(0, eq).trim()
    const value = par.slice(eq + 1).trim()
    if (name === NOMBRE_COOKIE_REFRESH) return { name, value }
  }
  throw new Error('Login sin Set-Cookie de refresh (revisá Cookies en Norvia.E2E).')
}

/** Login empresa: JSON como `SesionResponseDto` + refresh en `Set-Cookie` (no va en el cuerpo). */
export async function loginEmpresa(
  email: string,
  password: string,
  idEmpresa: string,
): Promise<SesionLoginE2E> {
  const res = await fetch(`${apiUrl()}/auth/login/empresa`, {
    method: 'POST',
    headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password, idEmpresa }),
  })
  const texto = await res.text()
  if (!res.ok) throw new Error(`POST /auth/login/empresa → ${res.status}: ${texto}`)
  const cuerpo = (texto ? JSON.parse(texto) : {}) as { accessToken: string; expiresIn: number }
  return { ...cuerpo, refresh: extraerCookieRefresh(res.headers) }
}
