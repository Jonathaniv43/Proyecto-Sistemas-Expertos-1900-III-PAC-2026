const LADO_MAX = 1600
const CALIDAD = 0.8
const MIME_SALIDA = 'image/jpeg'

const IMAGENES = new Set(['image/jpeg', 'image/png', 'image/webp'])

/**
 * Redimensiona y recodifica jpg/png/webp. Si el resultado no es más pequeño, se queda el original.
 * PDF, docx y xlsx no se tocan.
 */
export async function comprimirImagen(archivo: File): Promise<File> {
  if (!IMAGENES.has(archivo.type)) return archivo

  try {
    const bitmap = await createImageBitmap(archivo, { imageOrientation: 'from-image' })
    const escala = Math.min(1, LADO_MAX / Math.max(bitmap.width, bitmap.height))
    const ancho = Math.round(bitmap.width * escala)
    const alto = Math.round(bitmap.height * escala)
    const canvas = document.createElement('canvas')
    canvas.width = ancho
    canvas.height = alto
    const ctx = canvas.getContext('2d')
    if (!ctx) {
      bitmap.close()
      return archivo
    }
    ctx.drawImage(bitmap, 0, 0, ancho, alto)
    bitmap.close()

    const blob = await new Promise<Blob | null>((resolver) => canvas.toBlob(resolver, MIME_SALIDA, CALIDAD))
    if (!blob || blob.size >= archivo.size) return archivo

    const nombre = archivo.name.replace(/\.[^.]+$/, '.jpg')
    return new File([blob], nombre, { type: MIME_SALIDA, lastModified: archivo.lastModified })
  } catch {
    return archivo
  }
}
