import { test, expect } from '@playwright/test';

test.describe('PlantAdmin: Gestión de Operadores', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/login');
    await page.fill('input[type="email"]', 'plantadmin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');
  });

  test('debe permitir la gestión y provisionamiento de personal', async ({ page }) => {
    // Manejo Responsivo: Abrir sidebar en móvil si es necesario
    const hamburger = page.locator('button[aria-label="Abrir menú"]');
    if (await hamburger.isVisible()) {
      await hamburger.click();
    }

    await page.click('text=Gestión de Usuarios');
    await expect(page).toHaveURL(/\/admin\/users/);
    await expect(page.locator('h1')).toContainText('Gestión de Identidades');
    await expect(page.locator('button:has-text("+ Provisionar Usuario")')).toBeVisible();
  });
});
