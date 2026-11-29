import { ChevronLeft, ChevronRight, CircleAlert, CircleCheck } from 'lucide-react'
import { useEffect, useId, useState } from 'react'
import { Link } from 'react-router-dom'
import { Aviso } from '@/shared/components/ui/Aviso'
import { Boton } from '@/shared/components/ui/Boton'
import { BotonIcono } from '@/shared/components/ui/BotonIcono'
import { estadoVolver } from '@/shared/components/ui/estadoVolver'
import { Insignia } from '@/shared/components/ui/Insignia'
import { useCargaVisible } from '@/shared/hooks/useCargaVisible'
import { usePeticion } from '@/shared/hooks/usePeticion'
import { ESTADOS_TAREA } from '@/shared/tareas'
import { hoyHonduras } from '@/shared/validacion'
import { obtenerVencimientos } from '../api/panel'
import type { RecordatorioMes, VencimientosMes } from '../types/panel'

// design-system.md § Panel de avance: Vence este mes, Recordatorios y Tareas del mes (HU-089).

const MESES = ['enero', 'febrero', 'marzo', 'abril', 'mayo', 'junio', 'julio', 'agosto', 'septiembre', 'octubre', 'noviembre', 'diciembre']

/** "2026-11": el mes de hoy en Honduras, el mismo que usa el servidor por defecto. */
const mesActual = () => hoyHonduras().slice(0, 7)

/** ("2026-12", 1) → "2027-01". */
const sumarMes = (mes: string, delta: number) => {
  const [a, m] = mes.split('-').map(Number)
  const total = a * 12 + (m - 1) + delta
  return `${Math.floor(total / 12)}-${String((total % 12) + 1).padStart(2, '0')}`
}

const partes = (mes: string) => {
  const [a, m] = mes.split('-').map(Number)
  return { anio: a, nombre: MESES[m - 1] }
}

/** "2026-11-30" → "30 nov": el año ya está en el mes de la card. */
const diaYMes = (iso: string) =>
  new Date(`${iso}T12:00:00`).toLocaleDateString('es-HN', { day: 'numeric', month: 'short' }).replace('.', '')

/** Texto de cada recordatorio del reglamento. Norvia no registra las reuniones ni genera el informe. */
const RECORDATORIOS: Record<RecordatorioMes, { tipo: 'info' | 'advertencia'; titulo: string; texto: string }> = {
  reunion_mensual_comision: {
    tipo: 'info',
    titulo: 'Reunión de la comisión',
    texto:
      'La empresa debe tener comisión, y la comisión debe reunirse al menos una vez al mes (art. 24 del reglamento). Norvia no registra las reuniones.',
  },
  informe_anual: {
    tipo: 'advertencia',
    titulo: 'Informe anual',
    texto:
      'La comisión lo presenta a la Secretaría de Trabajo en la última quincena de noviembre, con copia al IHSS (art. 25.o). Norvia no genera este informe.',
  },
}

interface TarjetaVencimientosProps {
  /**
   * Empresa sin ningún dato (§ Panel de avance): la card solo se muestra si el mes en curso tiene recordatorios. Se
   * decide con la primera respuesta, así no desaparece al pasar a un mes que no los tiene.
   */
  soloConRecordatorios?: boolean
}

/**
 * HU-089: lo que vence en el mes elegido, a todo el ancho de la grilla. Carga y falla aparte de las cifras del panel.
 * Primero los recordatorios del reglamento y después las tareas, que en celular pasan a filas apiladas.
 */
