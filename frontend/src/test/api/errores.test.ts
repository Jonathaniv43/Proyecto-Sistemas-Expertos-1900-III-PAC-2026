import axios, { AxiosError, AxiosHeaders } from 'axios'
import { describe, expect, it } from 'vitest'
import { extraerError, rutaDeCampo } from '@/shared/api/errores'

function axiosError(status: number, data: unknown): AxiosError {
  return new AxiosError(
    'error',
    undefined,
    { headers: new AxiosHeaders() },
    {},
    {
      status,
      data,
      statusText: '',
      headers: new AxiosHeaders(),
      config: { headers: new AxiosHeaders() },
    },
  )
}

describe('rutaDeCampo', () => {
  it('PascalCase + índices → camelCase RHF', () => {
    expect(rutaDeCampo('Personas[0].Correo')).toBe('personas.0.correo')
    expect(rutaDeCampo('Email')).toBe('email')
  })
})

describe('extraerError', () => {
  it('400 con errors reparte mensajes por campo', () => {
    const err = axiosError(400, {
      title: 'Uno o más campos no son válidos.',
      status: 400,
      errors: { Email: ['Ingresa un correo válido.'], 'Personas[0].Correo': ['Obligatorio.'] },
    })
    const api = extraerError(err)
    expect(api.status).toBe(400)
    expect(api.mensaje).toBe('Uno o más campos no son válidos.')
    expect(api.campos.email).toEqual(['Ingresa un correo válido.'])
    expect(api.campos['personas.0.correo']).toEqual(['Obligatorio.'])
  })

  it('401 usa mensaje de sesión terminada', () => {
    // Sin title en el cuerpo: cae en el mensaje fijo de estado (si hay title < 500, gana el title).
    const err = axiosError(401, { status: 401 })
    const api = extraerError(err)
    expect(api.status).toBe(401)
    expect(api.mensaje).toBe('Tu sesión terminó. Vuelve a iniciar sesión para continuar.')
  })

  it('sin respuesta de red usa mensaje de conexión', () => {
    const err = new AxiosError('network')
    expect(axios.isAxiosError(err)).toBe(true)
    const api = extraerError(err)
    expect(api.status).toBeUndefined()
    expect(api.mensaje).toBe('No se pudo conectar con Norvia. Revisa tu conexión e inténtalo de nuevo.')
  })
})
