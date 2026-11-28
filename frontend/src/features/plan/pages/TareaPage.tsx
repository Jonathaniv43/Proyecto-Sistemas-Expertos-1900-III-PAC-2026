import { useLocation, useParams } from 'react-router-dom'
import { ListaArchivos } from '@/shared/archivos'
import { Volver } from '@/shared/components/ui/Volver'

/** Detalle de una tarea del plan: evidencias (HU-045). */
export function TareaPage() {
  const { id = '' } = useParams()
  const titulo = (useLocation().state as { titulo?: string } | null)?.titulo ?? 'Tarea'

  return (
    <div className="grid w-full max-w-layout-narrow gap-6">
      <Volver a="/plan-de-trabajo" texto="Volver al plan de trabajo" titulo={titulo} />
      <header>
        <h1 className="text-xl font-semibold">{titulo}</h1>
      </header>
      <ListaArchivos titulo="Evidencias" ruta={`/plan-trabajo/tareas/${id}/archivos`} />
    </div>
  )
}
