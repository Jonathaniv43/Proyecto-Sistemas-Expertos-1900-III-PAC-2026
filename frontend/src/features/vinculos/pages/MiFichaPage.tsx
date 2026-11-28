import { TriangleAlert } from 'lucide-react'
import { useEffect } from 'react'
import { useParams } from 'react-router-dom'
import { FichaArchivosVinculo } from '@/shared/archivos'
import { Boton } from '@/shared/components/ui/Boton'
import { Volver } from '@/shared/components/ui/Volver'
import { useCargaVisible } from '@/shared/hooks/useCargaVisible'
import { usePeticion } from '@/shared/hooks/usePeticion'
import { useSesion } from '@/shared/sesion'
import { listarVinculos } from '../api/vinculos'

/**
 * Fotografía y documento de identidad del vínculo (propio en /cuenta, o el de otra persona en /personas/:id).
 */
export function MiFichaPage() {
  const { id } = useParams()
  const sesion = useSesion()
  const miId = sesion.estado === 'activa' ? sesion.usuario.vinculoId : null
  const vinculoId = id ?? miId ?? ''
  const propio = !id || id === miId
  const personas = usePeticion(listarVinculos)
  const cargandoVisible = useCargaVisible(personas.cargando)
  const { ejecutar } = personas
  useEffect(() => {
    if (id) void ejecutar()
  }, [ejecutar, id])

  const persona = personas.datos?.find((v) => v.id === vinculoId)
  const nombre = persona?.nombreCompleto ?? (sesion.estado === 'activa' ? (sesion.usuario.email ?? 'Tu ficha') : 'Ficha')

  if (!vinculoId) {
    return (
      <div className="grid w-full max-w-layout-narrow gap-6">
        <Volver a="/inicio" texto="Volver al inicio" />
        <p className="text-text-secondary">No hay un vínculo en esta sesión.</p>
      </div>
    )
  }

  if (id && personas.error && !personas.datos) {
    return (
      <div className="grid w-full max-w-layout-narrow gap-6">
        <Volver a="/personas" texto="Volver a personas" />
        <section className="flex flex-col items-center gap-4 rounded-lg border border-border-default bg-bg-surface px-4 py-16 text-center">
          <TriangleAlert aria-hidden size={32} strokeWidth={1.5} className="text-error-icon" />
          <h1 className="text-md font-semibold">No se pudo cargar la persona</h1>
          <p className="text-text-secondary">{personas.error.mensaje}</p>
          <Boton variante="secundario" onClick={() => void ejecutar()}>
            Reintentar
          </Boton>
        </section>
      </div>
    )
  }

  return (
    <div className="grid w-full max-w-layout-narrow gap-6">
      {propio ? (
        <header className="grid gap-1">
          <h1 className="text-xl font-semibold">Mi ficha</h1>
          <p className="text-text-secondary">Tu fotografía y tu documento de identidad en esta empresa.</p>
        </header>
      ) : (
        <>
          <Volver a="/personas" texto="Volver a personas" titulo={nombre} />
          {cargandoVisible && !persona ? (
            <div className="h-table-row animate-pulse rounded-sm bg-bg-subtle motion-reduce:animate-none" />
          ) : (
            <header className="grid gap-1">
              <h1 className="text-xl font-semibold">{nombre}</h1>
              {persona && <p className="text-text-secondary">{persona.email}</p>}
            </header>
          )}
        </>
      )}
      <FichaArchivosVinculo vinculoId={vinculoId} nombre={nombre} />
    </div>
  )
}
