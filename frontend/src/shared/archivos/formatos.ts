import type { TipoPermitido } from './types'

const ETIQUETA: Record<string, string> = {
  'application/pdf': 'PDF',
  'image/jpeg': 'JPG',
  'image/png': 'PNG',
  'image/webp': 'WEBP',
  'application/vnd.openxmlformats-officedocument.wordprocessingml.document': 'DOCX',
  'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': 'XLSX',
}

const IMAGEN = new Set(['image/jpeg', 'image/png', 'image/webp'])

export const esImagen = (mime: string) => IMAGEN.has(mime) || mime.startsWith('image/')

export const esDocumentoOficina = (mime: string) =>
  mime === 'application/pdf' || mime.includes('wordprocessingml') || mime.includes('spreadsheetml')

export function etiquetaMime(mime: string) {
  return ETIQUETA[mime] ?? mime.split('/').pop()?.toUpperCase() ?? mime
}

export function textoTipos(tipos: TipoPermitido[]) {
  const mimes = [...new Set(tipos.flatMap((t) => t.formatos))]
  const max = Math.max(...tipos.map((t) => t.tamanoMaximoMb))
  return `${mimes.map(etiquetaMime).join(', ')} · hasta ${max} MB`
}

export function acceptDe(tipos: TipoPermitido[]) {
  return [...new Set(tipos.flatMap((t) => t.formatos))].join(',')
}

export function admiteFoto(tipos: TipoPermitido[]) {
  return tipos.some((t) => t.formatos.some(esImagen))
}

export function tipoParaArchivo(archivo: File, tipos: TipoPermitido[]) {
  return tipos.find((t) => t.formatos.includes(archivo.type))
}

export function formatearTamano(bytes: number) {
  if (bytes < 1024) return `${bytes} B`
  if (bytes < 1024 * 1024) return `${Math.round(bytes / 1024)} KB`
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`
}
