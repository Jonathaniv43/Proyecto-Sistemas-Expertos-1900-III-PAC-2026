import path from 'node:path'
import { fileURLToPath } from 'node:url'

const helpersDir = path.dirname(fileURLToPath(import.meta.url))

/** Raíz de `frontend/e2e/` (el paquete es ESM: no hay `__dirname`). */
export const e2eRoot = path.join(helpersDir, '..')

export const authDir = path.join(e2eRoot, '.auth')