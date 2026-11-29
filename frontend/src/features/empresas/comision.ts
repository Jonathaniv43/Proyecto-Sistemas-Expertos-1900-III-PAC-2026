import type { Comision } from './types/perfil'

/**
 * HU-028 (RN-32): espejo de `Empresa.RepresentantesComision` del backend (tabla del art. 14). Solo sirve para
 * actualizar el bloque mientras se escribe; al guardar se muestra lo que devuelve el servidor.
 * Si cambia la tabla, se cambian los dos lados en el mismo PR (16-arquitectura §9, punto 7).
 */
const TRAMOS = [
  { desde: 1000, hasta: null, representantes: 5 },
  { desde: 500, hasta: 999, representantes: 4 },
  { desde: 100, hasta: 499, representantes: 3 },
  { desde: 50, hasta: 99, representantes: 2 },
  { desde: 10, hasta: 49, representantes: 1 },
] as const

export function calcularComision(trabajadores: number | null): Comision {
  if (trabajadores === null) return { obligatoria: null, representantesPorParte: null, suplentesPorParte: null }
  const tramo = TRAMOS.find((t) => trabajadores >= t.desde)
  const n = tramo?.representantes ?? 0
  return { obligatoria: n > 0, representantesPorParte: n, suplentesPorParte: n }
}

/** "10 a 49" o "1000 o más": el tramo del art. 14 en el que cae el número (solo si está obligada). */
export function textoTramo(trabajadores: number): string {
  const tramo = TRAMOS.find((t) => trabajadores >= t.desde)
  if (!tramo) return 'menos de 10'
  return tramo.hasta === null ? `${tramo.desde} o más` : `${tramo.desde} a ${tramo.hasta}`
}

export const textoRepresentantes = (n: number) => `${n} ${n === 1 ? 'representante' : 'representantes'}`
export const textoSuplentes = (n: number) => `${n} ${n === 1 ? 'suplente' : 'suplentes'}`

/**
 * Frase que se suma al recordatorio del art. 17 cuando el número guardado cambia de tramo;
 * `null` si sigue en el mismo. Recibe lo que devolvió el servidor antes y después de guardar.
 */
export function textoCambioTramo(antes: Comision, ahora: Comision): string | null {
  const a = antes.representantesPorParte ?? 0
  const b = ahora.representantesPorParte ?? 0
  if (a === b) return null
  if (a === 0) return `Ahora la empresa debe tener comisión, con ${textoRepresentantes(b)} por parte.`
  if (b === 0) return 'La empresa ya no está obligada a tener comisión.'
  return `La comisión pasa de ${a} a ${textoRepresentantes(b)} por parte.`
}
