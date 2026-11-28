import { CircleCheck } from 'lucide-react'
import { useEffect, useState } from 'react'
import { useController, useWatch } from 'react-hook-form'
import { Link, useLocation } from 'react-router-dom'
import { AdjuntosLocales, BarraProgreso, listarTiposArchivo, type ArchivoPendiente } from '@/shared/archivos'
import { AreaTexto } from '@/shared/components/ui/AreaTexto'
import { Aviso } from '@/shared/components/ui/Aviso'
import { Boton } from '@/shared/components/ui/Boton'
import { CampoFecha } from '@/shared/components/ui/CampoFecha'
import { CampoHora } from '@/shared/components/ui/CampoHora'
import { CampoTexto } from '@/shared/components/ui/CampoTexto'
import { clasesBoton } from '@/shared/components/ui/clases'
import { DialogoConfirmacion } from '@/shared/components/ui/DialogoConfirmacion'
import { leerEstadoVolver } from '@/shared/components/ui/estadoVolver'
import { GrupoCasillas } from '@/shared/components/ui/GrupoCasillas'
import { GrupoRadio } from '@/shared/components/ui/GrupoRadio'
import { useConfirmarSalida, useFormulario } from '@/shared/forms'
import { usePeticion } from '@/shared/hooks/usePeticion'
import { hoyHonduras } from '@/shared/validacion'
import { reportarEvento } from '../api/eventos'
import { ESTADOS_ENFERMEDAD, fechaHora, NOMBRE_TIPO, TIPOS_EVENTO } from '../etiquetas'
import { reporteEsquema } from '../schemas/reporte'
import type { Evento } from '../types/eventos'

/**
 * HU-047: cualquier persona con acceso a la empresa (también los encuestados) reporta un accidente, un incidente, una
 * enfermedad profesional o una condición insegura. Es anónimo (RN-27, D11). Hay que adjuntar al menos una evidencia
 * (foto o PDF), en el mismo envío.
 *
 * "Cancelar" y la salida del reporte enviado vuelven a donde se vino: Eventos pasa su origen (`estadoVolver`);
 * desde el menú o el inicio, al inicio. Si se sale con datos escritos, se pide confirmar.
 */
export function ReportarEventoPage() {
  const [enviado, setEnviado] = useState<Evento>()
  const [vez, setVez] = useState(0)
  const origen = leerEstadoVolver(useLocation().state) ?? { a: '/inicio', texto: 'Ir al inicio' }

  return (
    <div className="grid w-full max-w-layout-narrow gap-6">
      <header className="grid gap-2">
        <h1 className="text-xl font-semibold">Reportar un evento</h1>
        <p className="text-text-secondary">
          Avisa de un accidente, de algo que estuvo a punto de pasar o de una condición peligrosa, para que se atienda.
        </p>
      </header>

      {enviado ? (
        <section
          role="status"
          className="flex flex-col items-center gap-3 rounded-lg border border-border-default bg-bg-surface px-4 py-12 text-center"
        >
          <CircleCheck aria-hidden size={32} strokeWidth={1.5} className="text-success-icon" />
          <h2 className="text-md font-semibold">Reporte enviado</h2>
          <p className="max-w-layout-narrow text-text-secondary">
            {`Se recibió tu reporte de ${NOMBRE_TIPO[enviado.tipo].toLowerCase()} el ${fechaHora(enviado.registradoEn)}. No se guardó quién lo envió. Gracias por avisar.`}
          </p>
          <div className="mt-2 flex flex-col gap-3 sm:flex-row">
            <Boton
              variante="secundario"
              onClick={() => {
                setEnviado(undefined)
                setVez((v) => v + 1)
              }}
            >
              Reportar otro evento
            </Boton>
            <Link to={origen.a} className={clasesBoton('secundario')}>
              {origen.texto}
            </Link>
          </div>
        </section>
      ) : (
        <Formulario key={vez} salirA={origen.a} onEnviado={setEnviado} />
      )}
    </div>
  )
}

