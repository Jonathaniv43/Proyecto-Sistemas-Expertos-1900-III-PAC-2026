import { expect, test } from '@playwright/test'
import { authPath, leerEscenario } from './helpers/escenario'

test.describe('F4 encuesta responder', () => {
  test.use({ storageState: authPath('encuestado') })

  test('encuestado responde encuesta publicada', async ({ page }) => {
    const e = leerEscenario()
    test.skip(!e.encuestaId, 'Falta encuestaId del globalSetup')

    await page.goto(`/mis-encuestas/${e.encuestaId}`)
    await expect(page.getByText(/Encuesta E2E/i).first()).toBeVisible({ timeout: 25_000 })

    const grupos = page.locator('fieldset')
    const n = await grupos.count()
    for (let i = 0; i < n; i++) {
      const grupo = grupos.nth(i)
      const radio = grupo.getByRole('radio').first()
      if ((await radio.count()) > 0) {
        await radio.check()
        continue
      }
      const casilla = grupo.getByRole('checkbox').first()
      if ((await casilla.count()) > 0) {
        await casilla.check()
        continue
      }
      const area = grupo.locator('textarea').first()
      if ((await area.count()) > 0) await area.fill('Respuesta E2E')
    }

    await page.getByRole('button', { name: /Enviar respuestas/i }).click()
    await expect(page.getByText(/Gracias|registrada/i)).toBeVisible({ timeout: 20_000 })
  })
})
