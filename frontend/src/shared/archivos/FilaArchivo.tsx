import { Eye, FileText, Image, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { extraerError } from '@/shared/api/errores'
import { DialogoConfirmacion } from '@/shared/components/ui/DialogoConfirmacion'
import { esDocumentoOficina, esImagen, formatearTamano } from './formatos'
import { desactivarArchivo, urlDescarga } from './api'
import type { Archivo } from './types'

interface Props {
  archivo: Archivo
  onQuitado?: () => void
  /** Vista previa local (reporte, antes de enviar). */
  vistaPrevia?: string
  onQuitarLocal?: () => void
  textoQuitar?: string
}

export function FilaArchivo({ archivo, onQuitado, vistaPrevia, onQuitarLocal, textoQuitar }: Props) {
  const [confirmando, setConfirmando] = useState(false)
  const [quitando, setQuitando] = useState(false)
  const [error, setError] = useState<string>()
  const Icono = esImagen(archivo.tipoContenido) ? Image : esDocumentoOficina(archivo.tipoContenido) ? FileText : FileText
  const fecha =
    archivo.fechaSubida && !Number.isNaN(Date.parse(archivo.fechaSubida))
      ? new Date(archivo.fechaSubida).toLocaleDateString('es-HN', { day: 'numeric', month: 'short', year: 'numeric' })
      : undefined

  const ver = async () => {
    if (vistaPrevia) {
      window.open(vistaPrevia, '_blank', 'noopener')
      return
    }
    try {
      const r = await urlDescarga(archivo.id)
      const enlace = document.createElement('a')
      enlace.href = r.url
      enlace.target = '_blank'
      enlace.rel = 'noopener'
      enlace.click()
    } catch (causa) {
      setError(extraerError(causa).mensaje)
    }
  }

  const quitar = async () => {
    if (onQuitarLocal) {
      onQuitarLocal()
      setConfirmando(false)
      return
    }
    setQuitando(true)
    try {
      await desactivarArchivo(archivo.id)
      onQuitado?.()
    } catch (causa) {
      setError(extraerError(causa).mensaje)
    } finally {
      setQuitando(false)
      setConfirmando(false)
    }
  }

  return (
    <li className="grid gap-2 rounded-md border border-border-default px-3 py-3">
      <div className="flex flex-wrap items-center gap-3">
        <Icono aria-hidden size={16} strokeWidth={1.5} className="shrink-0 text-text-secondary" />
        <div className="min-w-0 flex-1">
          <p className="truncate font-medium">{archivo.nombreOriginal}</p>
          <p className="text-xs text-text-secondary tabular-nums">
            {[formatearTamano(archivo.tamanoBytes), fecha].filter(Boolean).join(' · ')}
          </p>
        </div>
        <div className="flex gap-1">
          <button
            type="button"
            className="inline-flex min-h-control-touch items-center gap-2 px-2 text-sm font-medium text-text-link hover:text-text-link-hover sm:min-h-control"
            onClick={() => void ver()}
          >
            <Eye aria-hidden size={16} strokeWidth={1.5} />
            Ver
          </button>
          {archivo.puedeDesactivar && (
            <button
              type="button"
              className="inline-flex min-h-control-touch items-center gap-2 px-2 text-sm font-medium text-action-danger hover:underline sm:min-h-control"
              onClick={() => setConfirmando(true)}
            >
              <Trash2 aria-hidden size={16} strokeWidth={1.5} />
              Quitar
            </button>
          )}
        </div>
      </div>
      {error && <p className="text-sm text-error-text">{error}</p>}
      <DialogoConfirmacion
        abierto={confirmando}
        titulo={`¿Quitar «${archivo.nombreOriginal}»?`}
        textoConfirmar="Quitar"
        textoCargando="Quitando…"
        peligro
        cargando={quitando}
        onConfirmar={() => void quitar()}
        onCancelar={() => setConfirmando(false)}
      >
        {textoQuitar ?? 'Dejará de verse en la lista; el registro queda en el historial.'}
      </DialogoConfirmacion>
    </li>
  )
}
