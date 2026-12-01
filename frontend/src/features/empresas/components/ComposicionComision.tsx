import { Clock, Users } from 'lucide-react'
import { textoRepresentantes, textoSuplentes, textoTramo } from '../comision'
import type { Comision } from '../types/perfil'

interface ComposicionComisionProps {
  comision: Comision
  /** El número del que sale el cálculo (el guardado o el que se está escribiendo). */
  trabajadores: number | null
  /** Admin: pide completar el dato; Responsable SST: pide que lo complete quien administra. */
  puedeEditar: boolean
  /** true mientras el número escrito todavía no se guardó. */
  pendiente?: boolean
}

/**
 * HU-028 (design-system.md § Composición de la comisión): bloque anidado de solo lectura, debajo del
 * número de trabajadores permanentes. Norvia no registra la comisión: solo muestra el cálculo.
 */
export function ComposicionComision({ comision, trabajadores, puedeEditar, pendiente = false }: ComposicionComisionProps) {
  const n = comision.representantesPorParte ?? 0
  return (
    <div aria-live="polite" className="grid gap-3 rounded-md bg-bg-subtle p-4">
      <p className="flex items-center gap-2 text-sm font-medium">
        <Users aria-hidden size={16} strokeWidth={1.5} className="shrink-0 text-text-secondary" />
        Comisión Mixta de Higiene y Seguridad
      </p>

      {comision.obligatoria === null || trabajadores === null ? (
        <p>
          {puedeEditar
            ? 'Completa el número de trabajadores permanentes para saber si tu empresa debe tener comisión.'
            : 'Falta el número de trabajadores permanentes. Pide a quien administra la empresa que lo complete.'}
        </p>
      ) : !comision.obligatoria ? (
        <p>Con menos de 10 trabajadores permanentes, tu empresa no está obligada a tener comisión (art. 12 del reglamento).</p>
      ) : (
        <>
          <p>Tu empresa debe tener comisión, con el mismo número de representantes por cada parte.</p>
          {/* El design system apila las cifras bajo 480 px; sin ese breakpoint en el tema, se usa sm. */}
          <dl className="grid gap-3 sm:grid-cols-2">
            {['Por el empleador', 'Por los trabajadores'].map((parte) => (
              <div key={parte} className="grid gap-1 rounded-sm border border-border-default bg-bg-surface p-3">
                <dt className="text-xs text-text-secondary">{parte}</dt>
                <dd>
                  <span className="text-lg font-semibold tabular-nums">{textoRepresentantes(n)}</span>{' '}
                  <span>y {textoSuplentes(comision.suplentesPorParte ?? n)}</span>
                </dd>
              </div>
            ))}
          </dl>
          <p className="text-xs text-text-secondary">
            Con {textoTramo(trabajadores)} trabajadores permanentes, según el art. 14 del reglamento. Norvia no registra la
            comisión ni a sus integrantes.
          </p>
        </>
      )}

      {pendiente && (
        <p className="flex items-center gap-1 text-xs text-text-secondary">
          <Clock aria-hidden size={16} strokeWidth={1.5} className="shrink-0" />
          Se guarda al guardar los cambios del perfil.
        </p>
      )}
    </div>
  )
}
