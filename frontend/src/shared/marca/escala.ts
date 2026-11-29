/**
 * Escala de marca de una empresa (design-system.md § Personalización por empresa, D31).
 * Solo se guarda el color que elige la empresa: los 11 tonos y los colores del botón se calculan aquí, al cargar la
 * app y en la vista previa, con el mismo cálculo de la guía visual (design-system/design-system.js).
 * - OKLCH: el tono (H) es el de la empresa; la luminosidad (L) de cada paso es fija; la intensidad (C) sigue una curva.
 * - "Color exacto": con texto blanco ≥ 4.5:1 va tal cual en el 600; si no, con texto oscuro ≥ 4.5:1 el botón usa el
 *   color exacto con texto oscuro; si no, se usa el 600 generado y se avisa que se ajustó.
 */

export const PASOS = [50, 100, 200, 300, 400, 500, 600, 700, 800, 900, 950] as const

/** La escala violeta de Norvia (theme.css): de ella salen la tabla de L y la curva de C. */
export const MARCA_NORVIA = [
  '#F5F3FB', '#ECE8F7', '#D9D1F0', '#BDB0E4', '#9C88D4', '#7A60C2', '#5B3FA8',
  '#4A3389', '#3B296C', '#2D2052', '#1C1435',
] as const
export const COLOR_NORVIA = '#5B3FA8'

const BLANCO = '#FFFFFF'
const TINTA = '#1D1D27' // neutral-900: texto oscuro y superficie en modo oscuro
const FONDO_OSCURO = '#121218' // neutral-950

type Oklch = { l: number; c: number; h: number }
export type ModoBoton = 'blanco' | 'texto_oscuro' | 'ajustado'

export interface EscalaMarca {
  /** Los 11 tonos, en el orden de PASOS. */
  tonos: string[]
  modo: ModoBoton
  boton: { fondo: string; hover: string; presionado: string; texto: string }
  oklch: Oklch
}

const aLineal = (v: number) => (v <= 0.04045 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4)
const aGamma = (v: number) => (v <= 0.0031308 ? 12.92 * v : 1.055 * v ** (1 / 2.4) - 0.055)

function hexARgb(hex: string): [number, number, number] {
  const n = hex.replace('#', '')
  const completo = n.length === 3 ? [...n].map((x) => x + x).join('') : n
  return [0, 2, 4].map((i) => parseInt(completo.slice(i, i + 2), 16) / 255) as [number, number, number]
}

export const rgbAHex = (rgb: readonly number[]) =>
  '#' + rgb.map((v) => Math.round(Math.min(1, Math.max(0, v)) * 255).toString(16).padStart(2, '0')).join('').toUpperCase()

/** "#0f766e", "0F766E" o "#abc" → "#0F766E"; null si no es un color. */
export function normalizarHex(valor: string): string | null {
  const v = valor.trim().startsWith('#') ? valor.trim() : `#${valor.trim()}`
  return /^#([\da-f]{3}|[\da-f]{6})$/i.test(v) ? rgbAHex(hexARgb(v)) : null
}

export function hexAOklch(hex: string): Oklch {
  const [r, g, b] = hexARgb(hex).map(aLineal)
  const l = Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b)
  const m = Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b)
  const s = Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b)
  const L = 0.2104542553 * l + 0.793617785 * m - 0.0040720468 * s
  const A = 1.9779984951 * l - 2.428592205 * m + 0.4505937099 * s
  const B = 0.0259040371 * l + 0.7827717662 * m - 0.808675766 * s
  return { l: L, c: Math.hypot(A, B), h: ((Math.atan2(B, A) * 180) / Math.PI + 360) % 360 }
}

function oklchALineal({ l, c, h }: Oklch) {
  const a = c * Math.cos((h * Math.PI) / 180)
  const b = c * Math.sin((h * Math.PI) / 180)
  const l_ = (l + 0.3963377774 * a + 0.2158037573 * b) ** 3
  const m_ = (l - 0.1055613458 * a - 0.0638541728 * b) ** 3
  const s_ = (l - 0.0894841775 * a - 1.291485548 * b) ** 3
  return [
    4.0767416621 * l_ - 3.3077115913 * m_ + 0.2309699292 * s_,
    -1.2684380046 * l_ + 2.6097574011 * m_ - 0.3413193965 * s_,
    -0.0041960863 * l_ - 0.7034186147 * m_ + 1.707614701 * s_,
  ]
}

