import { ImageIcon, Trash2, Upload } from 'lucide-react'
import { useId, useRef } from 'react'
import { clasesBoton } from '@/shared/components/ui/clases'

interface EspacioLogoProps {
  titulo: string
  opcional?: boolean
  fondo: 'claro' | 'oscuro'
  /** URL del logo elegido (guardado o recién elegido). */
  url: string | null
  /** Logo que se muestra cuando no hay propio (el claro sobre fondo oscuro). */
  urlRespaldo?: string | null
  nombre?: string
  tamano?: string
  accept: string
  onElegir: (archivo: File) => void
  onQuitar: () => void
}

/**
 * Un espacio de logo (design-system.md § Pantalla de configuración → Logo): el lienzo con su fondo real, nombre y
 * tamaño, y "Cambiar" y "Quitar"; sin logo, "Subir logo".
 */
export function EspacioLogo({ titulo, opcional, fondo, url, urlRespaldo, nombre, tamano, accept, onElegir, onQuitar }: EspacioLogoProps) {
  const id = useId()
  const entrada = useRef<HTMLInputElement>(null)
  const mostrado = url ?? urlRespaldo ?? null

  return (
    <div className="grid content-start gap-2">
      <span className="text-sm font-medium">
        {titulo}
        {opcional && <span className="text-xs font-normal text-text-secondary"> (opcional)</span>}
      </span>
      <div className="lienzo-logo" data-fondo={fondo}>
        {mostrado ? (
          <img src={mostrado} alt={url ? `Logo para fondo ${fondo}` : 'Logo para fondo claro, sobre fondo oscuro'} />
        ) : (
          <span className="grid justify-items-center gap-1 text-xs">
            <ImageIcon aria-hidden size={20} strokeWidth={1.5} />
            Sin logo
          </span>
        )}
      </div>
      {!url && urlRespaldo && (
        <p className="text-xs text-text-secondary">Sin versión oscura se usa la clara. Revisa que se lea sobre el fondo oscuro.</p>
      )}
      <input
        ref={entrada}
        id={id}
        type="file"
        accept={accept}
        className="sr-only"
        onChange={(e) => {
          const archivo = e.target.files?.[0]
          e.target.value = '' // permite volver a elegir el mismo archivo
          if (archivo) onElegir(archivo)
        }}
      />
      {url ? (
        <div className="flex flex-wrap items-center gap-x-4 gap-y-1">
          {nombre && (
            <span className="basis-full text-xs text-text-secondary tabular-nums">
              {nombre}
              {tamano && ` · ${tamano}`}
            </span>
          )}
          <button type="button" className="inline-flex min-h-control-touch items-center gap-1 text-sm font-medium text-text-link hover:text-text-link-hover hover:underline sm:min-h-control" onClick={() => entrada.current?.click()}>
            <Upload aria-hidden size={16} strokeWidth={1.5} />
            Cambiar
          </button>
          <button type="button" className="inline-flex min-h-control-touch items-center gap-1 text-sm font-medium text-action-danger hover:underline sm:min-h-control" onClick={onQuitar}>
            <Trash2 aria-hidden size={16} strokeWidth={1.5} />
            Quitar
          </button>
        </div>
      ) : (
        <button type="button" className={`${clasesBoton('secundario')} w-fit`} onClick={() => entrada.current?.click()}>
          <Upload aria-hidden size={16} strokeWidth={1.5} />
          Subir logo
        </button>
      )}
    </div>
  )
}
