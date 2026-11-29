import { ChevronRight, CircleCheck, Printer } from 'lucide-react'
import { useId, type ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { ListaMedidores, type Medidor } from '@/shared/components/datos/ListaMedidores'
import { clasesBoton } from '@/shared/components/ui/clases'
import { Insignia } from '@/shared/components/ui/Insignia'
import { CLASES_NIVEL, ETIQUETAS_CLASIFICACION_RIESGO, type ClasificacionRiesgo } from '@/shared/riesgo/niveles'
import type { Panel } from '../types/panel'

// design-system.md § Panel de avance. Cada card es una región con su título; abre con su cifra y luego el desglose.

const porcentaje = (n: number, total: number) => (total ? (n / total) * 100 : 0)

/** Columnas de cada card en la grilla de 12 (desde 768 px). */
const COLUMNAS = { riesgos: 'md:col-span-6', plan: 'md:col-span-6', eventos: 'md:col-span-8', documentos: 'md:col-span-4' }

function Tarjeta({ titulo, ver, columnas, children }: { titulo: string; ver: { texto: string; a: string }; columnas: string; children: ReactNode }) {
  const id = useId()
  return (
    <section
      aria-labelledby={id}
      className={`grid min-w-0 content-start gap-4 rounded-lg border border-border-default bg-bg-surface p-6 ${columnas}`}
    >
      <div className="flex flex-wrap items-baseline justify-between gap-4">
        <h2 id={id} className="text-md font-semibold">
          {titulo}
        </h2>
        <Link to={ver.a} className="inline-flex items-center gap-1 font-medium text-text-link hover:text-text-link-hover hover:underline">
          {ver.texto}
          <ChevronRight aria-hidden size={16} strokeWidth={1.5} />
        </Link>
      </div>
      {children}
    </section>
  )
}

/** La cifra principal en Display, con su aclaración en la misma línea. */
function Cifra({ valor, aclaracion }: { valor: ReactNode; aclaracion: string }) {
  return (
    <p className="flex flex-wrap items-baseline gap-2">
      <span className="text-2xl font-semibold tabular-nums">{valor}</span>
      <span className="text-text-secondary">{aclaracion}</span>
    </p>
  )
}

/** Card sin datos: una línea en lugar del desglose (§ Estados de pantalla, sección sin novedades). */
function SinNovedades({ children }: { children: ReactNode }) {
  return (
    <p className="flex items-center gap-2 text-text-secondary">
      <CircleCheck aria-hidden size={16} strokeWidth={1.5} className="shrink-0" />
      {children}
    </p>
  )
}

const NIVELES: { nivel: ClasificacionRiesgo; rango: string }[] = [
  { nivel: 'critico', rango: '15–25' },
  { nivel: 'alto', rango: '10–14' },
  { nivel: 'medio', rango: '5–9' },
  { nivel: 'bajo', rango: '1–4' },
]

/** Riesgos confirmados por la clasificación de su última evaluación inicial, como la matriz. El % es sobre los evaluados. */
export function TarjetaRiesgos({ riesgos }: { riesgos: Panel['riesgos'] }) {
  const evaluados = Object.values(riesgos.porNivel).reduce((s, n) => s + n, 0)
  const total = evaluados + riesgos.sinEvaluar
  const filas: Medidor[] = NIVELES.map(({ nivel, rango }) => ({
    clave: nivel,
    etiqueta: ETIQUETAS_CLASIFICACION_RIESGO[nivel],
    marca: <span aria-hidden className={`cuadro-riesgo ${CLASES_NIVEL[nivel]}`} />,
    complemento: rango,
    cantidad: riesgos.porNivel[nivel],
    porcentaje: porcentaje(riesgos.porNivel[nivel], evaluados),
  }))

  return (
    <Tarjeta titulo="Riesgos" ver={{ texto: 'Ver la matriz', a: '/riesgos' }} columnas={COLUMNAS.riesgos}>
      <Cifra valor={total} aclaracion={total === 1 ? 'riesgo confirmado en la matriz' : 'riesgos confirmados en la matriz'} />
      {total === 0 ? (
        <SinNovedades>Todavía no hay riesgos en la matriz.</SinNovedades>
      ) : (
        <>
          {evaluados > 0 && <ListaMedidores filas={filas} unidad={['riesgo', 'riesgos']} />}
          <p className="flex flex-wrap items-center gap-x-4 gap-y-2 text-text-secondary tabular-nums">
            <span className="inline-flex items-center gap-2">
              <Insignia tipo="advertencia">Sin control</Insignia>
              {riesgos.altosSinControl} alto o crítico
            </span>
            <span>{riesgos.sinEvaluar} sin evaluar</span>
            <span>{riesgos.conEvaluacionResidual} con evaluación residual</span>
          </p>
        </>
      )}
    </Tarjeta>
  )
}

/** Avance del plan sin las canceladas. Sin tareas, "—" en lugar de 0 %. */
export function TarjetaPlan({ plan }: { plan: Panel['plan'] }) {
  const cifras: { rotulo: string; valor: number; insignia?: ReactNode }[] = [
    { rotulo: 'Pendientes', valor: plan.pendientes },
    { rotulo: 'En progreso', valor: plan.enProgreso },
    { rotulo: 'Completadas', valor: plan.completadas },
    { rotulo: 'Vencidas', valor: plan.vencidas, insignia: <Insignia tipo="error">Vencida</Insignia> },
  ]

  return (
    <Tarjeta titulo="Plan de trabajo" ver={{ texto: 'Ver el plan', a: '/plan-de-trabajo' }} columnas={COLUMNAS.plan}>
      {plan.total === 0 ? (
        <>
          <Cifra valor="—" aclaracion="Todavía no hay tareas en el plan" />
          <SinNovedades>Cuando armes el plan, aquí verás su avance.</SinNovedades>
        </>
      ) : (
        <>
          <Cifra
            valor={`${plan.porcentajeCompletado} %`}
            aclaracion={`${plan.completadas} de ${plan.total} ${plan.total === 1 ? 'tarea completada' : 'tareas completadas'}`}
          />
          <span
            role="img"
            aria-label={`Avance del plan: ${plan.porcentajeCompletado} %`}
            className="flex h-2 w-full overflow-hidden rounded-full bg-dato-pista"
          >
            {plan.porcentajeCompletado > 0 && (
              <span className="h-full rounded-full bg-dato-serie" style={{ width: `${plan.porcentajeCompletado}%` }} />
            )}
          </span>
          <dl className="grid grid-cols-2 gap-4 sm:grid-cols-4">
            {cifras.map((c) => (
              <div key={c.rotulo} className="grid gap-1">
                <dt className="text-xs text-text-secondary">{c.rotulo}</dt>
                <dd className="flex flex-wrap items-center gap-2 text-lg font-semibold tabular-nums">
                  {c.valor}
                  {c.insignia}
                </dd>
              </div>
            ))}
          </dl>
          <p className="text-xs text-text-secondary">Las canceladas no cuentan.</p>
        </>
      )}
    </Tarjeta>
  )
}

/** El orden fijo de § Estadísticas de eventos. */
const TIPOS: { tipo: keyof Panel['eventos']['porTipo']; nombre: string }[] = [
  { tipo: 'accidente', nombre: 'Accidente' },
  { tipo: 'incidente', nombre: 'Incidente' },
  { tipo: 'enfermedad_profesional', nombre: 'Enfermedad profesional' },
  { tipo: 'condicion_insegura', nombre: 'Condición insegura' },
]

/** Eventos del año en curso (hora de Honduras), sin los descartados. */
export function TarjetaEventos({ eventos }: { eventos: Panel['eventos'] }) {
  const total = Object.values(eventos.porTipo).reduce((s, n) => s + n, 0)
  const filas: Medidor[] = TIPOS.map(({ tipo, nombre }) => ({
    clave: tipo,
    etiqueta: nombre,
    cantidad: eventos.porTipo[tipo],
    porcentaje: porcentaje(eventos.porTipo[tipo], total),
  }))

  return (
    <Tarjeta titulo={`Eventos de ${eventos.anio}`} ver={{ texto: 'Ver estadísticas', a: '/eventos/estadisticas' }} columnas={COLUMNAS.eventos}>
      <Cifra valor={total} aclaracion={`${total === 1 ? 'evento reportado' : 'eventos reportados'} este año, sin los descartados`} />
      {total === 0 ? (
        <SinNovedades>No se reportaron eventos en {eventos.anio}.</SinNovedades>
      ) : (
        <>
          <ListaMedidores filas={filas} unidad={['evento', 'eventos']} />
          <p className="flex flex-wrap items-center gap-x-4 gap-y-2 text-text-secondary tabular-nums">
            <span className="inline-flex items-center gap-2">
              <Insignia tipo="advertencia">Abierto</Insignia>
              {eventos.abiertos}
            </span>
            <span className="inline-flex items-center gap-2">
              <Insignia tipo="info">En investigación</Insignia>
              {eventos.enInvestigacion}
            </span>
          </p>
        </>
      )}
    </Tarjeta>
  )
}

/** Políticas y procedimientos vigentes y en borrador; imprime las vigentes con HU-076. */
export function TarjetaDocumentos({ documentos }: { documentos: Panel['documentos'] }) {
  const { vigentes, enBorrador } = documentos
  return (
    <Tarjeta titulo="Documentos" ver={{ texto: 'Ver documentos', a: '/documentos' }} columnas={COLUMNAS.documentos}>
      <Cifra valor={vigentes} aclaracion={vigentes === 1 ? 'política o procedimiento vigente' : 'políticas y procedimientos vigentes'} />
      {vigentes === 0 && enBorrador === 0 ? (
        <SinNovedades>Todavía no hay políticas ni procedimientos.</SinNovedades>
      ) : (
        <>
          <p className="text-text-secondary tabular-nums">{enBorrador} en borrador</p>
          {vigentes > 0 && (
            <Link to="/documentos/imprimir" className={`${clasesBoton('secundario')} justify-self-start`}>
              <Printer aria-hidden size={16} strokeWidth={1.5} />
              Imprimir las vigentes
            </Link>
          )}
        </>
      )}
    </Tarjeta>
  )
}

/** Skeleton de las cards de cifras pedidas, con su forma y su lugar en la grilla. */
export function CargandoTarjetas({ cards }: { cards: (keyof typeof COLUMNAS)[] }) {
  return (
    <>
      {cards.map((c) => (
        <div
          key={c}
          aria-hidden
          className={`grid content-start gap-4 rounded-lg border border-border-default bg-bg-surface p-6 ${COLUMNAS[c]}`}
        >
          <div className="h-6 w-1/3 animate-pulse rounded-sm bg-bg-subtle motion-reduce:animate-none" />
          <div className="h-8 w-1/4 animate-pulse rounded-sm bg-bg-subtle motion-reduce:animate-none" />
          <div className="h-16 animate-pulse rounded-sm bg-bg-subtle motion-reduce:animate-none" />
        </div>
      ))}
    </>
  )
}
