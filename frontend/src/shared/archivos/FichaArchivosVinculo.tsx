import { Image } from 'lucide-react'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { extraerError } from '@/shared/api/errores'
import { Aviso } from '@/shared/components/ui/Aviso'
import { usePeticion } from '@/shared/hooks/usePeticion'
import { listarArchivos, subirArchivo, urlDescarga } from './api'
import { BarraProgreso } from './BarraProgreso'
import { FilaArchivo } from './FilaArchivo'
import { SubirArchivo } from './SubirArchivo'
import type { TipoPermitido } from './types'

const FOTO = 'fotografia'
const DNI = 'documento_identidad'

function iniciales(nombre: string) {
  return nombre
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((p) => p[0]?.toUpperCase() ?? '')
    .join('')
}

interface Props {
  vinculoId: string
  nombre: string
}

export function FichaArchivosVinculo({ vinculoId, nombre }: Props) {
  const ruta = `/vinculos/${vinculoId}/archivos`
  const peticion = usePeticion(listarArchivos)
  const [progreso, setProgreso] = useState<number>()
  const [error, setError] = useState<string>()
  const [urlFoto, setUrlFoto] = useState<{ id: string; url: string }>()
  const { ejecutar } = peticion
  const cargar = useCallback(() => void ejecutar(ruta), [ejecutar, ruta])
  useEffect(cargar, [cargar])

  const lista = peticion.datos
  const foto = lista?.archivos.find((a) => a.codigoTipoArchivo === FOTO && a.activo)
  const dni = lista?.archivos.filter((a) => a.codigoTipoArchivo === DNI && a.activo) ?? []
  const tipoFoto = lista?.tiposPermitidos.find((t) => t.codigo === FOTO)
  const tipoDni = lista?.tiposPermitidos.find((t) => t.codigo === DNI)
  const tiposFoto: TipoPermitido[] = useMemo(() => (tipoFoto ? [tipoFoto] : []), [tipoFoto])
  const tiposDni: TipoPermitido[] = useMemo(() => (tipoDni ? [tipoDni] : []), [tipoDni])
  const srcFoto = foto && urlFoto?.id === foto.id ? urlFoto.url : undefined

  const fotoId = foto?.id
  useEffect(() => {
    if (!fotoId) return
    let viva = true
    void urlDescarga(fotoId)
      .then((r) => {
        if (viva) setUrlFoto({ id: fotoId, url: r.url })
      })
      .catch(() => {
        /* el avatar muestra iniciales */
      })
    return () => {
      viva = false
    }
  }, [fotoId])

  const subir = async (archivo: File, codigo: string) => {
    setError(undefined)
    setProgreso(0)
    try {
      const subido = await subirArchivo(ruta, archivo, codigo, setProgreso)
      if (codigo === FOTO && archivo.type.startsWith('image/')) {
        setUrlFoto({ id: subido.id, url: URL.createObjectURL(archivo) })
      }
      await ejecutar(ruta)
    } catch (causa) {
      setError(extraerError(causa).mensaje)
    } finally {
      setProgreso(undefined)
    }
  }

  return (
    <div className="grid gap-6">
      <section className="grid gap-3">
        <h2 className="text-md font-semibold">Fotografía</h2>
        <div className="flex flex-wrap items-center gap-4">
          <div
            className="flex h-16 w-16 items-center justify-center overflow-hidden rounded-full bg-bg-subtle text-md font-semibold text-text-secondary"
            aria-hidden
          >
            {srcFoto ? (
              <img src={srcFoto} alt="" className="h-full w-full object-cover" />
            ) : iniciales(nombre) || <Image size={16} strokeWidth={1.5} />}
          </div>
        </div>
        {lista?.puedeSubir && tiposFoto.length > 0 && (
          <SubirArchivo
            tipos={tiposFoto}
            etiquetaAdjuntar="Cambiar foto"
            disabled={progreso !== undefined}
            onListo={subir}
          />
        )}
      </section>

      <section className="grid gap-3">
        <h2 className="text-md font-semibold">Documento de identidad</h2>
        {lista?.puedeSubir && tiposDni.length > 0 && (
          <SubirArchivo tipos={tiposDni} disabled={progreso !== undefined} onListo={subir} />
        )}
        {progreso !== undefined && <BarraProgreso porcentaje={progreso} />}
        {error && <Aviso tipo="error">{error}</Aviso>}
        {dni.length === 0 ? (
          <p className="text-text-secondary">Todavía no hay documento de identidad.</p>
        ) : (
          <ul className="grid gap-2">
            {dni.map((a) => (
              <FilaArchivo key={a.id} archivo={a} onQuitado={cargar} />
            ))}
          </ul>
        )}
      </section>
    </div>
  )
}
