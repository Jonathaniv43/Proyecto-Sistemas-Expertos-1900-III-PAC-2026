import { describe, expect, it } from 'vitest'
import { aSolicitud, claveDe, esquemaRespuesta, RUTA_SIN_RESPUESTAS } from '@/features/encuestas/schemas/respuesta'
import type { EncuestaPendiente } from '@/features/encuestas/types/encuestas'

const encuestaBase = (): EncuestaPendiente => ({
  encuestaId: 'e1',
  titulo: 'Encuesta prueba',
  versionId: 'v1',
  instrucciones: null,
  preguntas: [
    {
      id: 'a1b2c3d4-e5f6-7890-abcd-ef1234567890',
      texto: '¿Comentario?',
      tipoRespuesta: 'respuesta_breve',
      instruccionUi: 'Escribe',
      obligatoria: true,
      maxCaracteres: 100,
      opciones: [],
    },
    {
      id: '11111111-2222-3333-4444-555555555555',
      texto: 'Elige uno',
      tipoRespuesta: 'seleccion_unica',
      instruccionUi: 'Una opción',
      obligatoria: false,
      maxCaracteres: null,
      opciones: [
        { id: 'op1', texto: 'A' },
        { id: 'op2', texto: 'B' },
      ],
    },
  ],
})

describe('claveDe', () => {
  it('quita guiones del id de pregunta', () => {
    expect(claveDe('a1b2c3d4-e5f6-7890-abcd-ef1234567890')).toBe('pa1b2c3d4e5f67890abcdef1234567890')
  })
})

describe('esquemaRespuesta', () => {
  it('falla si la obligatoria está vacía', () => {
    const esquema = esquemaRespuesta(encuestaBase().preguntas)
    const clave = claveDe(encuestaBase().preguntas[0].id)
    const r = esquema.safeParse({ respuestas: { [clave]: '  ', pop2: '' } })
    expect(r.success).toBe(false)
  })

  it('exige al menos una respuesta si todas son opcionales y vacías', () => {
    const preguntas = [{ ...encuestaBase().preguntas[1], obligatoria: false }]
    const esquema = esquemaRespuesta(preguntas)
    const clave = claveDe(preguntas[0].id)
    const r = esquema.safeParse({ respuestas: { [clave]: '' } })
    expect(r.success).toBe(false)
    if (!r.success) {
      const rutas = r.error.issues.map((i) => i.path.join('.'))
      expect(rutas).toContain(RUTA_SIN_RESPUESTAS)
    }
  })
})

describe('aSolicitud', () => {
  it('armar POST solo con preguntas respondidas', () => {
    const encuesta = encuestaBase()
    const claveBreve = claveDe(encuesta.preguntas[0].id)
    const claveUnica = claveDe(encuesta.preguntas[1].id)
    const body = aSolicitud(encuesta, {
      respuestas: {
        [claveBreve]: '  Hola  ',
        [claveUnica]: 'op2',
      },
    })
    expect(body.versionId).toBe('v1')
    expect(body.respuestas).toHaveLength(2)
    expect(body.respuestas[0]).toEqual({
      preguntaId: encuesta.preguntas[0].id,
      textoLibre: 'Hola',
    })
    expect(body.respuestas[1]).toEqual({
      preguntaId: encuesta.preguntas[1].id,
      opcionId: 'op2',
    })
  })
})
