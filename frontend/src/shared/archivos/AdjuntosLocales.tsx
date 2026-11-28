import { Paperclip } from 'lucide-react'
import { useEffect } from 'react'
import { Aviso } from '@/shared/components/ui/Aviso'
import { FilaArchivo } from './FilaArchivo'
import { SubirArchivo } from './SubirArchivo'
import type { ArchivoPendiente, TipoPermitido } from './types'

interface Props {
  tipos: TipoPermitido[]
  pendientes: ArchivoPendiente[]
  onCambiar: (siguiente: ArchivoPendiente[]) => void
  error?: string
  disabled?: boolean
}

export function AdjuntosLocales({ tipos, pendientes, onCambiar, error, disabled }: Props) {
  useEffect(() => {
    return () => {
      for (const p of pendientes) if (p.vistaPrevia) URL.revokeObjectURL(p.vistaPrevia)
    }
    // Solo al desmontar.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [])

  const agregar = (archivo: File, codigoTipo: string) => {
    const vistaPrevia = archivo.type.startsWith('image/') ? URL.createObjectURL(archivo) : undefined
    onCambiar([...pendientes, { clave: crypto.randomUUID(), archivo, codigoTipo, vistaPrevia }])
  }

  const quitar = (clave: string) => {
    const item = pendientes.find((p) => p.clave === clave)
    if (item?.vistaPrevia) URL.revokeObjectURL(item.vistaPrevia)
    onCambiar(pendientes.filter((p) => p.clave !== clave))
  }

  return (
    <section className="grid gap-3">
      <h2 className="text-md font-semibold">Evidencias</h2>
      <p className="text-sm text-text-secondary">Adjunta al menos una foto o un PDF. Puedes tomarla con la cámara.</p>
      <SubirArchivo tipos={tipos} disabled={disabled} onListo={agregar} />
      {error && <Aviso tipo="error">{error}</Aviso>}
      {pendientes.length === 0 ? (
        <div className="flex flex-col items-center gap-2 rounded-lg border border-border-default bg-bg-surface px-4 py-8 text-center">
          <Paperclip aria-hidden size={32} strokeWidth={1.5} className="text-text-tertiary" />
          <p className="text-text-secondary">Todavía no hay archivos.</p>
        </div>
      ) : (
        <ul className="grid gap-2">
          {pendientes.map((p) => (
            <FilaArchivo
              key={p.clave}
              archivo={{
                id: p.clave,
                nombreOriginal: p.archivo.name,
                tipoContenido: p.archivo.type,
                tamanoBytes: p.archivo.size,
                fechaSubida: '',
                codigoTipoArchivo: p.codigoTipo,
                activo: true,
                puedeDesactivar: true,
              }}
              vistaPrevia={p.vistaPrevia}
              onQuitarLocal={() => quitar(p.clave)}
              textoQuitar="No se enviará con el reporte."
            />
          ))}
        </ul>
      )}
    </section>
  )
}
