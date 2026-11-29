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

/** Recordatorios fijos del reglamento; la web pone el texto y Norvia no registra nada. */
export type RecordatorioMes = 'reunion_mensual_comision' | 'informe_anual'

/** GET /api/panel/vencimientos?mes=yyyy-MM (HU-089): lo que vence en el mes. */
export interface VencimientosMes {
  /** yyyy-MM */
  mes: string
  /** Pendientes o en progreso con la fecha límite en el mes, ordenadas por fecha. */
  tareas: {
    id: string
    titulo: string
    fechaLimite: string
    estado: 'pendiente' | 'en_progreso'
    /** La fecha límite ya pasó en hora de Honduras. */
    vencida: boolean
    responsableNombre: string | null
  }[]
  /** El cálculo de HU-028; null si falta el número de trabajadores. */
  comisionObligatoria: boolean | null
  recordatorios: RecordatorioMes[]
}
