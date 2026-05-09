import { test, expect } from '@playwright/test';

test.describe('SystemAdmin: Gestión de Plantas', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/login');
    await page.fill('input[type="email"]', 'admin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');
  });

  test('debe permitir administrar la infraestructura global', async ({ page }) => {
    // Manejo Responsivo: Abrir sidebar en móvil si es necesario
    const hamburger = page.locator('button[aria-label="Abrir menú"]');
    if (await hamburger.isVisible()) {
      await hamburger.click();
    }
    
    await page.click('text=Gestión de Plantas');
    await expect(page).toHaveURL(/\/admin\/plants/);
    await expect(page.locator('h1')).toContainText('Gestión de Infraestructura');
    await expect(page.locator('button:has-text("+ Registrar Planta")')).toBeVisible();
  });
});
