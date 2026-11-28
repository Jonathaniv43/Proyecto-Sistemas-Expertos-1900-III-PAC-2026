export function BarraProgreso({ porcentaje }: { porcentaje: number }) {
  const n = Math.min(100, Math.max(0, porcentaje))
  return (
    <div className="grid gap-1" role="progressbar" aria-valuemin={0} aria-valuemax={100} aria-valuenow={n} aria-label={`Enviando… ${n} %`}>
      <p className="text-xs text-text-secondary tabular-nums">Enviando… {n} %</p>
      <div className="h-2 overflow-hidden rounded-full bg-bg-subtle">
        <div className="h-full bg-action-primary transition-[width]" style={{ width: `${n}%` }} />
      </div>
    </div>
  )
}