export function TarjetaVencimientos({ soloConRecordatorios = false }: TarjetaVencimientosProps) {
  const idTitulo = useId()
  const hoy = mesActual()
  const [mes, setMes] = useState(hoy)
  const [recordatoriosDelMesActual, setRecordatoriosDelMesActual] = useState<number>()
  const { ejecutar, datos, error, cargando } = usePeticion(obtenerVencimientos)
  const delMes = datos?.mes === mes ? datos : undefined
  const cargandoVisible = useCargaVisible(cargando && !delMes)

  useEffect(() => {
    void ejecutar(mes).then((r) => {
      if (r && r.mes === hoy) setRecordatoriosDelMesActual((previo) => previo ?? r.recordatorios.length)
    })
  }, [ejecutar, mes, hoy])

  if (soloConRecordatorios && !recordatoriosDelMesActual) return null

  const { anio, nombre } = partes(mes)
  const titulo = `Vence en ${nombre}${anio !== partes(hoy).anio ? ` de ${anio}` : ''}`

  let cuerpo
  if (delMes) cuerpo = <Contenido datos={delMes} nombreMes={nombre} />
  else if (error && !cargando)
    cuerpo = (
      <div role="alert" className="flex flex-col items-center gap-2 px-4 py-8 text-center">
        <CircleAlert aria-hidden size={32} strokeWidth={1.5} className="text-error-icon" />
        <h3 className="text-md font-semibold">No se pudo cargar lo que vence en {nombre}</h3>
        <p className="text-text-secondary">Revisa tu conexión e inténtalo de nuevo. Las cifras del panel se cargan aparte.</p>
        <Boton variante="secundario" onClick={() => void ejecutar(mes)}>
          Reintentar
        </Boton>
      </div>
    )
  else cuerpo = cargandoVisible ? <Cargando /> : null

  return (
    <section
      aria-labelledby={idTitulo}
      aria-busy={cargando}
      className="grid min-w-0 content-start gap-4 rounded-lg border border-border-default bg-bg-surface p-6 md:col-span-12"
    >
      {/* En celular el mes baja debajo del título. */}
      <div className="flex flex-col gap-2 md:flex-row md:items-center md:justify-between md:gap-4">
        <h2 id={idTitulo} className="text-md font-semibold">
          {titulo}
        </h2>
        <div className="flex flex-wrap items-center gap-1">
          <BotonIcono etiqueta="Mes anterior" onClick={() => setMes((m) => sumarMes(m, -1))}>
            <ChevronLeft aria-hidden size={16} strokeWidth={1.5} />
          </BotonIcono>
          <span aria-live="polite" className="px-2 text-center font-medium tabular-nums">
            {nombre.charAt(0).toUpperCase() + nombre.slice(1)} {anio}
          </span>
          <BotonIcono etiqueta="Mes siguiente" onClick={() => setMes((m) => sumarMes(m, 1))}>
            <ChevronRight aria-hidden size={16} strokeWidth={1.5} />
          </BotonIcono>
          {mes !== hoy && (
            <button
              type="button"
              onClick={() => setMes(hoy)}
              className="ml-2 font-medium text-text-link hover:text-text-link-hover hover:underline"
            >
              Este mes
            </button>
          )}
        </div>
      </div>
      {cuerpo}
    </section>
  )
}

function Contenido({ datos, nombreMes }: { datos: VencimientosMes; nombreMes: string }) {
  return (
    <>
      {datos.recordatorios.map((r) => (
        <Aviso key={r} tipo={RECORDATORIOS[r].tipo} titulo={RECORDATORIOS[r].titulo}>
          {RECORDATORIOS[r].texto}
        </Aviso>
      ))}
      {datos.tareas.length === 0 ? (
        <p className="flex items-center gap-2 text-text-secondary">
          <CircleCheck aria-hidden size={16} strokeWidth={1.5} className="shrink-0" />
          Ninguna tarea vence en {nombreMes}.
        </p>
      ) : (
        <div className="overflow-hidden rounded-md border border-border-default">
          <table className="tabla">
            <caption className="sr-only">Tareas que vencen en {nombreMes}</caption>
            <thead className="max-md:hidden">
              <tr>
                <th scope="col">Fecha</th>
                <th scope="col">Tarea</th>
                <th scope="col">Responsable</th>
                <th scope="col">Estado</th>
              </tr>
            </thead>
            <tbody>
              {datos.tareas.map((t) => (
                <FilaTarea key={t.id} tarea={t} />
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  )
}

/** Toda la fila lleva a la tarea en el plan, y "Volver" regresa al panel. */
function FilaTarea({ tarea: t }: { tarea: VencimientosMes['tareas'][number] }) {
  const estado = ESTADOS_TAREA[t.estado]
  const insignias = (
    <span className="flex flex-wrap gap-2">
      <Insignia tipo={estado.tipo}>{estado.texto}</Insignia>
      {t.vencida && <Insignia tipo="error">Vencida</Insignia>}
    </span>
  )
  const responsable = t.responsableNombre ?? <span className="text-text-tertiary">Sin responsable</span>

  return (
    <tr className="fila-enlace">
      <td className="tabular-nums max-md:hidden">{diaYMes(t.fechaLimite)}</td>
      <td className="envolver">
        {/* En celular la fila se apila: la fecha en Caption, el título, el responsable y los badges. */}
        <span className="block text-xs text-text-secondary tabular-nums md:hidden">{diaYMes(t.fechaLimite)}</span>
        <Link
          to={`/plan-de-trabajo/${t.id}`}
          state={estadoVolver('/panel', 'Volver al panel')}
          className="enlace-fila font-medium text-text-primary"
        >
          {t.titulo}
        </Link>
        <span className="mt-1 grid gap-1 md:hidden">
          <span className="text-text-secondary">{responsable}</span>
          {insignias}
        </span>
      </td>
      <td className="envolver text-text-secondary max-md:hidden">{responsable}</td>
      <td className="max-md:hidden">{insignias}</td>
    </tr>
  )
}

/** Skeleton del cuerpo de la card: un aviso y unas filas. El encabezado con el mes se sigue viendo. */
function Cargando() {
  return (
    <div aria-hidden className="grid gap-4">
      <div className="h-12 animate-pulse rounded-md bg-bg-subtle motion-reduce:animate-none" />
      <div className="h-16 animate-pulse rounded-md bg-bg-subtle motion-reduce:animate-none" />
    </div>
  )
}
