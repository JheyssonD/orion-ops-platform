import { test, expect } from '@playwright/test';

test.describe('PlantAdmin: Control de Producción', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/login');
    await page.fill('input[type="email"]', 'plantadmin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');
  });

  test('debe visualizar el dashboard de analítica de órdenes', async ({ page }) => {
    // Manejo Responsivo: Abrir sidebar en móvil si es necesario
    const hamburger = page.locator('button[aria-label="Abrir menú"]');
    if (await hamburger.isVisible()) {
      await hamburger.click();
    }

    await page.click('text=Dashboard Órdenes');
    await expect(page).toHaveURL(/\/orders-dashboard/);
    await expect(page.locator('h1')).toContainText('Dashboard de Producción');
    
    // Verificar presencia de KPIs analíticos
    await expect(page.locator('text=Órdenes Totales')).toBeVisible();
    await expect(page.locator('text=WIP (En Ejecución)')).toBeVisible();
  });
});
