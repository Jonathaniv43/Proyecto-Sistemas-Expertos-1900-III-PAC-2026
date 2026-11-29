import { createBrowserRouter, Navigate } from 'react-router-dom'
import { LoginPage } from '@/features/auth/pages/LoginPage'
import { MicrosoftCallbackPage } from '@/features/auth/pages/MicrosoftCallbackPage'
import { LoginPlataformaPage } from '@/features/auth/pages/LoginPlataformaPage'
import { RestablecerContrasenaPage } from '@/features/auth/pages/RestablecerContrasenaPage'
import { SolicitarCambioContrasenaPage } from '@/features/auth/pages/SolicitarCambioContrasenaPage'
import { VerificarCuentaPage } from '@/features/auth/pages/VerificarCuentaPage'
import { ColorLogoPage } from '@/features/empresas/pages/ColorLogoPage'
import { PerfilEmpresaPage } from '@/features/empresas/pages/PerfilEmpresaPage'
import { EmpresasRegistradasPage } from '@/features/empresas/pages/EmpresasRegistradasPage'
import { RegistroEmpresaPage } from '@/features/empresas/pages/RegistroEmpresaPage'
import { InicioPage } from '@/features/inicio/pages/InicioPage'
import { PanelPage } from '@/features/panel/pages/PanelPage'
import { CompararEncuestasPage } from '@/features/encuestas/pages/CompararEncuestasPage'
import { EncuestaPage } from '@/features/encuestas/pages/EncuestaPage'
import { EncuestasPage } from '@/features/encuestas/pages/EncuestasPage'
import { HistorialEncuestasPage } from '@/features/encuestas/pages/HistorialEncuestasPage'
import { MisEncuestasPage } from '@/features/encuestas/pages/MisEncuestasPage'
import { ResponderEncuestaPage } from '@/features/encuestas/pages/ResponderEncuestaPage'
import { ResultadosEncuestaPage } from '@/features/encuestas/pages/ResultadosEncuestaPage'
import { NuevaEncuestaPage } from '@/features/encuestas/pages/NuevaEncuestaPage'
import { LandingPage } from '@/features/landing/pages/LandingPage'
import { CatalogosLayout } from '@/features/catalogos/components/CatalogosLayout'
import { CategoriasPage } from '@/features/catalogos/pages/CategoriasPage'
import { DocumentoPage } from '@/features/catalogos/pages/DocumentoPage'
import { DocumentosPage } from '@/features/catalogos/pages/DocumentosPage'
import { PeligroPage } from '@/features/catalogos/pages/PeligroPage'
import { PeligrosPage } from '@/features/catalogos/pages/PeligrosPage'
import { PreguntaPage } from '@/features/catalogos/pages/PreguntaPage'
import { PreguntasPage } from '@/features/catalogos/pages/PreguntasPage'
import { RubrosPage } from '@/features/catalogos/pages/RubrosPage'
import { DocumentoPage as DocumentoEmpresaPage } from '@/features/documentos/pages/DocumentoPage'
import { DocumentosPage as DocumentosEmpresaPage } from '@/features/documentos/pages/DocumentosPage'
import { DocumentoVigentePage } from '@/features/documentos/pages/DocumentoVigentePage'
import { DocumentosVigentesPage } from '@/features/documentos/pages/DocumentosVigentesPage'
import { AuditoriaPage } from '@/features/auditoria/pages/AuditoriaPage'
import { EditarBorradorPage } from '@/features/documentos/pages/EditarBorradorPage'
import { GenerarDocumentoPage } from '@/features/documentos/pages/GenerarDocumentoPage'
import { ImprimirVigentesPage } from '@/features/documentos/pages/ImprimirVigentesPage'
import { VersionDocumentoPage } from '@/features/documentos/pages/VersionDocumentoPage'
import { EstadisticasEventosPage } from '@/features/eventos/pages/EstadisticasEventosPage'
import { EventoPage } from '@/features/eventos/pages/EventoPage'
import { EventosPage } from '@/features/eventos/pages/EventosPage'
import { ReportarEventoPage } from '@/features/eventos/pages/ReportarEventoPage'
import { MisTareasPage } from '@/features/plan/pages/MisTareasPage'
import { NotificacionesPage } from '@/features/notificaciones/pages/NotificacionesPage'
import { NuevaTareaPage } from '@/features/plan/pages/NuevaTareaPage'
import { PlanTrabajoPage } from '@/features/plan/pages/PlanTrabajoPage'
import { TareaPage } from '@/features/plan/pages/TareaPage'
import { ImprimirMatrizPage } from '@/features/riesgos/pages/ImprimirMatrizPage'
import { NuevoRiesgoPage } from '@/features/riesgos/pages/NuevoRiesgoPage'
import { RiesgoPage } from '@/features/riesgos/pages/RiesgoPage'
import { RiesgosPage } from '@/features/riesgos/pages/RiesgosPage'
import { AgregarEncuestadosPage } from '@/features/vinculos/pages/AgregarEncuestadosPage'
import { AgregarPersonaPage } from '@/features/vinculos/pages/AgregarPersonaPage'
import { MiFichaPage } from '@/features/vinculos/pages/MiFichaPage'
import { PersonasPage } from '@/features/vinculos/pages/PersonasPage'
import { AppLayout } from '@/shared/components/AppLayout'
import { ErrorInesperado } from '@/shared/components/ErrorInesperado'
import { LayoutPublico } from '@/shared/components/layout'
import { registrarHistorial } from '@/shared/components/ui/historialVolver'
import { ROLES, ROLES_EMPRESA, ROLES_GESTION, ROLES_PLATAFORMA, ROLES_TAREAS } from '@/shared/sesion'
import { RequiereRol } from './rutas/RequiereRol'
import { RutaNoEncontrada } from './rutas/RutaNoEncontrada'
import { RutaPrivada } from './rutas/RutaPrivada'
import { SoloSinSesion } from './rutas/SoloSinSesion'

