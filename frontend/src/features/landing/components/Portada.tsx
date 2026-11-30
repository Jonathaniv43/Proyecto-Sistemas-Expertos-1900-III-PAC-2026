import { ClipboardList, House, ListChecks, ListTodo, ShieldAlert, Siren, type LucideIcon } from 'lucide-react'
import type { CSSProperties, ReactNode } from 'react'
import { Link } from 'react-router-dom'
import type { UsuarioSesion } from '@/shared/api'
import { Aviso } from '@/shared/components/ui/Aviso'
import { Insignia } from '@/shared/components/ui/Insignia'
import { clasesBoton } from '@/shared/components/ui/clases'
import { EtiquetaRiesgo } from '@/shared/riesgo/EtiquetaRiesgo'
import { etiquetaRol } from '@/shared/sesion'
import { irASeccion } from '../utils/irASeccion'

/** Dónde se entró, para el aviso de sesión iniciada. */
const lugarDe = (usuario: UsuarioSesion) =>
  usuario.tipo === 'plataforma' ? 'la administración de Norvia' : (usuario.empresa?.razonSocial ?? 'tu empresa')

/**
 * Portada de la landing (design-system.md § Landing, versión 5): como la de Slack, todo centrado (título en Portada,
 * una línea, dos botones y la franja "Pensado para cumplir" con el acuerdo y la ISO como sellos tipográficos) y, debajo, la ventana de la app
 * que sigue más allá del pliegue. Con sesión iniciada, en lugar de registrar, dice dónde se entró y ofrece ir al inicio.
 */
export function Portada({ usuario }: { usuario: UsuarioSesion | null }) {
  return (
    <section id="inicio" className="landing-portada">
      <div className="margen-lateral">
        <div className="landing-portada-texto">
          <h1 className="landing-titulo-portada landing-entra">
            Conoce los riesgos de tu empresa, contrólalos y{' '}
            <span className="landing-subrayado">
              demuestra que cumples
              <svg aria-hidden viewBox="0 0 300 12" preserveAspectRatio="none">
                <path
                  d="M2 8 C 60 2, 120 2, 170 6 S 260 11, 298 4"
                  pathLength={1}
                  fill="none"
                  stroke="currentColor"
                  strokeWidth={4}
                  strokeLinecap="round"
                />
              </svg>
            </span>
          </h1>
          <p className="landing-entra max-w-layout-narrow text-md text-text-secondary sm:text-lg" style={{ '--i': 1 } as CSSProperties}>
            Norvia guía paso a paso a las empresas hondureñas en la seguridad y salud en el trabajo.
          </p>
          <div className="landing-entra grid w-full justify-items-center gap-3" style={{ '--i': 2 } as CSSProperties}>
            {usuario ? (
              <>
                <Aviso tipo="info">
                  Ya entraste a {lugarDe(usuario)} como {etiquetaRol(usuario.rol)}.
                </Aviso>
                <Link to="/inicio" className={clasesBoton('primario')}>
                  Ir a mi inicio
                </Link>
                <p className="text-text-secondary">Para entrar a otra empresa, cierra la sesión desde el menú de tu cuenta.</p>
              </>
            ) : (
              <div className="flex w-full flex-col justify-center gap-3 sm:w-auto sm:flex-row">
                <Link to="/registro" className={clasesBoton('primario')}>
                  Registrar mi empresa
                </Link>
                <a href="#como-funciona" onClick={irASeccion} className={clasesBoton('secundario')}>
                  Ver cómo funciona
                </a>
              </div>
            )}
          </div>
          <Sellos />
        </div>
      </div>
      <div className="landing-escena landing-entra margen-lateral" style={{ '--i': 4 } as CSSProperties}>
        <div className="landing-ventana">
          <div aria-hidden className="landing-ventana-barra">
            <span className="landing-ventana-punto" />
            <span className="landing-ventana-punto" />
            <span className="landing-ventana-punto" />
            <span className="landing-ventana-direccion">Inicio · Norvia</span>
          </div>
          <VistaApp />
        </div>
      </div>
    </section>
  )
}

/**
 * Franja "Pensado para cumplir": en lugar de íconos, cada respaldo es un sello tipográfico (como la fila de logos de
 * Slack), en color secundario.
 */
