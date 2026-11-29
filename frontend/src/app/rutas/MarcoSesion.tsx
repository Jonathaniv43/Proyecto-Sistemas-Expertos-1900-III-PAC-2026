import { useEffect, type ReactNode } from 'react'
import { CampanaNotificaciones } from '@/features/notificaciones/components/CampanaNotificaciones'
import type { UsuarioSesion } from '@/shared/api'
import { LayoutSesion } from '@/shared/components/layout'
import { estadoMarca, logoSegunModo, useMarca } from '@/shared/marca'

/**
 * LayoutSesion con las piezas de las features: la campana, solo en sesiones de empresa (HU-117), y la marca de la
 * empresa (HU-121), que se lee al entrar y se aplica a toda la app. Al salir de la sesión vuelve el tema de Norvia.
 */
export function MarcoSesion({ usuario, children }: { usuario: UsuarioSesion; children: ReactNode }) {
  const esEmpresa = usuario.tipo === 'empresa'
  const marca = useMarca()
  const logo = esEmpresa ? logoSegunModo(marca) : null

  useEffect(() => {
    if (!esEmpresa) return
    void estadoMarca.cargar()
    return () => estadoMarca.limpiar()
  }, [esEmpresa, usuario.vinculoId])

  return (
    <LayoutSesion
      usuario={usuario}
      logo={logo && { url: logo.url, onError: () => void estadoMarca.cargar() }}
      acciones={esEmpresa && <CampanaNotificaciones />}
    >
      {children}
    </LayoutSesion>
  )
}