/** Si el color no se puede mostrar en pantalla, baja la intensidad (C) hasta que se pueda (L y H no cambian). */
function oklchAHex({ l, c, h }: Oklch) {
  let lineal = oklchALineal({ l, c, h })
  while (lineal.some((v) => v < -0.0001 || v > 1.0001) && c > 0) {
    c = Math.max(0, c - 0.002)
    lineal = oklchALineal({ l, c, h })
  }
  return rgbAHex(lineal.map((v) => aGamma(Math.min(1, Math.max(0, v)))))
}

const luminancia = (hex: string) => {
  const [r, g, b] = hexARgb(hex).map(aLineal)
  return 0.2126 * r + 0.7152 * g + 0.0722 * b
}

/** Contraste WCAG entre dos colores. */
export function contraste(a: string, b: string) {
  const [alto, bajo] = [luminancia(a), luminancia(b)].sort((x, y) => y - x)
  return (alto + 0.05) / (bajo + 0.05)
}

const BASE = MARCA_NORVIA.map(hexAOklch)
const TABLA_L = BASE.map((t) => t.l)
const CURVA_C = BASE.map((t) => t.c / BASE[6].c)
const SALTO = 0.05

export function generarEscala(hex: string): EscalaMarca {
  const oklch = hexAOklch(hex)
  const modo: ModoBoton =
    contraste(hex, BLANCO) >= 4.5 ? 'blanco' : contraste(hex, TINTA) >= 4.5 ? 'texto_oscuro' : 'ajustado'
  const L = [...TABLA_L]
  if (modo === 'blanco') {
    // El 600 es el color exacto; los vecinos se corren para que la escala siga ordenada.
    L[6] = oklch.l
    for (let i = 7; i < L.length; i++) L[i] = Math.max(0.12, Math.min(TABLA_L[i], L[i - 1] - SALTO))
    for (let i = 5; i >= 0; i--) L[i] = Math.min(0.985, Math.max(TABLA_L[i], L[i + 1] + SALTO))
  }
  const tonos = L.map((l, i) => (modo === 'blanco' && i === 6 ? hex : oklchAHex({ l, c: oklch.c * CURVA_C[i], h: oklch.h })))
  const boton =
    modo === 'texto_oscuro'
      ? { fondo: hex, hover: oklchAHex({ ...oklch, l: oklch.l - 0.05 }), presionado: oklchAHex({ ...oklch, l: oklch.l - 0.1 }), texto: TINTA }
      : { fondo: tonos[6], hover: tonos[7], presionado: tonos[8], texto: BLANCO }
  return { tonos, modo, boton, oklch }
}

export type AvisoColor = 'claro' | 'ajustado' | 'parecido_avisos' | 'oscuro_en_oscuro' | 'gris'

/** Avisos del color (design-system.md § Pantalla de configuración). Ninguno impide guardar (RN-98). */
export function avisosDeColor(hex: string): AvisoColor[] {
  const { oklch, modo, boton } = generarEscala(hex)
  const avisos: AvisoColor[] = []
  if (modo === 'texto_oscuro') avisos.push('claro')
  if (modo === 'ajustado') avisos.push('ajustado')
  if (oklch.c < 0.03) avisos.push('gris')
  else if (oklch.c > 0.06 && (oklch.h < 165 || oklch.h > 345)) avisos.push('parecido_avisos')
  if (contraste(boton.fondo, FONDO_OSCURO) < 1.7) avisos.push('oscuro_en_oscuro')
  return avisos
}

const PROPIEDADES_BOTON = [
  '--color-action-primary',
  '--color-action-primary-hover',
  '--color-action-primary-pressed',
  '--color-text-on-brand',
] as const

/** Variables CSS que cambia la marca: la escala `--color-brand-*` y, con texto oscuro, las del botón. */
export function variablesDeMarca(hex: string | null): Record<string, string> {
  if (!hex) return {}
  const { tonos, modo, boton } = generarEscala(hex)
  const variables: Record<string, string> = {}
  PASOS.forEach((paso, i) => (variables[`--color-brand-${paso}`] = tonos[i]))
  if (modo === 'texto_oscuro') {
    ;[boton.fondo, boton.hover, boton.presionado, boton.texto].forEach((v, i) => (variables[PROPIEDADES_BOTON[i]] = v))
  }
  return variables
}

/** Pone (o quita, con null) la marca en un elemento. Las clases de Tailwind la toman solas. */
export function aplicarMarca(elemento: HTMLElement, hex: string | null) {
  PASOS.forEach((paso) => elemento.style.removeProperty(`--color-brand-${paso}`))
  PROPIEDADES_BOTON.forEach((p) => elemento.style.removeProperty(p))
  Object.entries(variablesDeMarca(hex)).forEach(([p, v]) => elemento.style.setProperty(p, v))
}
