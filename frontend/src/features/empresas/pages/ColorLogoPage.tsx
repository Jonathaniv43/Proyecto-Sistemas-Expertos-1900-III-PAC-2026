import { Clock, RotateCcw, TriangleAlert } from 'lucide-react'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { useWatch } from 'react-hook-form'
import { useNavigate } from 'react-router-dom'
import { extraerError } from '@/shared/api'
import { listarTiposArchivo } from '@/shared/archivos/api'
import { etiquetaMime } from '@/shared/archivos/formatos'
import { Aviso } from '@/shared/components/ui/Aviso'
import { Boton } from '@/shared/components/ui/Boton'
import { clasesControl } from '@/shared/components/ui/clases'
import { DialogoConfirmacion } from '@/shared/components/ui/DialogoConfirmacion'
import { MensajeCampo } from '@/shared/components/ui/MensajeCampo'
import { Volver } from '@/shared/components/ui/Volver'
import { useConfirmarSalida, useFormulario } from '@/shared/forms'
import { useCargaVisible } from '@/shared/hooks/useCargaVisible'
import { usePeticion } from '@/shared/hooks/usePeticion'
import {
  actualizarColorMarca,
  COLOR_NORVIA,
  coloresDeLogo,
  estadoMarca,
  normalizarHex,
  obtenerMarca,
  quitarLogo,
  restablecerMarca,
  subirLogo,
  type LogoEmpresa,
  type MarcaEmpresa,
  type TipoLogo,
} from '@/shared/marca'
import { useSesion } from '@/shared/sesion'
import { AvisosColor } from '../components/marca/AvisosColor'
import { EspacioLogo } from '../components/marca/EspacioLogo'
import { VistaPreviaMarca } from '../components/marca/VistaPreviaMarca'
import { COLOR_SEIS, colorMarcaEsquema } from '../schemas/colorMarca'

/** Mientras no llega el catálogo (D31): PNG, JPEG o WebP hasta 1 MB. */
const FORMATOS_LOGO = ['image/png', 'image/jpeg', 'image/webp']
const MAXIMO_MB_LOGO = 1
const VOLVER = '/empresa'

type LadoLogo = 'claro' | 'oscuro'
const TIPO: Record<LadoLogo, TipoLogo> = { claro: 'logo_claro', oscuro: 'logo_oscuro' }
const CAMPO: Record<LadoLogo, 'logoClaro' | 'logoOscuro'> = { claro: 'logoClaro', oscuro: 'logoOscuro' }

/** Logo en la pantalla: el guardado, o uno recién elegido que se sube al guardar. */
type LogoBorrador = { origen: 'guardado'; logo: LogoEmpresa } | { origen: 'nuevo'; archivo: File; url: string }
type Logos = Record<LadoLogo, LogoBorrador | null>

const logosDe = (m: MarcaEmpresa): Logos => ({
  claro: m.logoClaro && { origen: 'guardado', logo: m.logoClaro },
  oscuro: m.logoOscuro && { origen: 'guardado', logo: m.logoOscuro },
})
const urlDe = (l: LogoBorrador | null) => (l ? (l.origen === 'nuevo' ? l.url : l.logo.url) : null)
const tamanoTexto = (bytes: number) =>
  bytes >= 1024 * 1024 ? `${(bytes / 1048576).toFixed(1)} MB` : `${Math.max(1, Math.round(bytes / 1024))} KB`

type Resultado = { tipo: 'exito'; titulo: string } | { tipo: 'parcial'; titulo: string } | { tipo: 'error'; titulo: string; texto: string }

/**
 * HU-121: Color y logo de la empresa (design-system.md § Pantalla de configuración). Solo el Administrador de empresa.
 * Orden: logo → color → "Así se verá Norvia" → Guardar. Un solo "Guardar cambios" manda el color, sube los logos
 * nuevos y quita los quitados (18 § HU-121). Mientras se edita solo cambia la vista previa.
 */
