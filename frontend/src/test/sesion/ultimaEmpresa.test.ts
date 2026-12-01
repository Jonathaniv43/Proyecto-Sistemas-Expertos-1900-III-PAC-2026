import { describe, expect, it } from 'vitest'
import { leerUltimaEmpresa, recordarEmpresa } from '@/shared/sesion/ultimaEmpresa'

describe('ultimaEmpresa (login con ?empresa=)', () => {
  it('guarda y lee los tres campos', () => {
    const empresa = { idEmpresa: 'id-cifrado', razonSocial: 'Acme S. de R.L.', rtn: '08011999012345' }
    recordarEmpresa(empresa)
    expect(leerUltimaEmpresa()).toEqual(empresa)
  })

  it('devuelve null si el JSON está incompleto', () => {
    localStorage.setItem('norvia.ultimaEmpresa', JSON.stringify({ idEmpresa: 'x' }))
    expect(leerUltimaEmpresa()).toBeNull()
  })
})