/**
 * Rutas de la app. Solo app/ importa páginas de las features.
 *
 * Layouts (design-system.md § Layouts y navegación): las públicas van en LayoutPublico; las privadas, en el layout
 * de sesión que pone RutaPrivada (menú del rol). Cada pantalla nueva se agrega también a shared/navegacion/pantallas.ts.
 *
 * - Públicas: landing.
 * - SoloSinSesion: login, registro de empresa y activación de cuenta (con sesión activa redirige).
 * - RutaPrivada: requieren sesión; sin ella llevan al login.
 * - RutaNoEncontrada: el 404, en el layout de la sesión si la hay.
 * - RequiereRol (./rutas/RequiereRol, dentro de RutaPrivada): solo para ciertos roles, p. ej.
 *   { element: <RequiereRol roles={ROLES_GESTION} />, children: [{ path: 'personas', element: <PersonasPage /> }] }
 */
export const router = createBrowserRouter([
  {
    element: <AppLayout />,
    errorElement: <ErrorInesperado />,
    children: [
      // La landing usa su propia barra y franjas de borde a borde: es la excepción del layout público (design-system.md § Landing).
      { index: true, element: <LandingPage /> },
      {
        element: <LayoutPublico />,
        children: [
          // HU-022: el enlace del correo; funciona con o sin sesión.
          { path: 'restablecer-contrasena', element: <RestablecerContrasenaPage /> },
          {
            element: <SoloSinSesion />,
            children: [
              { path: 'login', element: <LoginPage /> },
              { path: 'plataforma', element: <LoginPlataformaPage /> },
              { path: 'registro', element: <RegistroEmpresaPage /> },
              // D29, HU-119/120: retorno de Microsoft (OAuth con PKCE).
              { path: 'auth/microsoft/callback', element: <MicrosoftCallbackPage /> },
              { path: 'verificar-cuenta', element: <VerificarCuentaPage /> },
              { path: 'recuperar-contrasena', element: <SolicitarCambioContrasenaPage /> },
            ],
          },
        ],
      },
      {
        element: <RutaPrivada />,
        children: [
          { path: 'inicio', element: <InicioPage /> },
          { path: 'cuenta/contrasena', element: <SolicitarCambioContrasenaPage /> },
          {
            element: <RequiereRol roles={[ROLES.adminEmpresa]} />,
            children: [
              { path: 'personas', element: <PersonasPage /> },
              { path: 'personas/nueva', element: <AgregarPersonaPage /> },
              { path: 'personas/encuestados', element: <AgregarEncuestadosPage /> },
              { path: 'personas/:id', element: <MiFichaPage /> },
              // HU-121: color y logo de la empresa (nivel 2 del perfil).
              { path: 'empresa/apariencia', element: <ColorLogoPage /> },
            ],
          },
          {
            element: <RequiereRol roles={ROLES_EMPRESA} />,
            children: [
              { path: 'cuenta', element: <MiFichaPage /> },
              { path: 'mis-encuestas', element: <MisEncuestasPage /> },
              { path: 'mis-encuestas/:id', element: <ResponderEncuestaPage /> },
              // HU-117: la bandeja propia (RN-79).
              { path: 'notificaciones', element: <NotificacionesPage /> },
              // HU-074: los documentos vigentes, para todas las personas de la empresa.
              { path: 'documentos-vigentes', element: <DocumentosVigentesPage /> },
              { path: 'documentos-vigentes/:id', element: <DocumentoVigentePage /> },
              // HU-047: cualquier persona de la empresa reporta, de forma anónima.
              { path: 'eventos/reportar', element: <ReportarEventoPage /> },
            ],
          },
          {
            // HU-023 y HU-024: catálogos y consulta de empresas de la plataforma (staff de Norvia).
            element: <RequiereRol roles={ROLES_PLATAFORMA} />,
            children: [
              { path: 'empresas', element: <EmpresasRegistradasPage /> },
              {
                // Las listas del área llevan su encabezado y la navegación de sección (design-system.md § Navegación de sección).
                path: 'catalogos',
                element: <CatalogosLayout />,
                children: [
                  { index: true, element: <Navigate to="categorias" replace /> },
                  { path: 'categorias', element: <CategoriasPage /> },
                  { path: 'preguntas', element: <PreguntasPage /> },
                  { path: 'peligros', element: <PeligrosPage /> },
                  { path: 'rubros', element: <RubrosPage /> },
                  { path: 'documentos', element: <DocumentosPage /> },
                ],
              },
              // Los detalles y formularios son nivel 2: su propio título y "Volver", sin el encabezado del área.
              { path: 'catalogos/preguntas/nueva', element: <PreguntaPage /> },
              { path: 'catalogos/preguntas/:id', element: <PreguntaPage /> },
              { path: 'catalogos/peligros/:id', element: <PeligroPage /> },
              { path: 'catalogos/documentos/nuevo', element: <DocumentoPage /> },
              { path: 'catalogos/documentos/:id', element: <DocumentoPage /> },
            ],
          },
          {
            element: <RequiereRol roles={ROLES_TAREAS} />,
            children: [{ path: 'mis-tareas', element: <MisTareasPage /> }],
          },
          {
            element: <RequiereRol roles={ROLES_GESTION} />,
            children: [
              { path: 'empresa', element: <PerfilEmpresaPage /> },
              { path: 'panel', element: <PanelPage /> },
              { path: 'riesgos', element: <RiesgosPage /> },
              { path: 'riesgos/nuevo', element: <NuevoRiesgoPage /> },
              { path: 'riesgos/imprimir', element: <ImprimirMatrizPage /> },
              { path: 'riesgos/:id', element: <RiesgoPage /> },
              { path: 'plan-de-trabajo', element: <PlanTrabajoPage /> },
              { path: 'eventos', element: <EventosPage /> },
              { path: 'eventos/estadisticas', element: <EstadisticasEventosPage /> },
              { path: 'eventos/:id', element: <EventoPage /> },
              { path: 'plan-de-trabajo/nueva', element: <NuevaTareaPage /> },
              { path: 'plan-de-trabajo/:id', element: <TareaPage /> },
              { path: 'encuestas', element: <EncuestasPage /> },
              { path: 'encuestas/nueva', element: <NuevaEncuestaPage /> },
              { path: 'encuestas/historial', element: <HistorialEncuestasPage /> },
              { path: 'encuestas/comparar', element: <CompararEncuestasPage /> },
              { path: 'encuestas/:id', element: <EncuestaPage /> },
              { path: 'encuestas/:id/resultados', element: <ResultadosEncuestaPage /> },
              // HU-070 y HU-073: políticas, procedimientos y sus versiones; el admin consulta.
              { path: 'documentos', element: <DocumentosEmpresaPage /> },
              // HU-076: las vigentes juntas para imprimir; admin y Responsable SST.
              { path: 'documentos/imprimir', element: <ImprimirVigentesPage /> },
              { path: 'documentos/:id', element: <DocumentoEmpresaPage /> },
              // HU-099: registro inalterable de acciones; solo gestión.
              { path: 'auditoria', element: <AuditoriaPage /> },
              { path: 'documentos/:id/versiones/:versionId', element: <VersionDocumentoPage /> },
            ],
          },
          {
            // HU-070 y HU-071: solo el Responsable SST genera documentos y edita el borrador.
            element: <RequiereRol roles={[ROLES.responsableSst]} />,
            children: [
              { path: 'documentos/generar', element: <GenerarDocumentoPage /> },
              { path: 'documentos/:id/editar', element: <EditarBorradorPage /> },
            ],
          },
        ],
      },
      { path: '*', element: <RutaNoEncontrada /> },
    ],
  },
])

// "Volver" regresa a la pantalla anterior: se registra de dónde se llegó a cada entrada del historial.
registrarHistorial(router)
