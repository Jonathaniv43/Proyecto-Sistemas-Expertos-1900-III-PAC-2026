import { Camera, Paperclip, Upload } from 'lucide-react'
import { useId, useRef, useState, type DragEvent } from 'react'
import { Aviso } from '@/shared/components/ui/Aviso'
import { Boton } from '@/shared/components/ui/Boton'
import { Insignia } from '@/shared/components/ui/Insignia'
import { CapturarFoto } from './CapturarFoto'
import { comprimirImagen } from './comprimirImagen'
import { esquemaArchivo } from './esquema'
import { acceptDe, admiteFoto, etiquetaMime, tipoParaArchivo } from './formatos'
import type { TipoPermitido } from './types'

interface Props {
  tipos: TipoPermitido[]
  disabled?: boolean
  etiquetaAdjuntar?: string
  onListo: (archivo: File, codigoTipo: string) => void | Promise<void>
}

export function SubirArchivo({ tipos, disabled, etiquetaAdjuntar = 'Adjuntar archivo', onListo }: Props) {
  const id = useId()
  const archivoRef = useRef<HTMLInputElement>(null)
  const [error, setError] = useState<string>()
  const [soltando, setSoltando] = useState(false)
  const [ocupado, setOcupado] = useState(false)
  const [camara, setCamara] = useState(false)
  const accept = acceptDe(tipos)
  const foto = admiteFoto(tipos)
  const formatos = [...new Set(tipos.flatMap((t) => t.formatos.map(etiquetaMime)))]
  const maxMb = Math.max(...tipos.map((t) => t.tamanoMaximoMb))

  const recibir = async (lista: FileList | File[]) => {
    const crudo = lista[0]
    if (!crudo) return
    setError(undefined)
    setOcupado(true)
    try {
      const comprimido = await comprimirImagen(crudo)
      const validado = esquemaArchivo(tipos).safeParse(comprimido)
      if (!validado.success) {
        setError(validado.error.issues[0]?.message ?? 'Archivo no válido.')
        return
      }
      const tipo = tipoParaArchivo(comprimido, tipos)
      if (!tipo) return
      await onListo(comprimido, tipo.codigo)
    } finally {
      setOcupado(false)
      if (archivoRef.current) archivoRef.current.value = ''
    }
  }

  const alSoltar = (e: DragEvent) => {
    e.preventDefault()
    setSoltando(false)
    if (!disabled && !ocupado) void recibir(e.dataTransfer.files)
  }

  return (
    <div className="grid gap-2">
      <div
        onDragOver={(e) => {
          e.preventDefault()
          if (!disabled) setSoltando(true)
        }}
        onDragLeave={() => setSoltando(false)}
        onDrop={alSoltar}
        className={`flex flex-wrap items-center gap-2 rounded-md border border-dashed px-3 py-2 ${
          soltando ? 'border-border-strong bg-bg-subtle' : 'border-border-default'
        }`}
      >
        <Boton variante="secundario" disabled={disabled || ocupado} onClick={() => archivoRef.current?.click()}>
          <Paperclip aria-hidden size={16} strokeWidth={1.5} />
          {etiquetaAdjuntar}
        </Boton>
        {foto && (
          <Boton variante="secundario" disabled={disabled || ocupado} onClick={() => setCamara(true)}>
            <Camera aria-hidden size={16} strokeWidth={1.5} />
            Tomar foto
          </Boton>
        )}
        <span className="ms-auto inline-flex items-center gap-1 text-text-tertiary" aria-hidden>
          <Upload size={16} strokeWidth={1.5} />
        </span>
        <span className="sr-only">También puedes soltar el archivo aquí.</span>
      </div>
      <p className="flex flex-wrap items-center justify-end gap-1 text-xs text-text-secondary">
        <span>Formatos aceptados</span>
        {formatos.map((f) => (
          <Insignia key={f} tipo="neutro">
            {f}
          </Insignia>
        ))}
        <span className="tabular-nums">hasta {maxMb} MB</span>
      </p>
      <input
        ref={archivoRef}
        id={id}
        type="file"
        className="sr-only"
        accept={accept}
        disabled={disabled || ocupado}
        onChange={(e) => e.target.files && void recibir(e.target.files)}
      />
      {foto && (
        <CapturarFoto
          abierto={camara}
          onCerrar={() => setCamara(false)}
          onCaptura={(archivo) => void recibir([archivo])}
        />
      )}
      {error && <Aviso tipo="error">{error}</Aviso>}
    </div>
  )
}