function Sellos() {
  return (
    <div className="landing-entra grid justify-items-center" style={{ '--i': 3 } as CSSProperties}>
      <p className="text-md font-medium text-text-secondary sm:text-lg">Pensado para cumplir</p>
      <ul className="landing-sellos">
        <li className="landing-sello">
          <span className="landing-sello-apilado">
            <span className="landing-sello-chico">Acuerdo</span>
            <span className="landing-sello-grande">STSS‑053‑04</span>
          </span>
        </li>
        <li className="landing-sello">
          <span className="landing-sello-caja">ISO</span>
          <span className="landing-sello-grande">45001</span>
          <span className="sr-only">: prepara a tu empresa</span>
        </li>
      </ul>
    </div>
  )
}

/**
 * La app como se ve: el menú y el inicio con lo pendiente (design-system.md § Inicio). Es una muestra, no lee datos;
 * el color de riesgo queda solo en su etiqueta, como en la app. Es decorativa: el texto la resume.
 */
function VistaApp() {
  return (
    <div role="img" aria-label="Ejemplo de Norvia: el inicio con lo pendiente de una empresa" className="landing-app">
      <div aria-hidden className="landing-app-menu">
        <div className="grid border-b border-border-default px-2 pb-3 text-xs">
          <span className="text-text-secondary">Norvia</span>
          <span className="font-semibold">Constructora Demo S.A.</span>
          <span className="text-text-secondary">Responsable SST</span>
        </div>
        <ItemMenu Icono={House} actual>
          Inicio
        </ItemMenu>
        <ItemMenu Icono={ClipboardList}>Encuestas</ItemMenu>
        <ItemMenu Icono={ShieldAlert}>Matriz de riesgos</ItemMenu>
        <ItemMenu Icono={ListChecks}>Plan de trabajo</ItemMenu>
        <ItemMenu Icono={Siren}>Eventos</ItemMenu>
      </div>
      <div aria-hidden className="grid content-start gap-4 p-4 lg:p-8">
        <div className="grid">
          <span className="text-lg font-semibold lg:text-xl">Inicio</span>
          <span className="text-text-secondary">Lo que tienes pendiente en Constructora Demo S.A.</span>
        </div>
        <ul className="lista-pendientes">
          <Fila Icono={ListChecks} nombre="Plan de trabajo" detalle="1 tarea vencida · 1 sin responsable">
            <Insignia tipo="error">1 vencida</Insignia>
          </Fila>
          <Fila Icono={ShieldAlert} nombre="Matriz de riesgos" detalle="1 riesgo crítico sin control">
            <Insignia tipo="advertencia">Sin control</Insignia>
          </Fila>
          <Fila Icono={ClipboardList} nombre="Encuestas" detalle="Diagnóstico inicial · 12 respuestas" />
          <Fila Icono={Siren} nombre="Eventos" detalle="2 eventos abiertos" />
          <Fila Icono={ListTodo} nombre="Charla de cinco minutos" detalle="Carla Colaboradora · 16 dic">
            <EtiquetaRiesgo nivel={{ nivel: 20, clasificacion: 'critico' }} />
          </Fila>
        </ul>
      </div>
    </div>
  )
}

function ItemMenu({ Icono, actual = false, children }: { Icono: LucideIcon; actual?: boolean; children: ReactNode }) {
  return (
    <span className={`flex items-center gap-2 rounded-sm px-2 py-1 text-xs font-medium ${actual ? 'bg-bg-selected text-text-selected' : 'text-text-secondary'}`}>
      <Icono aria-hidden size={16} strokeWidth={1.5} />
      {children}
    </span>
  )
}

function Fila({ Icono, nombre, detalle, children }: { Icono: LucideIcon; nombre: string; detalle: string; children?: ReactNode }) {
  return (
    <li className="flex items-center gap-3 px-4 py-3">
      <Icono aria-hidden size={16} strokeWidth={1.5} className="shrink-0 text-text-secondary" />
      <span className="grid min-w-0 flex-1">
        <span className="font-medium">{nombre}</span>
        <span className="text-text-secondary">{detalle}</span>
      </span>
      {children}
    </li>
  )
}
