import { Paperclip, TriangleAlert } from 'lucide-react'
import { useCallback, useEffect, useState } from 'react'
import { extraerError } from '@/shared/api/errores'
import { Aviso } from '@/shared/components/ui/Aviso'
import { Boton } from '@/shared/components/ui/Boton'
import { usePeticion } from '@/shared/hooks/usePeticion'
import { listarArchivos, subirArchivo } from './api'
import { BarraProgreso } from './BarraProgreso'
import { FilaArchivo } from './FilaArchivo'
import { SubirArchivo } from './SubirArchivo'
import type { ListaArchivos as Lista } from './types'

interface Props {
  titulo: string
  ruta: string
  onCantidad?: (n: number) => void
}

export function ListaArchivos({ titulo, ruta, onCantidad }: Props) {
  const peticion = usePeticion(listarArchivos)
  const [progreso, setProgreso] = useState<number>()
  const [errorSubida, setErrorSubida] = useState<string>()
  const { ejecutar } = peticion
  const cargar = useCallback(() => void ejecutar(ruta), [ejecutar, ruta])
  useEffect(cargar, [cargar])

  const lista: Lista | undefined = peticion.datos
  useEffect(() => {
    if (lista) onCantidad?.(lista.archivos.length)
  }, [lista, onCantidad])

  const subir = async (archivo: File, codigo: string) => {
    setErrorSubida(undefined)
    setProgreso(0)
    try {
      await subirArchivo(ruta, archivo, codigo, setProgreso)
      await ejecutar(ruta)
    } catch (causa) {
      setErrorSubida(extraerError(causa).mensaje)
    } finally {
      setProgreso(undefined)
    }
  }

  if (peticion.error && !lista) {
    return (
      <section className="grid gap-3">
        <h2 className="text-md font-semibold">{titulo}</h2>
        <div className="flex flex-col items-center gap-3 rounded-lg border border-border-default bg-bg-surface px-4 py-8 text-center">
          <TriangleAlert aria-hidden size={32} strokeWidth={1.5} className="text-error-icon" />
          <p className="text-text-secondary">{peticion.error.mensaje}</p>
          <Boton variante="secundario" onClick={cargar}>
            Reintentar
          </Boton>
        </div>
      </section>
    )
  }

  return (
    <section className="grid gap-3">
      <h2 className="text-md font-semibold">{titulo}</h2>
      {!lista ? (
        <div aria-busy="true" aria-label={`Cargando ${titulo.toLowerCase()}`} className="h-table-row animate-pulse rounded-sm bg-bg-subtle motion-reduce:animate-none" />
      ) : (
        <>
          {lista.puedeSubir && (
            <SubirArchivo tipos={lista.tiposPermitidos} disabled={progreso !== undefined} onListo={subir} />
          )}
          {progreso !== undefined && <BarraProgreso porcentaje={progreso} />}
          {errorSubida && <Aviso tipo="error">{errorSubida}</Aviso>}
          {lista.archivos.length === 0 ? (
            <div className="flex flex-col items-center gap-2 rounded-lg border border-border-default bg-bg-surface px-4 py-8 text-center">
              <Paperclip aria-hidden size={32} strokeWidth={1.5} className="text-text-tertiary" />
              <p className="text-text-secondary">Todavía no hay archivos.</p>
            </div>
          ) : (
            <ul className="grid gap-2">
              {lista.archivos.map((a) => (
                <FilaArchivo key={a.id} archivo={a} onQuitado={cargar} />
              ))}
            </ul>
          )}
        </>
      )}
    </section>
  )
}
