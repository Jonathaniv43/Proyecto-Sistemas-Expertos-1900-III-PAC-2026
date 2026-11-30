import { Check, House, LayoutGrid, ListChecks } from 'lucide-react'
import { useId, useState, type CSSProperties } from 'react'
import { Insignia } from '@/shared/components/ui/Insignia'
import { variablesDeMarca } from '@/shared/marca'
import { EtiquetaRiesgo } from '@/shared/riesgo/EtiquetaRiesgo'

interface VistaPreviaMarcaProps {
  color: string | null
  logoClaro: string | null
  logoOscuro: string | null
  empresa: string
}

/**
 * "Así se verá Norvia" (design-system.md § Pantalla de configuración): un menú angosto y una pantalla de ejemplo con
 * el color elegido, en su propio modo. Es lo único que cambia mientras se edita; la app cambia al guardar.
 */
export function VistaPreviaMarca({ color, logoClaro, logoOscuro, empresa }: VistaPreviaMarcaProps) {
  const [modo, setModo] = useState<'claro' | 'oscuro'>('claro')
  const id = useId()
  const logo = modo === 'oscuro' ? (logoOscuro ?? logoClaro) : logoClaro

  return (
    <section className="grid gap-3 rounded-lg border border-border-default bg-bg-surface p-4 sm:p-6" aria-labelledby={`${id}-titulo`}>
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 id={`${id}-titulo`} className="text-md font-semibold">
          Así se verá Norvia
        </h2>
        <div role="radiogroup" aria-label="Modo de la vista previa" className="flex gap-4">
          {(['claro', 'oscuro'] as const).map((m) => (
            <label key={m} className="radio min-h-control-touch sm:min-h-control">
              <input type="radio" name={`${id}-modo`} value={m} checked={modo === m} onChange={() => setModo(m)} />
              <span aria-hidden className="radio-circulo" />
              {m === 'claro' ? 'Claro' : 'Oscuro'}
            </label>
          ))}
        </div>
      </div>

      <div className="vista-marca" data-modo={modo} style={variablesDeMarca(color) as CSSProperties} aria-hidden>
        <div className="vista-marca-menu grid content-start gap-1 bg-bg-surface p-2">
          <div className="grid gap-1 border-b border-border-default px-2 pb-3 mb-2">
            {logo ? (
              <img src={logo} alt="" className="menu-identidad-logo max-h-6" />
            ) : (
              <span className="text-xs text-text-secondary">Norvia</span>
            )}
            <span className="truncate text-xs font-semibold">{empresa}</span>
          </div>
          <span className="flex h-8 items-center gap-2 rounded-md px-2 text-xs font-medium text-text-secondary">
            <House size={16} strokeWidth={1.5} /> Inicio
          </span>
          <span className="flex h-8 items-center gap-2 rounded-md bg-bg-selected px-2 text-xs font-medium text-text-selected">
            <LayoutGrid size={16} strokeWidth={1.5} /> Matriz de riesgos
          </span>
          <span className="flex h-8 items-center gap-2 rounded-md px-2 text-xs font-medium text-text-secondary">
            <ListChecks size={16} strokeWidth={1.5} /> Plan de trabajo
          </span>
        </div>

        <div className="grid min-w-0 content-start gap-3 p-4">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <span className="text-md font-semibold">Matriz de riesgos</span>
            <span className="inline-flex h-8 items-center rounded-md bg-action-primary px-3 text-sm font-medium text-text-on-brand">
              Identificar riesgo
            </span>
          </div>
          <span className="flex h-control items-center rounded-md border border-focus-ring bg-bg-surface px-3 ring-3 ring-focus-halo">
            Ruido en el área de carga
          </span>
          <div className="flex flex-wrap items-center gap-4">
            <span className="inline-flex items-center gap-2">
              <span className="grid size-4 place-items-center rounded-sm bg-action-primary text-text-on-brand">
                <Check size={12} strokeWidth={2} />
              </span>
              Requiere evidencia
            </span>
            <span className="font-medium text-text-link">Ver el plan de trabajo</span>
          </div>
          <span className="inline-flex h-8 w-fit items-center rounded-md border border-border-strong bg-bg-surface px-3 text-sm font-medium">
            Imprimir
          </span>
          <div className="grid gap-2 border-t border-dashed border-border-strong pt-3">
            <span className="text-xs text-text-secondary">Estos no cambian con tu color</span>
            <div className="flex flex-wrap gap-2">
              <Insignia tipo="exito">Activo</Insignia>
              <EtiquetaRiesgo nivel={{ nivel: 3, clasificacion: 'bajo' }} />
              <EtiquetaRiesgo nivel={{ nivel: 6, clasificacion: 'medio' }} />
              <EtiquetaRiesgo nivel={{ nivel: 12, clasificacion: 'alto' }} />
              <EtiquetaRiesgo nivel={{ nivel: 20, clasificacion: 'critico' }} />
            </div>
            <span className="rounded-md border border-info-border bg-info-bg px-3 py-2 text-xs text-info-text">
              Tienes 2 tareas que vencen esta semana.
            </span>
          </div>
        </div>
      </div>
    </section>
  )
}
