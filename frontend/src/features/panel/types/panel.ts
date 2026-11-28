/** GET /api/panel (HU-087): cifras de la empresa de la sesión, calculadas al pedirlas. */
export interface Panel {
  /** Hora del cálculo, en UTC. */
  generadoEn: string
  riesgos: {
    /** Riesgos confirmados por su última evaluación inicial, como la matriz (RN-16). */
    porNivel: { bajo: number; medio: number; alto: number; critico: number }
    sinEvaluar: number
    /** Altos o críticos sin ningún control (RN-19). */
    altosSinControl: number
    conEvaluacionResidual: number
  }
  plan: {
    /** Sin las canceladas. */
    total: number
    pendientes: number
    enProgreso: number
    completadas: number
    vencidas: number
    porcentajeCompletado: number
  }
  eventos: {
    anio: number
    /** Sin los descartados (RN-28). */
    porTipo: { accidente: number; incidente: number; enfermedad_profesional: number; condicion_insegura: number }
    abiertos: number
    enInvestigacion: number
  }
  documentos: { vigentes: number; enBorrador: number }
}
