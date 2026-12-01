import { describe, expect, it } from 'vitest'
import { nuevoRiesgoEsquema } from '@/features/riesgos/schemas/nuevoRiesgo'

const actividad = 'Inspección de bodega'

describe('nuevoRiesgoEsquema', () => {
  it('catálogo: exige peligroId', () => {
    const r = nuevoRiesgoEsquema.safeParse({
      origen: 'catalogo',
      peligroId: '',
      descripcionPeligro: '',
      actividad,
    })
    expect(r.success).toBe(false)
  })

  it('catálogo: acepta peligro y actividad', () => {
    const r = nuevoRiesgoEsquema.safeParse({
      origen: 'catalogo',
      peligroId: '11111111-1111-1111-1111-111111111111',
      descripcionPeligro: '',
      actividad,
    })
    expect(r.success).toBe(true)
  })

  it('descrito: exige descripción del peligro', () => {
    const r = nuevoRiesgoEsquema.safeParse({
      origen: 'descrito',
      peligroId: '',
      descripcionPeligro: '   ',
      actividad,
    })
    expect(r.success).toBe(false)
  })
})
