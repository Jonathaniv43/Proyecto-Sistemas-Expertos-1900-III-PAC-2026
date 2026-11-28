import { FileText, Printer, TriangleAlert } from 'lucide-react'
import { useCallback, useEffect } from 'react'
import { Link } from 'react-router-dom'
import { ContenidoDocumento } from '@/shared/documentos'
import { Boton } from '@/shared/components/ui/Boton'
import { clasesBoton } from '@/shared/components/ui/clases'
import { Volver } from '@/shared/components/ui/Volver'
import { useCargaVisible } from '@/shared/hooks/useCargaVisible'
import { usePeticion } from '@/shared/hooks/usePeticion'
import { obtenerImpresionVigentes } from '../api/documentos'
import { fecha, NOMBRE_TIPO } from '../etiquetas'
import type { DocumentoVigente } from '../types/documentos'

const fechaHoraHonduras = (iso: string) =>
  new Date(iso).toLocaleString('es-HN', {
    timeZone: 'America/Tegucigalpa',
    day: 'numeric',
    month: 'short',
    year: 'numeric',
    hour: 'numeric',
    minute: '2-digit',
  })

const lineaVersion = (d: DocumentoVigente) =>
  `${NOMBRE_TIPO[d.tipoDocumento]} · versión ${d.numeroVersion} · vigente desde el ${fecha(d.vigenteDesde)} · aprobada por ${d.aprobadaPorNombre}`

/**
 * HU-076: las políticas y los procedimientos vigentes en un solo documento, con una portada (empresa, fecha de
 * generación y lista de documentos) y cada documento en una página nueva. "Imprimir / Guardar PDF" abre la impresión
 * del navegador (16-arquitectura §9); Norvia no guarda nada (RN-52). Sin vigentes, lo avisa y no ofrece imprimir.
 */
export function ImprimirVigentesPage() {
  const peticion = usePeticion(obtenerImpresionVigentes)
  const cargandoVisible = useCargaVisible(peticion.cargando && !peticion.datos)
  const { ejecutar } = peticion
  const cargar = useCallback(() => void ejecutar(), [ejecutar])
  useEffect(cargar, [cargar])

  const datos = peticion.datos

  // El título de la pestaña es el nombre que el navegador propone para el PDF.
  useEffect(() => {
    if (!datos) return
    const original = document.title
    const antes = () => (document.title = `Políticas y procedimientos vigentes — ${datos.empresa.razonSocial}`)
    const despues = () => (document.title = original)
    window.addEventListener('beforeprint', antes)
    window.addEventListener('afterprint', despues)
    return () => {
      window.removeEventListener('beforeprint', antes)
      window.removeEventListener('afterprint', despues)
      document.title = original
    }
  }, [datos])

  return (
    <div className="grid w-full max-w-layout-narrow gap-6">
      <Volver a="/documentos" texto="Volver a documentos" titulo="Imprimir las vigentes" />

      {peticion.error && !datos ? (
        <section className="flex flex-col items-center gap-4 rounded-lg border border-border-default bg-bg-surface px-4 py-16 text-center">
          <TriangleAlert aria-hidden size={32} strokeWidth={1.5} className="text-error-icon" />
          <h1 className="text-md font-semibold">No se pudieron cargar los documentos vigentes</h1>
          <p className="text-text-secondary">{peticion.error.mensaje}</p>
          <Boton variante="secundario" onClick={cargar}>
            Reintentar
          </Boton>
        </section>
      ) : !datos ? (
        <div aria-busy="true" aria-label="Preparando los documentos vigentes" className="grid gap-3">
          {cargandoVisible &&
            [0, 1, 2].map((i) => <div key={i} className="h-table-row animate-pulse rounded-sm bg-bg-subtle motion-reduce:animate-none" />)}
        </div>
      ) : datos.documentos.length === 0 ? (
        <section className="flex flex-col items-center gap-4 rounded-lg border border-border-default bg-bg-surface px-4 py-16 text-center">
          <FileText aria-hidden size={32} strokeWidth={1.5} className="text-text-tertiary" />
          <div className="grid gap-2">
            <h1 className="text-md font-semibold">No hay documentos vigentes para imprimir</h1>
            <p className="max-w-layout-narrow text-text-secondary">
              Cuando se apruebe una política o un procedimiento, podrás imprimirlos todos juntos desde aquí.
            </p>
          </div>
          <Link to="/documentos" className={clasesBoton('secundario')}>
            Ver documentos
          </Link>
        </section>
      ) : (
        <div className="vigentes-imprimibles grid gap-6">
          <div className="no-imprimir flex flex-wrap items-center justify-between gap-4">
            <p className="text-sm text-text-secondary">
              El diálogo de impresión permite imprimir o guardar como PDF. Cada documento empieza en una página nueva.
            </p>
            <Boton variante="primario" onClick={() => window.print()}>
              <Printer aria-hidden size={16} strokeWidth={1.5} />
              Imprimir / Guardar PDF
            </Boton>
          </div>

          <section aria-labelledby="portada-titulo" className="pagina-impresion grid gap-6 rounded-lg border border-border-default bg-bg-surface p-4 sm:p-6">
            <div className="grid gap-1">
              <h1 id="portada-titulo" className="text-xl font-semibold">
                Políticas y procedimientos vigentes
              </h1>
              <p className="text-sm text-text-secondary">
                Generado el <span className="tabular-nums">{fechaHoraHonduras(datos.generadoEn)}</span> (hora de Honduras)
              </p>
            </div>
            <dl className="grid gap-x-8 gap-y-2 text-sm sm:grid-cols-2">
              <div>
                <dt className="text-xs text-text-secondary">Empresa</dt>
                <dd className="font-medium text-text-primary">{datos.empresa.razonSocial}</dd>
              </div>
              <div>
                <dt className="text-xs text-text-secondary">RTN</dt>
                <dd className="font-medium tabular-nums text-text-primary">{datos.empresa.rtn}</dd>
              </div>
              <div className="sm:col-span-2">
                <dt className="text-xs text-text-secondary">Dirección</dt>
                <dd className={datos.empresa.direccion ? 'text-text-primary' : 'text-text-secondary'}>
                  {datos.empresa.direccion ?? 'No registrada'}
                </dd>
              </div>
            </dl>
            <div className="grid gap-2">
              <h2 className="text-md font-semibold">
                {datos.documentos.length === 1 ? 'Documento incluido' : `${datos.documentos.length} documentos incluidos`}
              </h2>
              <ol className="list-decimal space-y-2 pl-6">
                {datos.documentos.map((d) => (
                  <li key={d.id} className="pl-1">
                    <span className="font-medium text-text-primary">{d.titulo}</span>
                    <span className="block text-xs text-text-secondary">{lineaVersion(d)}</span>
                  </li>
                ))}
              </ol>
            </div>
          </section>

          {datos.documentos.map((d) => (
            <article
              key={d.id}
              aria-labelledby={`doc-${d.id}`}
              className="pagina-impresion grid gap-6 rounded-lg border border-border-default bg-bg-surface p-4 sm:p-6"
            >
              <header className="grid gap-2">
                <h2 id={`doc-${d.id}`} className="text-xl font-semibold wrap-break-word">
                  {d.titulo}
                </h2>
                <p className="text-sm text-text-secondary">{lineaVersion(d)}</p>
              </header>
              <ContenidoDocumento contenido={d.contenido} />
            </article>
          ))}
        </div>
      )}
    </div>
  )
}