export function ColorLogoPage() {
  const marca = usePeticion(obtenerMarca)
  const tipos = usePeticion((signal: AbortSignal) => listarTiposArchivo(signal, 'empresa'))
  const cargandoVisible = useCargaVisible(marca.cargando)
  const [guardada, setGuardada] = useState<MarcaEmpresa>()

  const { ejecutar: cargarMarca } = marca
  const { ejecutar: cargarTipos } = tipos
  const cargar = useCallback(() => {
    void cargarMarca().then((m) => m && setGuardada(m))
    void cargarTipos()
  }, [cargarMarca, cargarTipos])
  useEffect(cargar, [cargar])

  const tipoLogo = tipos.datos?.find((t) => t.codigo === 'logo_claro')
  const formatos = tipoLogo?.formatos ?? FORMATOS_LOGO
  const maximoMb = tipoLogo?.tamanoMaximoMb ?? MAXIMO_MB_LOGO

  return (
    <div className="grid w-full max-w-layout-narrow gap-6">
      <Volver a={VOLVER} texto="Volver al perfil de la empresa" titulo="Color y logo" />
      <header className="grid gap-2">
        <h1 className="text-xl font-semibold">Color y logo</h1>
        <p className="text-text-secondary">
          Sube tu logo, elige tu color y revisa cómo se ve antes de guardar. Los avisos y los colores de riesgo no cambian.
        </p>
      </header>

      {marca.error && !guardada ? (
        <section className="flex flex-col items-center gap-4 rounded-lg border border-border-default bg-bg-surface px-4 py-16 text-center">
          <TriangleAlert aria-hidden size={32} strokeWidth={1.5} className="text-error-icon" />
          <h2 className="text-md font-semibold">No se pudo cargar el color y el logo</h2>
          <p className="text-text-secondary">Revisa tu conexión e inténtalo de nuevo.</p>
          <Boton variante="secundario" onClick={cargar}>
            Reintentar
          </Boton>
        </section>
      ) : !guardada ? (
        <div aria-busy="true" aria-label="Cargando el color y el logo" className="grid gap-6">
          {cargandoVisible &&
            // Con la forma de los tres bloques: logo, color y vista previa.
            [3, 2, 4].map((filas, i) => (
              <div key={i} className="grid gap-3">
                {Array.from({ length: filas }, (_, j) => (
                  <div key={j} className="h-16 animate-pulse rounded-sm bg-bg-subtle motion-reduce:animate-none" />
                ))}
              </div>
            ))}
        </div>
      ) : (
        <Formulario guardada={guardada} onGuardada={setGuardada} formatos={formatos} maximoMb={maximoMb} />
      )}
    </div>
  )
}

