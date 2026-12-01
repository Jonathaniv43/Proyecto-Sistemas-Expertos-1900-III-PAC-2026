import { describe, expect, it } from 'vitest'
import { sesion } from '@/shared/api'
import { jwtPrueba } from '@/test/jwt'

const empresa = { razonSocial: 'Acme S. de R.L.', rtn: '08011999012345' }

const tokenEmpresa = (vinculoId: string, rol = 'admin_empresa') =>
  jwtPrueba({
    tipo_sesion: 'empresa',
    role: rol,
    vinculo_id: vinculoId,
    email: 'admin@acme.hn',
    tiene_password: 'true',
  })

describe('sesion (F2)', () => {
  it('iniciar: JWT empresa → rol, vínculo y razón social en memoria', () => {
    const access = tokenEmpresa('vinculo-1')
    sesion.iniciar(
      { accessToken: access, refreshToken: 'refresh-a', expiresIn: 900 },
      empresa,
    )

    expect(sesion.obtenerAccessToken()).toBe(access)
    expect(sesion.obtenerRefreshToken()).toBe('refresh-a')
    expect(sesion.obtenerUsuario()).toEqual({
      tipo: 'empresa',
      rol: 'admin_empresa',
      vinculoId: 'vinculo-1',
      email: 'admin@acme.hn',
      tienePassword: true,
      empresa,
    })
  })

  it('renovar: refresh de otro vínculo → false y motivo reemplazada', () => {
    sesion.iniciar(
      { accessToken: tokenEmpresa('vinculo-1'), refreshToken: 'refresh-a', expiresIn: 900 },
      empresa,
    )

    let motivoFin: string | undefined
    const off = sesion.alTerminar((m) => {
      motivoFin = m
    })

    const ok = sesion.renovar({
      accessToken: tokenEmpresa('vinculo-otro'),
      refreshToken: 'refresh-b',
      expiresIn: 900,
    })

    expect(ok).toBe(false)
    expect(motivoFin).toBe('reemplazada')
    expect(sesion.obtenerAccessToken()).toBeNull()
    expect(sesion.obtenerUsuario()).toBeNull()
    // El refresh nuevo se conserva para la otra pestaña.
    expect(sesion.obtenerRefreshToken()).toBe('refresh-b')
    off()
  })

  it('terminar: limpia access y refresh en localStorage', () => {
    sesion.iniciar(
      { accessToken: tokenEmpresa('vinculo-1'), refreshToken: 'refresh-a', expiresIn: 900 },
      empresa,
    )
    sesion.terminar('cerrada')

    expect(sesion.obtenerAccessToken()).toBeNull()
    expect(sesion.obtenerRefreshToken()).toBeNull()
    expect(sesion.hayRefresh()).toBe(false)
    expect(localStorage.getItem('norvia.refreshToken')).toBeNull()
    expect(localStorage.getItem('norvia.empresa')).toBeNull()
  })
})
