import { describe, expect, it } from 'vitest'
import { buscarEmpresaEsquema, loginEmpresaEsquema } from '@/features/auth/schemas/login'

describe('buscarEmpresaEsquema', () => {
  it('normaliza guiones en el RTN', () => {
    const r = buscarEmpresaEsquema.safeParse({ rtn: '0801-1999-012345' })
    expect(r.success).toBe(true)
    if (r.success) expect(r.data.rtn).toBe('08011999012345')
  })

  it('rechaza RTN con letras', () => {
    expect(buscarEmpresaEsquema.safeParse({ rtn: '0801199901234A' }).success).toBe(false)
  })
})

describe('loginEmpresaEsquema', () => {
  it('acepta credenciales válidas', () => {
    const r = loginEmpresaEsquema.safeParse({
      email: 'admin@empresa.hn',
      password: 'Admin#2026',
    })
    expect(r.success).toBe(true)
  })

  it('exige contraseña de al menos 8 caracteres', () => {
    expect(loginEmpresaEsquema.safeParse({ email: 'a@b.hn', password: 'corta' }).success).toBe(false)
  })
})