function Formulario({ salirA, onEnviado }: { salirA: string; onEnviado: (e: Evento) => void }) {
  const tipos = usePeticion(listarTiposArchivo)
  const { ejecutar: cargarTipos } = tipos
  useEffect(() => {
    void cargarTipos('accidente')
  }, [cargarTipos])
  const [pendientes, setPendientes] = useState<ArchivoPendiente[]>([])
  const [errorEvidencia, setErrorEvidencia] = useState<string>()
  const [progreso, setProgreso] = useState<number>()

  const {
    register,
    control,
    trigger,
    getValues,
    formState: { errors, isSubmitting, isDirty },
    enviar,
    errorGeneral,
  } = useFormulario(reporteEsquema, {
    defaultValues: {
      tipo: '' as 'accidente',
      estadoEnfermedad: '',
      fecha: '',
      hora: '',
      lugar: '',
      descripcion: '',
      esGrave: false,
    },
    erroresPorCodigo: { 'eventos.fecha_futura': { campo: 'hora', mensaje: 'La fecha y hora no pueden ser futuras.' } },
  })
  const tipo = useWatch({ control, name: 'tipo' })
  const { field: fecha } = useController({ control, name: 'fecha' })
  const { field: hora } = useController({ control, name: 'hora' })
  const { field: grave } = useController({ control, name: 'esGrave' })

  const salida = useConfirmarSalida(isDirty || pendientes.length > 0)
  const enviando = isSubmitting || progreso !== undefined

  // "Esa hora todavía no llega" depende de la fecha: al cambiarla se revisa de nuevo la hora ya escrita.
  useEffect(() => {
    if (getValues('hora')) void trigger('hora')
  }, [fecha.value, getValues, trigger])

  return (
    <>
      <form
        noValidate
        className="grid gap-6 rounded-lg border border-border-default bg-bg-surface p-4 sm:p-6"
        onSubmit={enviar(async (datos) => {
          if (pendientes.length === 0) {
            setErrorEvidencia('Adjunta al menos una foto o un PDF.')
            return
          }
          setErrorEvidencia(undefined)
          setProgreso(0)
          try {
            const evento = await reportarEvento(
              datos,
              pendientes.map((p) => ({ archivo: p.archivo, codigoTipo: p.codigoTipo })),
              setProgreso,
            )
            onEnviado(evento)
          } finally {
            setProgreso(undefined)
          }
        })}
      >
        <Aviso tipo="info" titulo="Tu reporte es anónimo">
          Norvia guarda lo que escribas y cuándo llegó, pero no quién lo envió. Si no quieres que se sepa, no pongas tu nombre
          en la descripción.
        </Aviso>
        {errorGeneral && <Aviso tipo="error">{errorGeneral}</Aviso>}

        <GrupoRadio etiqueta="¿Qué pasó?" required registro={register('tipo')} error={errors.tipo} opciones={TIPOS_EVENTO} />
        {tipo === 'enfermedad_profesional' && (
          <GrupoRadio
            etiqueta="La enfermedad es"
            required
            registro={register('estadoEnfermedad')}
            error={errors.estadoEnfermedad}
            opciones={ESTADOS_ENFERMEDAD}
          />
        )}

        <div className="grid gap-6 sm:grid-cols-2">
          <CampoFecha
            etiqueta="Fecha"
            required
            valor={fecha.value}
            onChange={fecha.onChange}
            onBlur={fecha.onBlur}
            error={errors.fecha?.message}
            maximo={hoyHonduras()}
          />
          <CampoHora
            etiqueta="Hora"
            required
            valor={hora.value}
            onChange={hora.onChange}
            onBlur={hora.onBlur}
            error={errors.hora?.message}
            ayuda="Aproximada. Por ejemplo: 2:30 pm."
          />
        </div>

        <CampoTexto
          etiqueta="Lugar"
          autoComplete="off"
          registro={register('lugar')}
          error={errors.lugar}
          ayuda="Opcional. Por ejemplo: bodega, junto a la puerta de carga."
        />
        <AreaTexto
          etiqueta="¿Qué ocurrió?"
          required
          error={errors.descripcion?.message}
          ayuda="Cuenta qué pasó y, si hubo lesionados, qué les pasó."
          {...register('descripcion')}
        />
        <GrupoCasillas
          etiqueta="Gravedad"
          opciones={[{ valor: 'si', texto: 'Es grave', descripcion: 'Hubo una lesión seria o pudo haber una muerte.' }]}
          valor={grave.value ? ['si'] : []}
          onChange={(v) => grave.onChange(v.includes('si'))}
        />

        {tipos.error && !tipos.datos ? (
          <Aviso tipo="error" titulo="No se pudieron cargar los tipos de archivo">
            {tipos.error.mensaje}{' '}
            <button type="button" className="font-medium text-text-link" onClick={() => void cargarTipos('accidente')}>
              Reintentar
            </button>
          </Aviso>
        ) : tipos.datos ? (
          <AdjuntosLocales
            tipos={tipos.datos}
            pendientes={pendientes}
            onCambiar={(s) => {
              setPendientes(s)
              if (s.length > 0) setErrorEvidencia(undefined)
            }}
            error={errorEvidencia}
            disabled={enviando}
          />
        ) : (
          <p className="text-text-secondary">Cargando qué archivos se pueden adjuntar…</p>
        )}

        {progreso !== undefined && <BarraProgreso porcentaje={progreso} />}

        <div className="flex flex-col-reverse items-stretch gap-4 sm:flex-row sm:items-center sm:justify-between">
          <Link to={salirA}>Cancelar</Link>
          <Boton type="submit" cargando={enviando} textoCargando="Enviando…" disabled={!tipos.datos}>
            Enviar reporte
          </Boton>
        </div>
      </form>
      <DialogoConfirmacion
        abierto={salida.bloqueado}
        titulo="¿Salir sin enviar el reporte?"
        textoConfirmar="Salir sin enviar"
        peligro
        onConfirmar={salida.salir}
        onCancelar={salida.quedarse}
      >
        Lo que escribiste se pierde.
      </DialogoConfirmacion>
    </>
  )
}
