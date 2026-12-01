import { describe, expect, it } from 'vitest'
import { nuevaEncuestaEsquema } from '@/features/encuestas/schemas/nuevaEncuesta'

describe('nuevaEncuestaEsquema (F4)', () => {
  it('exige al menos una categoría', () => {
    const r = nuevaEncuestaEsquema.safeParse({
      titulo: 'Diagnóstico SST',
      categoriaRiesgoIds: [],
    })
    expect(r.success).toBe(false)
  })

  it('rechaza categorías duplicadas', () => {
    const id = '11111111-1111-1111-1111-111111111111'
    const r = nuevaEncuestaEsquema.safeParse({
      titulo: 'Diagnóstico SST',
      categoriaRiesgoIds: [id, id],
    })
    expect(r.success).toBe(false)
  })

  it('acepta título y una categoría', () => {
    const r = nuevaEncuestaEsquema.safeParse({
      titulo: 'Diagnóstico SST',
      categoriaRiesgoIds: ['11111111-1111-1111-1111-111111111111'],
    })
    expect(r.success).toBe(true)
  })
})
