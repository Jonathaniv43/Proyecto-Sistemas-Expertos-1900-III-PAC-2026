import { useEffect, useRef, useState } from 'react'
import { Aviso } from '@/shared/components/ui/Aviso'
import { Boton } from '@/shared/components/ui/Boton'
import { CuerpoModal, Modal, PieModal } from '@/shared/components/ui/Modal'

interface Props {
  abierto: boolean
  onCerrar: () => void
  onCaptura: (archivo: File) => void
}

/**
 * Pide la cámara del dispositivo (getUserMedia) y toma una foto. No abre el selector de archivos.
 */
export function CapturarFoto({ abierto, onCerrar, onCaptura }: Props) {
  const video = useRef<HTMLVideoElement>(null)
  const streamRef = useRef<MediaStream | null>(null)
  const [error, setError] = useState<string>()
  const [listo, setListo] = useState(false)

  useEffect(() => {
    if (!abierto) return

    let cancelado = false

    const abrir = async () => {
      setError(undefined)
      setListo(false)
      if (!navigator.mediaDevices?.getUserMedia) {
        setError('Este navegador no permite usar la cámara. Prueba en Chrome o Edge, o con HTTPS.')
        return
      }
      try {
        const stream = await navigator.mediaDevices.getUserMedia({
          video: { facingMode: { ideal: 'environment' } },
          audio: false,
        })
        if (cancelado) {
          for (const pista of stream.getTracks()) pista.stop()
          return
        }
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

    void abrir()

    return () => {
      cancelado = true
      const stream = streamRef.current
      streamRef.current = null
      if (stream) for (const pista of stream.getTracks()) pista.stop()
    }
  }, [abierto])

  const capturar = () => {
    const nodo = video.current
    if (!nodo || !nodo.videoWidth) return
    const canvas = document.createElement('canvas')
    canvas.width = nodo.videoWidth
    canvas.height = nodo.videoHeight
    canvas.getContext('2d')?.drawImage(nodo, 0, 0)
    canvas.toBlob((blob) => {
      if (!blob) return
      const archivo = new File([blob], `foto-${Date.now()}.jpg`, { type: 'image/jpeg' })
      onCaptura(archivo)
      onCerrar()
    }, 'image/jpeg', 0.92)
  }

  return (
    <Modal abierto={abierto} titulo="Tomar foto" onCerrar={onCerrar}>
      <CuerpoModal>
        {error ? (
          <Aviso tipo="error">{error}</Aviso>
        ) : (
          <video
            ref={video}
            playsInline
            muted
            className="w-full rounded-md bg-bg-subtle"
            aria-label="Vista de la cámara"
          />
        )}
      </CuerpoModal>
      <PieModal>
        <Boton variante="secundario" onClick={onCerrar}>
          Cancelar
        </Boton>
        <Boton disabled={!listo || Boolean(error)} onClick={capturar}>
          Capturar
        </Boton>
      </PieModal>
    </Modal>
  )
}
