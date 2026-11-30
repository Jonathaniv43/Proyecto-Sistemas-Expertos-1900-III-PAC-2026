import { useLayoutEffect, useRef } from 'react'

/**
 * Animaciones de entrada de la landing (design-system.md § Landing): marca la raíz con `data-animar` y, cuando cada
 * elemento con `data-aparece` entra en pantalla, le pone `data-visible` (el CSS hace el resto). Sin IntersectionObserver
 * o con reducción de movimiento no marca nada y todo se ve quieto desde el principio.
 */
export function useAparecer<T extends HTMLElement>() {
  const ref = useRef<T>(null)

  useLayoutEffect(() => {
    const raiz = ref.current
    if (!raiz || !('IntersectionObserver' in window)) return
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return

    raiz.dataset.animar = ''
    const observador = new IntersectionObserver(
      (entradas) => {
        for (const entrada of entradas) {
          if (!entrada.isIntersecting) continue
          ;(entrada.target as HTMLElement).dataset.visible = ''
          observador.unobserve(entrada.target)
        }
      },
      { rootMargin: '0px 0px -10% 0px', threshold: 0.1 },
    )
    raiz.querySelectorAll('[data-aparece]').forEach((el) => observador.observe(el))
    return () => {
      observador.disconnect()
      delete raiz.dataset.animar
    }
  }, [])

  return ref
}