function Formulario({
  guardada,
  onGuardada,
  formatos,
  maximoMb,
}: {
  guardada: MarcaEmpresa
  onGuardada: (m: MarcaEmpresa) => void
  formatos: string[]
  maximoMb: number
}) {
  const navigate = useNavigate()
  const sesion = useSesion()
  const empresa = (sesion.estado === 'activa' && sesion.usuario.empresa?.razonSocial) || 'Tu empresa'

  const { register, setValue, reset, control, formState } = useFormulario(colorMarcaEsquema, {
    defaultValues: { colorMarca: guardada.colorMarca ?? '' },
  })
  const escrito = useWatch({ control, name: 'colorMarca' }) ?? ''
  const colorValido = COLOR_SEIS.test(escrito.trim()) ? normalizarHex(escrito) : null
  // Con un código a medio escribir, la vista previa sigue con el último guardado.
  const colorVista = escrito.trim() === '' ? guardada.colorMarca : (colorValido ?? guardada.colorMarca)

  const [logos, setLogos] = useState<Logos>(() => logosDe(guardada))
  const [verOscuro, setVerOscuro] = useState(false)
  const [errorLogo, setErrorLogo] = useState<string>()
  const [resultado, setResultado] = useState<Resultado>()
  const [guardando, setGuardando] = useState(false)
  const [restablecer, setRestablecer] = useState<'cerrado' | 'abierto' | 'enviando'>('cerrado')
  // Colores sugeridos del logo claro, junto con la URL de la que salieron: si cambia el logo, quedan sin calcular.
  const [colores, setColores] = useState<{ url: string; colores: string[] | null }>()

  // URLs locales de los logos recién elegidos: se liberan al cambiar o salir.
  useEffect(() => {
    const locales = [logos.claro, logos.oscuro].flatMap((l) => (l?.origen === 'nuevo' ? [l.url] : []))
    return () => locales.forEach((u) => URL.revokeObjectURL(u))
  }, [logos])

  const urlClaro = urlDe(logos.claro)
  useEffect(() => {
    // Solo un logo recién elegido (URL local) se puede leer; el guardado conserva lo que se calculó antes.
    if (!urlClaro?.startsWith('blob:')) return
    let vigente = true
    void coloresDeLogo(urlClaro).then((c) => vigente && setColores({ url: urlClaro, colores: c }))
    return () => {
      vigente = false
    }
  }, [urlClaro])
  const sugeridos =
    colores && colores.url === urlClaro ? colores.colores : urlClaro?.startsWith('blob:') ? undefined : null

  const cambioColor = colorValido !== null && colorValido !== guardada.colorMarca
  const cambioLogo = (lado: LadoLogo) => {
    const l = logos[lado]
    return l?.origen === 'nuevo' || (l === null && guardada[CAMPO[lado]] !== null)
  }
  const hayCambios = cambioColor || cambioLogo('claro') || cambioLogo('oscuro')
  const salida = useConfirmarSalida(hayCambios && !guardando)

  const limpiarResultado = () => setResultado(undefined)

  const elegirLogo = (lado: LadoLogo, archivo: File) => {
    limpiarResultado()
    if (!formatos.includes(archivo.type) || archivo.size > maximoMb * 1024 * 1024) {
      setErrorLogo(archivo.name)
      return
    }
    setErrorLogo(undefined)
    setLogos((l) => ({ ...l, [lado]: { origen: 'nuevo', archivo, url: URL.createObjectURL(archivo) } }))
  }
  const quitar = (lado: LadoLogo) => {
    limpiarResultado()
    setLogos((l) => ({ ...l, [lado]: null }))
    if (lado === 'oscuro') setVerOscuro(false)
  }
  const elegirColor = (hex: string) => {
    limpiarResultado()
    setValue('colorMarca', hex, { shouldDirty: true, shouldValidate: true })
  }

  const aplicar = (m: MarcaEmpresa) => {
    onGuardada(m)
    estadoMarca.establecer(m) // la app de quien configura cambia en el acto
  }

  async function guardar() {
    if (!hayCambios || formState.errors.colorMarca) return
    setGuardando(true)
    limpiarResultado()
    let actual = guardada
    let colorGuardado = false
    try {
      if (cambioColor && colorValido) {
        actual = await actualizarColorMarca(colorValido)
        colorGuardado = true
        reset({ colorMarca: actual.colorMarca ?? '' })
      }
      for (const lado of ['claro', 'oscuro'] as const) {
        const l = logos[lado]
        if (l?.origen === 'nuevo') actual = await subirLogo(TIPO[lado], l.archivo)
        else if (l === null && actual[CAMPO[lado]]) actual = await quitarLogo(TIPO[lado])
        else continue
        const nuevo = actual[CAMPO[lado]]
        setLogos((previo) => ({ ...previo, [lado]: nuevo && { origen: 'guardado', logo: nuevo } }))
        // Los colores ya calculados con el archivo local siguen valiendo para el logo guardado.
        if (lado === 'claro' && nuevo && l?.origen === 'nuevo')
          setColores((c) => (c?.url === l.url ? { url: nuevo.url, colores: c.colores } : c))
      }
      aplicar(actual)
      setResultado({ tipo: 'exito', titulo: 'Guardamos el color y el logo' })
    } catch (causa) {
      if (actual !== guardada) aplicar(actual)
      const error = extraerError(causa)
      if (colorGuardado) setResultado({ tipo: 'parcial', titulo: 'Guardamos el color, pero no el logo' })
      else setResultado({ tipo: 'error', titulo: 'No se pudieron guardar los cambios', texto: error.mensaje })
    } finally {
      setGuardando(false)
    }
  }

  async function confirmarRestablecer() {
    setRestablecer('enviando')
    try {
      const m = await restablecerMarca()
      aplicar(m)
      reset({ colorMarca: '' })
      setLogos(logosDe(m))
      setVerOscuro(false)
      setResultado({ tipo: 'exito', titulo: 'Volviste al tema de Norvia' })
    } catch (causa) {
      setResultado({ tipo: 'error', titulo: 'No se pudo volver al tema de Norvia', texto: extraerError(causa).mensaje })
    } finally {
      setRestablecer('cerrado')
    }
  }

  const accept = formatos.join(',')
  const chipsFormatos = useMemo(() => [...new Set(formatos.map(etiquetaMime))], [formatos])
  const personalizada = guardada.colorMarca !== null || guardada.logoClaro !== null || guardada.logoOscuro !== null
  const errorColor = formState.errors.colorMarca?.message
  const registroColor = register('colorMarca', { onChange: limpiarResultado })
  const valorMuestra = colorValido ?? guardada.colorMarca ?? COLOR_NORVIA
  const logoInfo = (lado: LadoLogo) => {
    const l = logos[lado]
    if (!l) return {}
    return l.origen === 'nuevo'
      ? { nombre: l.archivo.name, tamano: tamanoTexto(l.archivo.size) }
      : { nombre: l.logo.nombreOriginal, tamano: tamanoTexto(l.logo.tamanoBytes) }
  }

  return (
    <form
      noValidate
      className="grid gap-6"
      onSubmit={(e) => {
        e.preventDefault()
        void guardar()
      }}
    >
      <div role="status" className="contents">
        {resultado?.tipo === 'exito' && (
          <Aviso tipo="exito" titulo={resultado.titulo}>
            Las demás personas los verán la próxima vez que abran Norvia.
          </Aviso>
        )}
        {resultado?.tipo === 'parcial' && (
          <Aviso tipo="error" titulo={resultado.titulo}>
            <span className="grid justify-items-start gap-2">
              Revisa tu conexión y vuelve a intentarlo.
              <Boton type="submit" variante="secundario" cargando={guardando} textoCargando="Guardando…">
                Reintentar
              </Boton>
            </span>
          </Aviso>
        )}
        {resultado?.tipo === 'error' && (
          <Aviso tipo="error" titulo={resultado.titulo}>
            {resultado.texto}
          </Aviso>
        )}
      </div>

      <section className="grid gap-4 rounded-lg border border-border-default bg-bg-surface p-4 sm:p-6" aria-labelledby="titulo-logo">
        <div className="grid gap-1">
          <h2 id="titulo-logo" className="text-md font-semibold">
            Logo
          </h2>
          <p className="text-text-secondary">
            Aparece arriba del menú, junto al nombre de la empresa. Mejor horizontal, con fondo transparente y al menos 320
            px de ancho: se muestra a 32 px de alto.
          </p>
        </div>
        <EspacioLogo
          titulo="Para fondo claro"
          fondo="claro"
          url={urlClaro}
          {...logoInfo('claro')}
          accept={accept}
          onElegir={(a) => elegirLogo('claro', a)}
          onQuitar={() => quitar('claro')}
        />
        {logos.oscuro || verOscuro ? (
          <EspacioLogo
            titulo="Para fondo oscuro"
            opcional
            fondo="oscuro"
            url={urlDe(logos.oscuro)}
            urlRespaldo={urlClaro}
            {...logoInfo('oscuro')}
            accept={accept}
            onElegir={(a) => elegirLogo('oscuro', a)}
            onQuitar={() => quitar('oscuro')}
          />
        ) : (
          urlClaro && (
            <div className="grid justify-items-start gap-1">
              <button
                type="button"
                className="inline-flex min-h-control-touch items-center text-sm font-medium text-text-link hover:text-text-link-hover hover:underline sm:min-h-control"
                onClick={() => setVerOscuro(true)}
              >
                Agregar una versión para fondo oscuro
              </button>
              <p className="text-xs text-text-secondary">Solo si tu logo no se lee sobre fondo oscuro. Si no la agregas, se usa la misma.</p>
            </div>
          )
        )}
        {errorLogo && (
          <Aviso tipo="error" titulo={`No se pudo usar «${errorLogo}»`}>
            Sube una imagen {chipsFormatos.join(', ')} de hasta {maximoMb} MB.
          </Aviso>
        )}
        <div className="flex flex-wrap items-center justify-end gap-2">
          <span className="text-xs text-text-secondary">Formatos aceptados</span>
          {chipsFormatos.map((f) => (
            <span key={f} className="insignia border-border-default bg-bg-subtle text-text-primary">
              {f}
            </span>
          ))}
          <span className="text-xs text-text-secondary tabular-nums">hasta {maximoMb} MB</span>
        </div>
      </section>

      <section className="grid gap-4 rounded-lg border border-border-default bg-bg-surface p-4 sm:p-6" aria-labelledby="titulo-color">
        <div className="grid gap-1">
          <h2 id="titulo-color" className="text-md font-semibold">
            Color de marca
          </h2>
          <p className="text-text-secondary">Se usa en botones, enlaces, menú y selección. Elige uno solo.</p>
        </div>

        <ColoresDelLogo sugeridos={urlClaro ? sugeridos : 'sin_logo'} elegido={colorValido} onElegir={elegirColor} />

        <div className="grid gap-2">
          <label htmlFor="color-marca" className="text-sm font-medium">
            {Array.isArray(sugeridos) && sugeridos.length > 0 && urlClaro ? 'Otro color' : 'Color'}
          </label>
          <div className="flex flex-wrap items-center gap-3">
            <span
              className="muestra-campo-color relative size-control-touch flex-none overflow-hidden rounded-md border border-border-strong"
              style={{ background: valorMuestra }}
            >
              <input
                type="color"
                aria-label="Elegir el color en una paleta"
                className="absolute inset-0 size-full cursor-pointer opacity-0"
                value={valorMuestra.toLowerCase()}
                onChange={(e) => elegirColor(e.target.value.toUpperCase())}
              />
            </span>
            <input
              id="color-marca"
              {...registroColor}
              placeholder={COLOR_NORVIA}
              autoComplete="off"
              spellCheck={false}
              maxLength={7}
              aria-invalid={errorColor ? true : undefined}
              aria-describedby="color-marca-mensaje"
              size={9}
              // Sin el ancho completo del control: el código va en la misma fila que la muestra.
              className={`${clasesControl(!!errorColor).replace('w-full', 'w-auto')} uppercase tabular-nums`}
            />
          </div>
          <MensajeCampo id="color-marca-mensaje" error={errorColor} ayuda="Código de 6 caracteres, como #0F766E" />
        </div>

        <div aria-live="polite">
          <AvisosColor color={escrito.trim() === '' ? guardada.colorMarca : colorValido} />
        </div>
      </section>

      <VistaPreviaMarca color={colorVista} logoClaro={urlClaro} logoOscuro={urlDe(logos.oscuro)} empresa={empresa} />

      <div className="flex flex-col-reverse gap-4 sm:flex-row sm:items-center sm:justify-end">
        <span className="inline-flex items-center gap-1 text-xs text-text-secondary sm:mr-auto">
          <Clock aria-hidden size={16} strokeWidth={1.5} />
          Las demás personas lo verán la próxima vez que abran Norvia.
        </span>
        <button
          type="button"
          className="inline-flex min-h-control-touch items-center justify-center text-sm font-medium text-text-link hover:text-text-link-hover hover:underline sm:min-h-control"
          onClick={() => navigate(VOLVER)}
        >
          Cancelar
        </button>
        <Boton type="submit" disabled={!hayCambios || !!errorColor} cargando={guardando} textoCargando="Guardando…">
          Guardar cambios
        </Boton>
      </div>

      {personalizada && (
        <section className="flex flex-wrap items-center justify-between gap-4 border-t border-border-default pt-6" aria-labelledby="titulo-tema">
          <div className="grid min-w-0 flex-1 gap-1">
            <h2 id="titulo-tema" className="text-sm font-medium">
              Tema de Norvia
            </h2>
            <p className="text-xs text-text-secondary">Quita el color y los logos. Todas las personas verán Norvia con su violeta.</p>
          </div>
          <Boton type="button" variante="secundario" onClick={() => setRestablecer('abierto')}>
            <RotateCcw aria-hidden size={16} strokeWidth={1.5} />
            Volver al tema de Norvia
          </Boton>
        </section>
      )}

      <DialogoConfirmacion
        abierto={restablecer !== 'cerrado'}
        titulo="¿Volver al tema de Norvia?"
        textoConfirmar="Volver al tema de Norvia"
        textoCargando="Volviendo…"
        cargando={restablecer === 'enviando'}
        onConfirmar={() => void confirmarRestablecer()}
        onCancelar={() => setRestablecer('cerrado')}
      >
        Se quitan el color y los logos de {empresa} para todas las personas.
      </DialogoConfirmacion>

      <DialogoConfirmacion
        abierto={salida.bloqueado}
        titulo="¿Salir sin guardar el color y el logo?"
        textoConfirmar="Salir sin guardar"
        peligro
        onConfirmar={salida.salir}
        onCancelar={salida.quedarse}
      >
        Lo que cambiaste se pierde.
      </DialogoConfirmacion>
    </form>
  )
}

