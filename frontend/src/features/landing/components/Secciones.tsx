import { ArrowRight, ChevronDown } from 'lucide-react'
import { useEffect, useId, useRef, useState, type CSSProperties, type PointerEvent, type ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { clasesBoton } from '@/shared/components/ui/clases'
import capturaAdmin from '../assets/admin.jpg'
import capturaResponsable from '../assets/responsable.jpg'
import capturaTrabajador from '../assets/trabajador.jpg'
import { irASeccion } from '../utils/irASeccion'

/**
 * Secciones de la landing (design-system.md § Landing, versión 5 del 30-11-2026): secciones más altas, títulos en
 * Portada, sin íconos decorativos y con animaciones de entrada (useAparecer) que se apagan con reducción de movimiento.
 */

/** Retraso escalonado de una animación de entrada. */
const retraso = (i: number) => ({ '--i': i }) as CSSProperties

function Seccion({
  id,
  fondo = 'canvas',
  children,
}: {
  id?: string
  fondo?: 'canvas' | 'surface' | 'marca'
  children: ReactNode
}) {
  const clase = {
    canvas: '',
    surface: 'border-y border-border-default bg-bg-surface',
    marca: 'landing-franja-marca',
  }[fondo]
  return (
    <section id={id} tabIndex={id ? -1 : undefined} className={`landing-seccion outline-none ${clase}`}>
      <div className="margen-lateral mx-auto w-full max-w-layout">{children}</div>
    </section>
  )
}

/** Título de sección centrado, en Portada (Título 1 en celular). */
function Titulo({ titulo, texto }: { titulo: string; texto?: string }) {
  return (
    <div data-aparece className="mx-auto mb-12 grid max-w-layout-narrow gap-4 text-center lg:mb-16">
      <h2 className="landing-titulo-seccion">{titulo}</h2>
      {texto && <p className="text-md text-text-secondary sm:text-lg">{texto}</p>}
    </div>
  )
}

type Paso = { etiqueta: string; titulo: string; frase: string; mas: string }

const PASOS: Paso[] = [
  {
    etiqueta: 'Empresa',
    titulo: 'Registra tu empresa',
    frase: 'Con su RTN y su rubro, y agrega a tu equipo.',
    mas: 'Cada persona recibe un código por correo para activar su cuenta y entra con el rol que le corresponde.',
  },
  {
    etiqueta: 'Encuesta',
    titulo: 'Pregunta a tus trabajadores',
    frase: 'Una encuesta anónima que responden desde el teléfono.',
    mas: 'Las preguntas dependen del rubro, y los resultados se muestran cuando hay al menos tres respuestas.',
  },
  {
    etiqueta: 'Matriz',
    titulo: 'Arma tu matriz de riesgos',
    frase: 'Norvia sugiere los peligros y los controles.',
    mas: 'Cada riesgo se califica por probabilidad y severidad, y la matriz se imprime o se descarga en PDF.',
  },
  {
    etiqueta: 'Plan',
    titulo: 'Convierte los controles en un plan',
    frase: 'Tareas con responsable y fecha límite.',
    mas: 'Quien recibe una tarea la ve en su inicio y recibe un aviso en Norvia y por correo.',
  },
  {
    etiqueta: 'Eventos',
    titulo: 'Aprende de lo que pasa',
    frase: 'Reporta e investiga accidentes e incidentes.',
    mas: 'Cualquier trabajador puede reportar lo que vio, y lo que se aprende vuelve a la matriz y al plan.',
  },
]

/** Espera antes de abrir una card al pasar el cursor, para que cruzar la sección no abra todas las del camino. */
const ESPERA_HOVER_MS = 120

/**
 * Cinco cards en dos filas (3 + 2). Siempre hay una abierta: en escritorio crece a lo ancho dentro de su fila y
 * muestra el detalle; en celular, las cards van apiladas y la abierta se despliega hacia abajo. Con mouse se abre al
 * pasar el cursor (y queda abierta la última); en pantallas táctiles y con teclado, al tocarla o al enfocarla.
 */
export function ComoFunciona() {
  const [abierto, setAbierto] = useState(0)
  const espera = useRef<number | undefined>(undefined)
  useEffect(() => () => window.clearTimeout(espera.current), [])

  const alEntrar = (i: number) => (e: PointerEvent) => {
    if (e.pointerType !== 'mouse') return
    window.clearTimeout(espera.current)
    espera.current = window.setTimeout(() => setAbierto(i), ESPERA_HOVER_MS)
  }
  const alSalir = () => window.clearTimeout(espera.current)
  const base = useId()
  const filas = [PASOS.slice(0, 3), PASOS.slice(3)]

  return (
    <Seccion id="como-funciona">
      <Titulo titulo="Del primer registro a un plan en marcha" texto="Cinco pasos. Recorre cada uno para ver qué pasa en Norvia." />
      <div className="landing-pasos">
        {filas.map((fila, f) => (
            <ol key={f} start={f * 3 + 1} className="landing-pasos-fila">
              {fila.map((paso, k) => {
                const i = f * 3 + k
                const esAbierto = i === abierto
                const idDetalle = `${base}-paso-${i}`
                return (
                  <li key={paso.titulo} className="landing-paso" data-abierto={esAbierto || undefined} data-aparece style={retraso(i)}>
                    <button
                      type="button"
                      className="landing-paso-boton"
                      aria-expanded={esAbierto}
                      aria-controls={idDetalle}
                      onClick={() => setAbierto(i)}
                      onFocus={() => setAbierto(i)}
                      onPointerEnter={alEntrar(i)}
                      onPointerLeave={alSalir}
                    >
                      <span aria-hidden className="landing-paso-numero">
                        {String(i + 1).padStart(2, '0')}
                      </span>
                      <span className="landing-paso-etiqueta">
                        <span className="sr-only">Paso {i + 1}: </span>
                        {paso.etiqueta}
                      </span>
                      <span className="landing-paso-titulo">{paso.titulo}</span>
                      <span id={idDetalle} className="landing-paso-detalle">
                        <span>
                          <span className="landing-paso-frase">{paso.frase}</span>
                          <span className="landing-paso-mas">{paso.mas}</span>
                        </span>
                      </span>
                      <span aria-hidden className="landing-paso-abrir">
                        Ver el paso
                        <ArrowRight size={16} strokeWidth={1.5} />
                      </span>
                    </button>
                  </li>
                )
              })}
            </ol>
        ))}
      </div>
    </Seccion>
  )
}

const REQUISITOS = ['Identificar y controlar los riesgos', 'Tener un plan para corregirlos', 'Investigar y registrar los accidentes']

/** Qué cubre: franja de la marca con el código del reglamento en grande y lo que exige, con líneas que se dibujan. */
export function QueCubre() {
  return (
    <Seccion id="que-cubre" fondo="marca">
      <div className="grid gap-12 lg:gap-16">
        <div className="grid items-end gap-8 lg:grid-cols-2 lg:gap-12">
          <div data-aparece className="grid gap-4">
            <h2 className="landing-titulo-seccion">Pensado para el reglamento hondureño</h2>
            <p className="landing-texto-apoyo text-md sm:text-lg">
              Norvia te ayuda a cumplir lo que exige el acuerdo STSS‑053‑04.
            </p>
          </div>
          <div data-aparece style={retraso(1)} className="landing-sello-ley lg:justify-self-end">
            <span className="landing-sello-chico landing-texto-apoyo">Acuerdo</span>
            <span className="landing-sello-ley-codigo">STSS‑053‑04</span>
            <span className="landing-texto-apoyo">Reglamento General de Medidas Preventivas</span>
          </div>
        </div>
        <ol className="grid gap-8 md:grid-cols-3 md:gap-6">
          {REQUISITOS.map((r, i) => (
            <li key={r} data-aparece style={retraso(i)} className="landing-linea grid gap-3">
              <span aria-hidden className="landing-requisito-numero">
                {String(i + 1).padStart(2, '0')}
              </span>
              <span className="text-lg font-semibold tracking-tight sm:text-xl">{r}</span>
            </li>
          ))}
        </ol>
      </div>
    </Seccion>
  )
}

type Rol = {
  titulo: string
  pantalla: string
  captura: string
  alt: string
  telefono?: boolean
  items: string[]
}

const ROLES: Rol[] = [
  {
    titulo: 'Responsable de SST',
    pantalla: 'Matriz de riesgos',
    captura: capturaResponsable,
    alt: 'La matriz de riesgos de Norvia con el mapa de probabilidad y severidad',
    items: ['Crea y publica las encuestas', 'Evalúa los riesgos y elige los controles', 'Arma el plan e investiga los eventos', 'Genera y aprueba las políticas'],
  },
  {
    titulo: 'Administración',
    pantalla: 'Personas',
    captura: capturaAdmin,
    alt: 'La lista de personas de la empresa, con su rol y su estado',
    items: ['Registra la empresa y su perfil', 'Da acceso a las personas y define su rol', 'Sigue el plan y la matriz', 'Consulta el registro de acciones'],
  },
  {
    titulo: 'Trabajadores',
    pantalla: 'Encuesta en el teléfono',
    captura: capturaTrabajador,
    alt: 'Una encuesta anónima abierta en el teléfono',
    telefono: true,
    items: ['Responden las encuestas desde el teléfono', 'Reportan un evento sin dar su nombre', 'Atienden las tareas que se les asignan', 'Consultan las políticas vigentes'],
  },
]

/** Para cada persona: cards con una captura real de la app arriba y, debajo, el rol y lo que hace (sin checks). */
export function ParaCadaPersona() {
  return (
    <Seccion fondo="surface">
      <Titulo titulo="Cada quien ve lo que le corresponde" />
      <div className="grid gap-6 md:grid-cols-3">
        {ROLES.map((rol, i) => (
          <article key={rol.titulo} data-aparece style={retraso(i)} className="landing-rol">
            <div className="landing-rol-captura" data-telefono={rol.telefono || undefined}>
              <img src={rol.captura} alt={rol.alt} loading="lazy" decoding="async" />
            </div>
            <div className="grid content-start gap-4 p-6">
              <span className="landing-insignia">{rol.pantalla}</span>
              <h3 className="text-xl font-semibold tracking-tight">{rol.titulo}</h3>
              <ul className="landing-lista-lineas">
                {rol.items.map((t) => (
                  <li key={t}>{t}</li>
                ))}
              </ul>
            </div>
          </article>
        ))}
      </div>
    </Seccion>
  )
}

const GARANTIAS = ['Las respuestas no llevan nombre.', 'Reportes de eventos anónimos.', 'Cada empresa ve solo lo suyo.']

/** Privacidad: el texto a la izquierda y tres garantías en grande, separadas por líneas que se dibujan. */
export function Privacidad() {
  return (
    <Seccion id="privacidad">
      <div className="grid items-center gap-12 lg:grid-cols-2 lg:gap-16">
        <div data-aparece className="grid gap-4">
          <h2 className="landing-titulo-seccion">Respuestas honestas porque son anónimas</h2>
          <p className="text-md text-text-secondary sm:text-lg">
            Un trabajador solo cuenta lo que pasa si sabe que no lo van a señalar. Norvia separa quién participó de lo que
            respondió.
          </p>
        </div>
        <ul className="grid gap-6 text-text-primary">
          {GARANTIAS.map((t, i) => (
            <li key={t} data-aparece style={retraso(i + 1)} className="landing-linea text-lg font-semibold tracking-tight sm:text-xl">
              {t}
            </li>
          ))}
        </ul>
      </div>
    </Seccion>
  )
}

const PREGUNTAS: [string, string][] = [
  ['¿Norvia certifica a mi empresa en ISO 45001?', 'No. Norvia organiza el trabajo y la evidencia que pide la norma, pero la certificación la otorga un organismo externo.'],
  ['¿Reemplaza a un profesional de seguridad y salud?', 'No. Norvia sugiere peligros, controles y documentos, y las personas de la empresa los revisan y validan. Los documentos generados deben adaptarse a la realidad de cada empresa.'],
  ['¿Mis trabajadores tienen que instalar algo?', 'No. Responden desde el navegador del teléfono o del computador. Cada persona necesita un correo propio para activar su cuenta y recibir los avisos.'],
  ['¿Para qué empresas es?', 'Para empresas hondureñas de 10 o más trabajadores de cuatro rubros: construcción, maquila o fábrica, comercio o tienda y oficina administrativa.'],
  ['Trabajo en varias empresas. ¿Necesito varias cuentas?', 'No. Usas el mismo correo y entras a cada empresa por separado, buscándola por su RTN.'],
]

/** Preguntas frecuentes, alineadas a la izquierda: el título a la izquierda (fijo al desplazar en escritorio) y las
 * preguntas a la derecha, para que no quede espacio vacío en pantallas anchas. */
export function Preguntas() {
  return (
    <Seccion id="preguntas" fondo="surface">
      <div className="grid gap-8 lg:grid-cols-3 lg:gap-16">
        <div data-aparece className="landing-faq-titulo grid gap-4">
          <h2 className="landing-titulo-seccion">Preguntas frecuentes</h2>
          <p className="text-md text-text-secondary">Lo que suelen preguntar las empresas antes de registrarse.</p>
        </div>
        <div data-aparece style={retraso(1)} className="border-t border-border-default lg:col-span-2">
          {PREGUNTAS.map(([pregunta, respuesta], i) => (
            <details key={pregunta} open={i === 0} className="group border-b border-border-default">
              <summary className="landing-pregunta flex min-h-control-touch cursor-pointer list-none items-center justify-between gap-4 py-6 text-md font-semibold">
                {pregunta}
                <ChevronDown aria-hidden size={20} strokeWidth={1.5} className="shrink-0 transition-transform duration-300 group-open:rotate-180 motion-reduce:transition-none" />
              </summary>
              <p className="max-w-layout-narrow pb-6 text-md text-text-secondary">{respuesta}</p>
            </details>
          ))}
        </div>
      </div>
    </Seccion>
  )
}

/** Cierre: la acción principal para quien llegó hasta el final, sin recuadro. */
export function Cierre({ conSesion }: { conSesion: boolean }) {
  return (
    <section className="landing-seccion">
      <div className="margen-lateral mx-auto w-full max-w-layout">
        <div data-aparece className="grid justify-items-center gap-6 text-center">
          <h2 className="landing-titulo-seccion">Empieza por conocer tus riesgos</h2>
          <p className="max-w-layout-narrow text-md text-text-secondary sm:text-lg">Registra tu empresa, agrega a tu equipo y publica tu primera encuesta.</p>
          {conSesion ? (
            <Link to="/inicio" className={clasesBoton('primario')}>
              Ir a mi inicio
            </Link>
          ) : (
            <div className="flex w-full flex-col justify-center gap-3 sm:w-auto sm:flex-row">
              <Link to="/registro" className={clasesBoton('primario')}>
                Registrar mi empresa
              </Link>
              <Link to="/login" className={clasesBoton('secundario')}>
                Iniciar sesión
              </Link>
            </div>
          )}
        </div>
      </div>
    </section>
  )
}

/** Pie con columnas: la marca, las secciones de la página (bajan deslizándose, irASeccion) y la cuenta. */
export function Pie({ conSesion }: { conSesion: boolean }) {
  const enlace = 'text-text-secondary no-underline hover:text-text-primary'
  return (
    <footer className="border-t border-border-default bg-bg-surface">
      <div className="margen-lateral mx-auto grid w-full max-w-layout gap-8 pt-12 pb-8 sm:grid-cols-2 lg:grid-cols-4">
        <div className="grid content-start gap-2 lg:col-span-2">
          <Link to="/" className="marca text-lg">
            Norvia
          </Link>
          <p className="text-xs text-text-secondary">Seguridad y salud en el trabajo para empresas hondureñas.</p>
        </div>
        <nav aria-label="Producto" className="grid content-start gap-3">
          <h2 className="font-semibold">Producto</h2>
          <ul className="grid gap-2">
            <li>
              <a href="#como-funciona" onClick={irASeccion} className={enlace}>Cómo funciona</a>
            </li>
            <li>
              <a href="#que-cubre" onClick={irASeccion} className={enlace}>Qué cubre</a>
            </li>
            <li>
              <a href="#privacidad" onClick={irASeccion} className={enlace}>Privacidad</a>
            </li>
            <li>
              <a href="#preguntas" onClick={irASeccion} className={enlace}>Preguntas</a>
            </li>
          </ul>
        </nav>
        <nav aria-label="Cuenta" className="grid content-start gap-3">
          <h2 className="font-semibold">Cuenta</h2>
          <ul className="grid gap-2">
            {conSesion ? (
              <li>
                <Link to="/inicio" className={enlace}>Ir a mi inicio</Link>
              </li>
            ) : (
              <>
                <li>
                  <Link to="/login" className={enlace}>Iniciar sesión</Link>
                </li>
                <li>
                  <Link to="/registro" className={enlace}>Registrar mi empresa</Link>
                </li>
              </>
            )}
          </ul>
        </nav>
        <p className="border-t border-border-default pt-6 text-xs text-text-secondary sm:col-span-2 lg:col-span-4">© 2026 Norvia</p>
      </div>
    </footer>
  )
}
