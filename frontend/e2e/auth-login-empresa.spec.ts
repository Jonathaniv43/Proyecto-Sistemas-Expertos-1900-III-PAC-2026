import { expect, test } from '@playwright/test'
import { leerEscenario } from './helpers/escenario'

test.describe('F1 login empresa', () => {
  test('RTN → ?empresa= → correo → inicio', async ({ page }) => {
    const e = leerEscenario()
    await page.goto('/login')
    await page.getByLabel(/RTN/i).fill(e.rtn)
    await page.getByRole('button', { name: 'Buscar empresa' }).click()
    await expect(page.getByText(e.razonSocial)).toBeVisible({ timeout: 15_000 })
    await page.getByRole('button', { name: /Continuar a iniciar sesión/i }).click()
    await expect(page).toHaveURL(new RegExp(`/login\\?empresa=`))
    await expect(page.getByText(e.razonSocial)).toBeVisible()

    await page.getByRole('button', { name: /Continuar con correo/i }).click()
    await page.getByLabel(/^Correo/i).fill(e.adminEmail)
    await page.getByLabel(/^Contraseña/i).fill(e.adminPassword)
    await page.getByRole('button', { name: /Iniciar sesión/i }).click()

    await expect(page).toHaveURL(/\/inicio/, { timeout: 20_000 })
    await expect(page.getByRole('heading', { name: 'Inicio' })).toBeVisible()
    await expect(page.getByText(e.razonSocial).first()).toBeVisible()
  })
})
