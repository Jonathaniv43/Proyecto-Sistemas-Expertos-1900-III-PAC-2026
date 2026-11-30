import { z } from 'zod'

/** Espejo de ActualizarColorMarcaValidator (RN-98): solo el formato; el "#" es opcional al escribir. */
export const COLOR_SEIS = /^#?[0-9a-f]{6}$/i

export const colorMarcaEsquema = z.object({
  colorMarca: z
    .string()
    .trim()
    .refine((v) => v === '' || COLOR_SEIS.test(v), 'Escribe un código de 6 caracteres, como #0F766E.'),
})
