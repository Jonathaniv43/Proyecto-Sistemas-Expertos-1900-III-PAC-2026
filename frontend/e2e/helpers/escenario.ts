import fs from 'node:fs'
import path from 'node:path'
import type { EscenarioE2E } from './api'
import { authDir } from './paths'

export function leerEscenario(): EscenarioE2E {
  const ruta = path.join(authDir, 'escenario.json')
  return JSON.parse(fs.readFileSync(ruta, 'utf8')) as EscenarioE2E
}

export const authPath = (nombre: 'admin' | 'responsable' | 'encuestado') =>
  path.join(authDir, `${nombre}.json`)
