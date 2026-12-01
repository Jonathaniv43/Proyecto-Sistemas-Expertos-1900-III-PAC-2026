import { expect, test } from '@playwright/test'
import { authPath } from './helpers/escenario'

test.describe('F3 crear riesgo', () => {
  test.use({ storageState: authPath('responsable') })

  test('responsable agrega un riesgo descrito', async ({ page }) => {
    await page.goto('/riesgos/nuevo')
    await expect(page.getByRole('heading', { name: /Agregar riesgo/i })).toBeVisible({ timeout: 20_000 })

    await page.getByRole('radio', { name: /Lo describo/i }).check()
    await page.getByLabel(/Descripción del peligro/i).fill('Piso resbaloso junto a la cafetera E2E')
    await page.getByLabel(/Actividad relacionada/i).fill('Carga de camiones en bodega E2E')
    await page.getByRole('button', { name: /Agregar a la matriz/i }).click()

    await expect(page).toHaveURL(/\/riesgos$/, { timeout: 20_000 })
    await expect(page.getByText(/quedó en la matriz/i)).toBeVisible({ timeout: 15_000 })
  })
})
