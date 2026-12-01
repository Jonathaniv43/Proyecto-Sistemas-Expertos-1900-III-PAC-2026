import fs from 'node:fs'
import path from 'node:path'
import { chromium, type FullConfig } from '@playwright/test'
import {
  PASSWORD_E2E,
  PASSWORD_ROL,
  apiJson,
  capturaPath,
  loginEmpresa,
  verificarCuenta,
  type EscenarioE2E,
  type SesionLoginE2E,
} from './helpers/api'
import { authDir } from './helpers/paths'

async function crearVinculoYActivar(
  adminToken: string,
  email: string,
  rolCodigo: string,
  password: string,
) {
  const r = await apiJson<{ cuentaNueva: boolean }>('POST', '/vinculos', {
    email,
    primerNombre: rolCodigo === 'encuestado' ? 'Encuesta' : 'Responsable',
    primerApellido: 'E2E',
    rolCodigo,
  }, adminToken)
  if (r.cuentaNueva) await verificarCuenta(email, password)
}

async function inyectarSesion(
  baseURL: string,
  login: SesionLoginE2E,
  empresa: { razonSocial: string; rtn: string },
  archivo: string,
) {
  const origen = new URL(baseURL)
  const browser = await chromium.launch()
  const context = await browser.newContext()
  await context.addCookies([
    {
      name: login.refresh.name,
      value: login.refresh.value,
      domain: origen.hostname,
      path: '/',
      httpOnly: true,
      secure: origen.protocol === 'https:',
      sameSite: 'Lax',
    },
  ])
  const page = await context.newPage()
  await page.goto(baseURL)
  await page.evaluate((emp) => {
    localStorage.setItem('norvia.empresa', JSON.stringify(emp))
    localStorage.setItem('norvia.sesionId', crypto.randomUUID())
  }, empresa)
  await context.storageState({ path: archivo })
  await browser.close()
}

export default async function globalSetup(config: FullConfig) {
  const baseURL = config.projects[0]?.use?.baseURL ?? process.env.E2E_BASE_URL ?? 'http://127.0.0.1:4173'
  fs.mkdirSync(authDir, { recursive: true })
  const captura = capturaPath()
  fs.mkdirSync(path.dirname(captura), { recursive: true })
  if (fs.existsSync(captura)) fs.writeFileSync(captura, '')

  const rubros = await apiJson<{ codigo: string; nombre: string }[]>('GET', '/empresas/rubros-registro')
  const rubro = rubros.find((r) => r.codigo === 'oficina') ?? rubros[0]
  if (!rubro) throw new Error('No hay rubros para registrar la empresa E2E.')

  const rtn = Array.from({ length: 14 }, () => Math.floor(Math.random() * 10)).join('')
  const numeroDocumento = Array.from({ length: 13 }, () => Math.floor(Math.random() * 10)).join('')
  const adminEmail = `admin.e2e.${Date.now()}@pruebas.hn`
  const registro = await apiJson<{
    idEmpresa: string
    razonSocial: string
    rtn: string
    email: string
    correoEnviado: boolean
  }>('POST', '/empresas', {
    razonSocial: 'Empresa E2E Playwright S. de R.L.',
    rtn,
    rubroCodigo: rubro.codigo,
    primerNombre: 'Admin',
    primerApellido: 'E2E',
    tipoDocumento: 'dni',
    numeroDocumento,
    email: adminEmail,
  })
  if (!registro.correoEnviado)
    throw new Error('El correo de activación no se capturó (¿API con Norvia.E2E?).')

  await verificarCuenta(adminEmail, PASSWORD_E2E)
  const adminSesion = await loginEmpresa(adminEmail, PASSWORD_E2E, registro.idEmpresa)

  const sstEmail = `sst.e2e.${Date.now()}@pruebas.hn`
  const encuestadoEmail = `enc.e2e.${Date.now()}@pruebas.hn`
  await crearVinculoYActivar(adminSesion.accessToken, sstEmail, 'responsable_sst', PASSWORD_ROL)
  await crearVinculoYActivar(adminSesion.accessToken, encuestadoEmail, 'encuestado', PASSWORD_ROL)

  const sstSesion = await loginEmpresa(sstEmail, PASSWORD_ROL, registro.idEmpresa)
  const categorias = await apiJson<{ id: string; nombre: string }[]>(
    'GET',
    '/encuestas/categorias-disponibles',
    undefined,
    sstSesion.accessToken,
  )
  if (categorias.length === 0) throw new Error('Sin categorías SST; ¿CatalogoSst__Cargar=true?')

  const creada = await apiJson<{ id: string; versionBorradorId: string }>(
    'POST',
    '/encuestas',
    {
      titulo: 'Encuesta E2E Playwright',
      instrucciones: 'Responde con sinceridad.',
      categoriaRiesgoIds: [categorias[0].id],
    },
    sstSesion.accessToken,
  )
  await apiJson(
    'POST',
    `/encuestas/${creada.id}/versiones/${creada.versionBorradorId}/publicacion`,
    undefined,
    sstSesion.accessToken,
  )

  const encuestaId = creada.id
  const empresa = { razonSocial: registro.razonSocial, rtn: registro.rtn }
  const escenario: EscenarioE2E = {
    idEmpresa: registro.idEmpresa,
    razonSocial: registro.razonSocial,
    rtn: registro.rtn,
    adminEmail,
    adminPassword: PASSWORD_E2E,
    sstEmail,
    sstPassword: PASSWORD_ROL,
    encuestadoEmail,
    encuestadoPassword: PASSWORD_ROL,
    encuestaId,
  }
  fs.writeFileSync(path.join(authDir, 'escenario.json'), JSON.stringify(escenario, null, 2))

  const encSesion = await loginEmpresa(encuestadoEmail, PASSWORD_ROL, registro.idEmpresa)
  await inyectarSesion(baseURL, adminSesion, empresa, path.join(authDir, 'admin.json'))
  await inyectarSesion(baseURL, sstSesion, empresa, path.join(authDir, 'responsable.json'))
  await inyectarSesion(baseURL, encSesion, empresa, path.join(authDir, 'encuestado.json'))
}
