import { Aviso } from '@/shared/components/ui/Aviso'
import { avisosDeColor, generarEscala } from '@/shared/marca'

/** Muestra y código de un color, para los avisos. */
function Muestra({ hex }: { hex: string }) {
  return (
    <span className="inline-flex items-center gap-1 align-middle tabular-nums">
      <span aria-hidden className="muestra-color size-3" style={{ background: hex }} />
      {hex}
    </span>
  )
}

/**
 * Avisos del color de marca (design-system.md § Pantalla de configuración → Avisos del color). Pueden aparecer varios;
 * ninguno impide guardar (RN-98).
 */
export function AvisosColor({ color }: { color: string | null }) {
  if (!color) return <p className="text-xs text-text-secondary">Usas el tema de Norvia.</p>
  const avisos = avisosDeColor(color)
  if (avisos.length === 0) return null
  const ajustado = generarEscala(color).boton.fondo

  return (
    <div className="grid gap-2">
      {avisos.includes('claro') && (
        <Aviso tipo="info" titulo="Tu color es claro">
          Los botones llevan texto oscuro para que se lean.
        </Aviso>
      )}
      {avisos.includes('ajustado') && (
        <Aviso tipo="advertencia" titulo="Ajustamos tu color para que sea legible">
          Los botones usan un tono un poco más oscuro: <Muestra hex={color} /> → <Muestra hex={ajustado} />.
        </Aviso>
      )}
      {avisos.includes('parecido_avisos') && (
        <Aviso tipo="advertencia" titulo="Tu color se parece a los de avisos o riesgo">
          Revisa en la vista previa que se distinga de ellos. Puedes guardarlo igual.
        </Aviso>
      )}
      {avisos.includes('gris') && (
        <Aviso tipo="info" titulo="Norvia se verá en grises">
          Tu color casi no tiene intensidad, así que sus tonos salen grises.
        </Aviso>
      )}
      {avisos.includes('oscuro_en_oscuro') && (
        <Aviso tipo="info" titulo="En modo oscuro, los botones se distinguen poco del fondo">
          Revisa la vista previa en Oscuro. Puedes guardarlo igual.
        </Aviso>
      )}
    </div>
  )
}
