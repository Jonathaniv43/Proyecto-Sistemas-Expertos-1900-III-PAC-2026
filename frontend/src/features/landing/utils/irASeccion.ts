import type { MouseEvent } from 'react'

/**
 * Enlace a una sección de la landing que baja deslizándose (salto directo con reducción de movimiento). Conserva el
 * `href="#seccion"` para abrirlo en otra pestaña o sin JavaScript, deja ese hash en la dirección y pasa el foco a la
 * sección para seguir con el teclado desde ahí.
 */
export function irASeccion(e: MouseEvent<HTMLAnchorElement>) {
  const id = e.currentTarget.hash.slice(1)
  const destino = id ? document.getElementById(id) : null
  if (!destino || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey || e.button !== 0) return
  e.preventDefault()
  const reducir = window.matchMedia('(prefers-reduced-motion: reduce)').matches
  destino.scrollIntoView({ behavior: reducir ? 'auto' : 'smooth', block: 'start' })
  history.replaceState(null, '', `#${id}`)
  destino.focus({ preventScroll: true })
}
