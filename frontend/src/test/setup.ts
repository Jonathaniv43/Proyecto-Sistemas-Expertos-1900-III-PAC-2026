import { beforeEach } from 'vitest'
import { sesion } from '@/shared/api'

/** Limpia almacenamiento y memoria de sesión entre pruebas. */
beforeEach(() => {
  localStorage.clear()
  sessionStorage.clear()
  sesion.terminar('cerrada')
})