/** Colores de tu logo (design-system.md § Pantalla de configuración): hasta 4 sugerencias; no se aplican solas. */
function ColoresDelLogo({
  sugeridos,
  elegido,
  onElegir,
}: {
  sugeridos: string[] | null | undefined | 'sin_logo'
  elegido: string | null
  onElegir: (hex: string) => void
}) {
  if (sugeridos === 'sin_logo') return <p className="text-xs text-text-secondary">Sube tu logo y te sugerimos sus colores.</p>
  if (sugeridos === undefined) return <p className="text-xs text-text-secondary">Buscando los colores de tu logo…</p>
  if (sugeridos === null) return null // la imagen guardada no se puede leer: sin sugerencias
  if (sugeridos.length === 0)
    return <p className="text-xs text-text-secondary">No encontramos colores en tu logo. Elige uno abajo.</p>
  return (
    <div className="grid gap-2">
      <span id="titulo-sugeridos" className="text-sm font-medium">
        Colores de tu logo
      </span>
      <div role="group" aria-labelledby="titulo-sugeridos" className="flex flex-wrap gap-2">
        {sugeridos.map((hex) => {
          const activo = elegido === hex
          return (
            <button
              key={hex}
              type="button"
              aria-pressed={activo}
              onClick={() => onElegir(hex)}
              className={`inline-flex h-control-touch items-center gap-2 rounded-md border px-3 text-sm font-medium tabular-nums transition-colors sm:h-control ${
                activo
                  ? 'border-text-selected bg-bg-selected text-text-selected'
                  : 'border-border-strong bg-bg-surface text-text-primary hover:bg-bg-subtle'
              }`}
            >
              <span aria-hidden className="muestra-color" style={{ background: hex }} />
              {hex}
            </button>
          )
        })}
      </div>
    </div>
  )
}
