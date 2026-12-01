import { describe, expect, it } from 'vitest'
import { destinoSeguro, RUTA_INICIO, rutaLogin } from '@/shared/sesion/navegacion'

describe('rutaLogin', () => {
  it('sin idEmpresa va a buscar por RTN', () => {
    expect(rutaLogin()).toBe('/login')
    expect(rutaLogin(null)).toBe('/login')
  })

  it('con idEmpresa cifrado arma query empresa', () => {
    expect(rutaLogin('abc-cifrado')).toBe('/login?empresa=abc-cifrado')
  })
})

describe('destinoSeguro (HU-019)', () => {
  it('vuelve a desde si es ruta interna y misma empresa', () => {
    expect(destinoSeguro({ desde: '/riesgos', rtn: '08011999012345' }, '08011999012345')).toBe('/riesgos')
  })

  it('rechaza URLs externas o protocol-relative', () => {
    expect(destinoSeguro({ desde: 'https://evil.com' })).toBe(RUTA_INICIO)
    expect(destinoSeguro({ desde: '//evil.com' })).toBe(RUTA_INICIO)
  })

  it('si la sesión anterior era de otra empresa, manda al inicio', () => {
    expect(destinoSeguro({ desde: '/encuestas', rtn: '08011999011111' }, '08011999022222')).toBe(RUTA_INICIO)
  })
})
