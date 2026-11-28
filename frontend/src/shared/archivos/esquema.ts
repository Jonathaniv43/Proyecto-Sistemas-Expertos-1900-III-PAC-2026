import { z } from '@/shared/validacion'
import { etiquetaMime, tipoParaArchivo } from './formatos'
import type { TipoPermitido } from './types'

/** Esquema Zod armado con los tipos que manda el backend: sin MIME ni tamaños fijos en código. */
export function esquemaArchivo(tipos: TipoPermitido[]) {
  return z.custom<File>((valor) => valor instanceof File, 'Elige un archivo.').superRefine((archivo, ctx) => {
    const tipo = tipoParaArchivo(archivo, tipos)
    if (!tipo) {
      const formatos = [...new Set(tipos.flatMap((t) => t.formatos.map(etiquetaMime)))]
      ctx.addIssue({
        code: 'custom',
        message: `El archivo debe ser ${formatos.join(', ')}.`,
      })
      return
    }
    const max = tipo.tamanoMaximoMb * 1024 * 1024
    if (archivo.size > max) {
      ctx.addIssue({
        code: 'custom',
        message: `«${archivo.name}» supera ${tipo.tamanoMaximoMb} MB.`,
      })
    }
  })
}

export function esquemaEvidenciasObligatorias(tipos: TipoPermitido[]) {
  const uno = esquemaArchivo(tipos)
  return z.array(z.instanceof(File)).min(1, 'Adjunta al menos una foto o un PDF.').superRefine((archivos, ctx) => {
    archivos.forEach((archivo, i) => {
      const r = uno.safeParse(archivo)
      if (!r.success) {
        ctx.addIssue({ code: 'custom', message: r.error.issues[0]?.message ?? 'Archivo no válido.', path: [i] })
      }
    })
  })
}
