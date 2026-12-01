/** JWT de prueba (payload legible por `sesion`; la firma no se valida en el front). */
export function jwtPrueba(payload: Record<string, unknown>): string {
  const cuerpo = btoa(JSON.stringify(payload)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '')
  return `e30.${cuerpo}.prueba`
}
