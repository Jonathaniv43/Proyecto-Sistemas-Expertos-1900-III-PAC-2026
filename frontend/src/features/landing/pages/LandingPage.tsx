import { useSesion } from '@/shared/sesion'
import { BarraLanding } from '../components/BarraLanding'
import { Portada } from '../components/Portada'
import { Cierre, ComoFunciona, ParaCadaPersona, Pie, Preguntas, Privacidad, QueCubre } from '../components/Secciones'
import { useAparecer } from '../hooks/useAparecer'

/**
 * Landing pública (design-system.md § Landing; versión 5, 30-11-2026): qué hace Norvia, cómo funciona, qué cubre del
 * reglamento y qué ve cada persona, para que una empresa decida registrarse (HU-017) o inicie sesión. Con sesión
 * iniciada, en lugar de registrar ofrece ir al inicio. Usa su propia barra y franjas de borde a borde: es la excepción
 * del layout público.
 */
export function LandingPage() {
  const sesion = useSesion()
  const usuario = sesion.estado === 'activa' ? sesion.usuario : null
  const raiz = useAparecer<HTMLElement>()

  return (
    <>
      <BarraLanding conSesion={usuario !== null} />
      <main ref={raiz}>
        <Portada usuario={usuario} />
        <ComoFunciona />
        <QueCubre />
        <ParaCadaPersona />
        <Privacidad />
        <Preguntas />
        <Cierre conSesion={usuario !== null} />
      </main>
      <Pie conSesion={usuario !== null} />
    </>
  )
}
