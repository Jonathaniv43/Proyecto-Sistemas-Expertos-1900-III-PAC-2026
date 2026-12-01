import { hexAOklch, rgbAHex } from './escala'

const ANCHO_MUESTRA = 64
const MAXIMO = 4

/**
 * Colores principales de un logo (design-system.md § Pantalla de configuración → Colores de tu logo). Dibuja la imagen
 * en pequeño, cuenta los píxeles opacos por grupos de color, descarta el blanco del fondo y los tonos casi iguales, y
 * pone primero los que tienen color. Solo sugiere: no se guarda nada más que el color elegido (D31).
 * Devuelve [] si no encuentra colores (logo blanco, negro o transparente) y null si la imagen no se puede leer.
 * Solo lee imágenes locales (`blob:` o `data:`): el almacenamiento no permite leer los píxeles de un logo ya guardado
 * desde otro origen, y pedirlo solo deja un error de CORS en la consola.
 */
export function coloresDeLogo(url: string): Promise<string[] | null> {
  return new Promise((resolver) => {
    const imagen = new Image()
    if (!url.startsWith('blob:') && !url.startsWith('data:')) return resolver(null)
    imagen.onerror = () => resolver(null)
    imagen.onload = () => {
      try {
        const lienzo = document.createElement('canvas')
        lienzo.width = ANCHO_MUESTRA
        lienzo.height = Math.max(1, Math.round((ANCHO_MUESTRA * imagen.naturalHeight) / (imagen.naturalWidth || ANCHO_MUESTRA)))
        const ctx = lienzo.getContext('2d', { willReadFrequently: true })
        if (!ctx) return resolver(null)
        ctx.drawImage(imagen, 0, 0, lienzo.width, lienzo.height)
        const datos = ctx.getImageData(0, 0, lienzo.width, lienzo.height).data

        const grupos = new Map<number, { n: number; r: number; g: number; b: number }>()
        for (let i = 0; i < datos.length; i += 4) {
          if (datos[i + 3] < 160) continue // transparente
          const clave = ((datos[i] >> 4) << 8) | ((datos[i + 1] >> 4) << 4) | (datos[i + 2] >> 4)
          const g = grupos.get(clave) ?? { n: 0, r: 0, g: 0, b: 0 }
          g.n++
          g.r += datos[i]
          g.g += datos[i + 1]
          g.b += datos[i + 2]
          grupos.set(clave, g)
        }

        const lab = (hex: string) => {
          const o = hexAOklch(hex)
          return { l: o.l, a: o.c * Math.cos((o.h * Math.PI) / 180), b: o.c * Math.sin((o.h * Math.PI) / 180), c: o.c }
        }
        const elegidos: { hex: string; x: ReturnType<typeof lab> }[] = []
        for (const g of [...grupos.values()].sort((a, b) => b.n - a.n)) {
          const hex = rgbAHex([g.r / g.n / 255, g.g / g.n / 255, g.b / g.n / 255])
          const x = lab(hex)
          if (x.l > 0.95) continue // casi blanco: es el fondo
          if (elegidos.some((e) => Math.hypot(e.x.l - x.l, e.x.a - x.a, e.x.b - x.b) < 0.1)) continue
          elegidos.push({ hex, x })
        }
        elegidos.sort((a, b) => Number(b.x.c >= 0.04) - Number(a.x.c >= 0.04))
        resolver(elegidos.slice(0, MAXIMO).map((e) => e.hex))
      } catch {
        resolver(null)
      }
    }
    imagen.src = url
  })
}
