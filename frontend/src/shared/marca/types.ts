/** Logo vigente de la empresa (HU-121). La URL es prefirmada y vence en minutos (RN-91). */
export interface LogoEmpresa {
  archivoId: string
  url: string
  nombreOriginal: string
  tamanoBytes: number
}

/** Color y logos de la empresa (D31). `colorMarca` null = tema de Norvia. */
export interface MarcaEmpresa {
  colorMarca: string | null
  logoClaro: LogoEmpresa | null
  logoOscuro: LogoEmpresa | null
}

export type TipoLogo = 'logo_claro' | 'logo_oscuro'

export const MARCA_NORVIA_VACIA: MarcaEmpresa = { colorMarca: null, logoClaro: null, logoOscuro: null }
