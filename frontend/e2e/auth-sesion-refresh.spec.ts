import { expect, test } from '@playwright/test'
import { authPath } from './helpers/escenario'

test.describe('F2 sesión / refresh', () => {
  test.use({ storageState: authPath('admin') })

  test('tras recargar sigue autenticado (refresh)', async ({ page }) => {
    await page.goto('/inicio')
    await expect(page.getByRole('heading', { name: 'Inicio' })).toBeVisible({ timeout: 20_000 })

    await page.goto('/riesgos')
    await expect(page).not.toHaveURL(/\/login/)
    await expect(page.getByRole('heading', { name: 'Matriz de riesgos' })).toBeVisible({ timeout: 20_000 })

    await page.reload()
    await expect(page).not.toHaveURL(/\/login/, { timeout: 20_000 })
    await expect(page.getByRole('heading', { name: 'Matriz de riesgos' })).toBeVisible({ timeout: 20_000 })
  })
})
