export type RecursoArchivo = 'tarea' | 'accidente' | 'documento' | 'vinculo' | 'empresa'

export interface TipoPermitido {
  codigo: string
  nombre: string
  /** MIME de la lista blanca del catálogo. */
  formatos: string[]
  tamanoMaximoMb: number
  maximoPorRecurso: number | null
}

export interface Archivo {
  id: string
  nombreOriginal: string
  tipoContenido: string
  tamanoBytes: number
  fechaSubida: string
  codigoTipoArchivo: string
  activo: boolean
  puedeDesactivar: boolean
}

export interface ListaArchivos {
  puedeSubir: boolean
  tiposPermitidos: TipoPermitido[]
  archivos: Archivo[]
}

export interface UrlDescarga {
  url: string
  nombreOriginal: string
  tipoContenido: string
}

/** Archivo elegido en el navegador (reporte) todavía no enviado. */
export interface ArchivoPendiente {
  clave: string
  archivo: File
  codigoTipo: string
  vistaPrevia?: string
}
