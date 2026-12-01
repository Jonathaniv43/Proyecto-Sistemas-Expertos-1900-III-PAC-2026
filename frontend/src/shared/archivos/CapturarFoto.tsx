import { SwitchCamera } from 'lucide-react'
import { useEffect, useRef, useState } from 'react'
import { Aviso } from '@/shared/components/ui/Aviso'
import { Boton } from '@/shared/components/ui/Boton'
import { CuerpoModal, Modal, PieModal } from '@/shared/components/ui/Modal'

type Facing = 'environment' | 'user'

interface Props {
  abierto: boolean
  onCerrar: () => void
  onCaptura: (archivo: File) => void
}

/**
 * Pide la cámara del dispositivo (getUserMedia) y toma una foto. No abre el selector de archivos.
 * Por defecto usa la trasera; en móvil se puede cambiar a la frontal.
 */
export function CapturarFoto({ abierto, onCerrar, onCaptura }: Props) {
  const video = useRef<HTMLVideoElement>(null)
  const streamRef = useRef<MediaStream | null>(null)
  const [error, setError] = useState<string>()
  const [listo, setListo] = useState(false)
  const [facing, setFacing] = useState<Facing>('environment')

  const cerrar = () => {
    setFacing('environment')
    onCerrar()
  }

  useEffect(() => {
    if (!abierto) return

    let cancelado = false

    const detenerStream = () => {
      const stream = streamRef.current
      streamRef.current = null
      if (stream) for (const pista of stream.getTracks()) pista.stop()
    }

    const iniciarStream = async (modo: Facing) => {
      setError(undefined)
      setListo(false)
      if (!navigator.mediaDevices?.getUserMedia) {
        setError('Este navegador no permite usar la cámara. Prueba en Chrome o Edge, o con HTTPS.')
        return
      }
      try {
        const stream = await navigator.mediaDevices.getUserMedia({
          video: { facingMode: { ideal: modo } },
          audio: false,
        })
        if (cancelado) {
          for (const pista of stream.getTracks()) pista.stop()
          return
        }
        detenerStream()
        streamRef.current = stream
        const nodo = video.current
        if (nodo) {
          nodo.srcObject = stream
          await nodo.play()
        }
        if (!cancelado) setListo(true)
      } catch (causa) {
        if (cancelado) return
        const nombre = causa instanceof DOMException ? causa.name : ''
        setError(
          nombre === 'NotAllowedError' || nombre === 'PermissionDeniedError'
            ? 'Hay que permitir el uso de la cámara en el navegador para tomar la foto.'
            : 'No se pudo abrir la cámara. Revisa que haya una conectada y que nadie más la esté usando.',
        )
      }
    }

    void iniciarStream(facing)

    return () => {
      cancelado = true
      detenerStream()
    }
  }, [abierto, facing])

  const capturar = () => {
    const nodo = video.current
    if (!nodo || !nodo.videoWidth) return
    const canvas = document.createElement('canvas')
    canvas.width = nodo.videoWidth
    canvas.height = nodo.videoHeight
    canvas.getContext('2d')?.drawImage(nodo, 0, 0)
    canvas.toBlob(
      (blob) => {
        if (!blob) return
        const archivo = new File([blob], `foto-${Date.now()}.jpg`, { type: 'image/jpeg' })
        onCaptura(archivo)
        cerrar()
      },
      'image/jpeg',
      0.92,
    )
  }

  const cambiarCamara = () => {
    setFacing((actual) => (actual === 'environment' ? 'user' : 'environment'))
  }

  const etiquetaCambio = facing === 'environment' ? 'Cámara frontal' : 'Cámara trasera'
  const ariaCambio =
    facing === 'environment' ? 'Usar cámara frontal' : 'Usar cámara trasera'

  return (
    <Modal abierto={abierto} titulo="Tomar foto" onCerrar={cerrar}>
      <CuerpoModal>
        {error ? (
          <Aviso tipo="error">{error}</Aviso>
        ) : (
          <div className="grid gap-2">
            <div className="flex justify-end">
              <Boton
                variante="secundario"
                disabled={!listo}
                onClick={cambiarCamara}
                aria-label={ariaCambio}
              >
                <SwitchCamera aria-hidden size={16} strokeWidth={1.5} />
                {etiquetaCambio}
              </Boton>
            </div>
            <video
              ref={video}
              playsInline
              muted
              className="w-full rounded-md bg-bg-subtle"
              aria-label="Vista de la cámara"
            />
          </div>
        )}
      </CuerpoModal>
      <PieModal>
        <Boton variante="secundario" onClick={cerrar}>
          Cancelar
        </Boton>
        <Boton disabled={!listo || Boolean(error)} onClick={capturar}>
          Capturar
        </Boton>
      </PieModal>
    </Modal>
  )
}
