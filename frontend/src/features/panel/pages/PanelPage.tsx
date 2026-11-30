import { CircleAlert, Gauge } from 'lucide-react'
import { useEffect } from 'react'
import { Link } from 'react-router-dom'
import { Boton } from '@/shared/components/ui/Boton'
import { clasesBoton } from '@/shared/components/ui/clases'
import { useCargaVisible } from '@/shared/hooks/useCargaVisible'
import { usePeticion } from '@/shared/hooks/usePeticion'
import { useSesion } from '@/shared/sesion'
import { obtenerPanel } from '../api/panel'
import { CargandoTarjetas, TarjetaDocumentos, TarjetaEventos, TarjetaPlan, TarjetaRiesgos } from '../components/Tarjetas'
import { TarjetaVencimientos } from '../components/TarjetaVencimientos'
import type { Panel } from '../types/panel'

/** "28 de noviembre de 2026, 10:15 a. m.", en hora de Honduras. */
const fechaHoraLarga = (iso: string) =>
  new Date(iso).toLocaleString('es-HN', { timeZone: 'America/Tegucigalpa', dateStyle: 'long', timeStyle: 'short' })

/** La empresa todavía no tiene nada que medir: un solo estado vacío en lugar de las cuatro cards. */
const sinNingunDato = ({ riesgos, plan, eventos, documentos }: Panel) =>
  Object.values(riesgos.porNivel).every((n) => n === 0) &&
  riesgos.sinEvaluar === 0 &&
  plan.total === 0 &&
  Object.values(eventos.porTipo).every((n) => n === 0) &&
  documentos.vigentes === 0 &&
  documentos.enBorrador === 0

/**
 * HU-087: cómo va la seguridad y salud de la empresa (design-system.md § Panel de avance). Nivel 1, sin acción
 * principal: el panel se lee, no se opera. No repite el inicio: el inicio dice qué hay por atender. Las cifras se
 * calculan al abrirlo y no muestran datos personales.
 *
 * La grilla tiene 12 columnas desde 768 px: Riesgos (6) y Plan (6), Vence este mes (12, HU-089), y Eventos (8) y
 * Documentos (4). Vence este mes (HU-089) es otra fuente, con su propia carga y su propio error: si las cifras fallan,
 * se sigue viendo, y al revés. En la empresa sin ningún dato solo aparece si el mes en curso tiene recordatorios.
 */
export function PanelPage() {
  const sesion = useSesion()
  const peticion = usePeticion(obtenerPanel)
  const { ejecutar, datos, error, cargando } = peticion
  const cargandoVisible = useCargaVisible(cargando && !datos)
  useEffect(() => void ejecutar(), [ejecutar])

  const empresa = sesion.estado === 'activa' ? (sesion.usuario.empresa?.razonSocial ?? 'la empresa') : 'la empresa'
  const lugar = empresa.endsWith('.') ? empresa.slice(0, -1) : empresa

  // Vence este mes va entre las cifras: Riesgos y Plan arriba, Eventos y Documentos abajo.
  let antes, despues
  let vencimientos = <TarjetaVencimientos />
  if (error && !datos)
    antes = (
      <section role="alert" className="flex flex-col items-center gap-2 rounded-lg border border-border-default bg-bg-surface px-4 py-12 text-center md:col-span-12">
        <CircleAlert aria-hidden size={32} strokeWidth={1.5} className="text-error-icon" />
        <h2 className="text-md font-semibold">No se pudieron cargar las cifras del panel</h2>
        <p className="text-text-secondary">Revisa tu conexión e inténtalo de nuevo. Lo que vence en el mes se carga aparte.</p>
        <Boton variante="secundario" cargando={cargando} textoCargando="Reintentando…" onClick={() => void ejecutar()}>
          Reintentar
        </Boton>
      </section>
    )
  else if (!datos) {
    antes = cargandoVisible && <CargandoTarjetas cards={['riesgos', 'plan']} />
    despues = cargandoVisible && <CargandoTarjetas cards={['eventos', 'documentos']} />
  } else if (sinNingunDato(datos)) {
    antes = (
      <section className="flex flex-col items-center gap-2 rounded-lg border border-border-default bg-bg-surface px-4 py-16 text-center md:col-span-12">
        <Gauge aria-hidden size={32} strokeWidth={1.5} className="text-text-tertiary" />
        <h2 className="text-md font-semibold">Todavía no hay datos para el panel</h2>
        <p className="max-w-layout-narrow text-text-secondary">
          Cuando identifiques riesgos, armes el plan o se reporten eventos, aquí verás cómo va la empresa.
        </p>
        <Link to="/riesgos" className={`${clasesBoton('primario')} mt-2`}>
          Ir a la matriz de riesgos
        </Link>
      </section>
    )
    vencimientos = <TarjetaVencimientos soloConRecordatorios />
  } else {
    antes = (
      <>
        <TarjetaRiesgos riesgos={datos.riesgos} />
        <TarjetaPlan plan={datos.plan} />
      </>
    )
    despues = (
      <>
        <TarjetaEventos eventos={datos.eventos} />
        <TarjetaDocumentos documentos={datos.documentos} />
      </>
    )
  }

  return (
    <div className="grid w-full max-w-layout grid-cols-1 gap-8">
      <header className="grid gap-2">
        <h1 className="text-xl font-semibold">Panel de avance</h1>
        <p className="text-text-secondary">
          Cómo va la seguridad y salud en {lugar}.{datos && ` Cifras al ${fechaHoraLarga(datos.generadoEn)}.`}
        </p>
      </header>
      <div className="grid grid-cols-1 gap-6 md:grid-cols-12">
        <div aria-busy={cargando} className="contents">
          {antes}
        </div>
        {vencimientos}
        <div aria-busy={cargando} className="contents">
          {despues}
        </div>
      </div>
    </div>
  )
}
