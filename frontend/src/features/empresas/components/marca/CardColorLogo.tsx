import { Palette } from 'lucide-react'
import { Link } from 'react-router-dom'
import { clasesBoton } from '@/shared/components/ui/clases'
import { COLOR_NORVIA, generarEscala, logoSegunModo, useMarca } from '@/shared/marca'

/**
 * Card "Color y logo" al pie del perfil (HU-121), solo para el Administrador de empresa: lo guardado y el acceso a
 * la pantalla de configuración. Lee la marca que la app ya cargó al iniciar la sesión.
 */
export function CardColorLogo() {
  const marca = useMarca()
  const color = marca?.colorMarca ?? null
  const logo = logoSegunModo(marca)
  const personalizada = !!(color || marca?.logoClaro || marca?.logoOscuro)
  const logosTexto = [marca?.logoClaro && 'logo para fondo claro', marca?.logoOscuro && 'logo para fondo oscuro']
    .filter(Boolean)
    .join(' y ')

  return (
    <section className="grid gap-4 rounded-lg border border-border-default bg-bg-surface p-4 sm:p-6" aria-labelledby="titulo-color-logo">
      <h2 id="titulo-color-logo" className="text-md font-semibold">
        Color y logo
      </h2>
      <div className="flex flex-wrap items-center gap-4">
        <span
          aria-hidden
          className="size-control-touch flex-none rounded-md border border-border-default"
          style={{ background: color ? generarEscala(color).boton.fondo : COLOR_NORVIA }}
        />
        {personalizada ? (
          <div className="grid gap-1">
            <span>{color ? <>Color <span className="tabular-nums">{color}</span></> : 'Color de Norvia'}</span>
            <span className="text-xs text-text-secondary">
              {logosTexto ? logosTexto.charAt(0).toUpperCase() + logosTexto.slice(1) : 'Sin logo'}
            </span>
          </div>
        ) : (
          <span className="text-text-secondary">Usas el tema de Norvia. Elige el color y el logo de tu empresa.</span>
        )}
        {logo && <img src={logo.url} alt="" className="barra-superior-logo" />}
      </div>
      <div className="flex justify-end">
        <Link to="/empresa/apariencia" className={clasesBoton('secundario')}>
          <Palette aria-hidden size={16} strokeWidth={1.5} />
          Personalizar
        </Link>
      </div>
    </section>
  )
}
