import { test, expect } from '@playwright/test';

test.describe('PlantAdmin: Gestión Operativa de Órdenes', () => {
  test.beforeEach(async ({ page }) => {
    // Login as Plant Admin
    await page.goto('/login');
    await page.fill('input[type="email"]', 'plantadmin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');
    
    // Navigate to Orders
    await page.click('text=Órdenes de Producción');
    await expect(page).toHaveURL(/\/orders/);
  });

  test('debe crear una nueva orden de producción', async ({ page }) => {
    await page.click('button:has-text("Nueva Orden")');
    
    // Fill form
    await page.fill('input[name="orderNumber"]', `ORD-${Date.now()}`);
    await page.selectOption('select[name="productId"]', { index: 1 });
    await page.selectOption('select[name="processId"]', { index: 1 });
    await page.fill('input[name="quantity"]', '500');
    
    await page.click('button:has-text("CREAR ORDEN")');
    
    // Verify toast or list update
    await expect(page.locator('text=Planeada')).toBeVisible();
  });

  test('debe liberar una orden planeada', async ({ page }) => {
    // Select first planned order
    await page.click('text=Planeada');
    await page.click('button:has-text("LIBERAR")');
    
    // Confirm modal
    await page.click('button:has-text("CONFIRMAR LIBERACIÓN")');
    
    // Verify status change
    await expect(page.locator('text=Liberada')).toBeVisible();
  });

  test('debe cancelar una orden', async ({ page }) => {
    // Select an order
    await page.locator('.order-card').first().click();
    await page.click('button:has-text("CANCELAR")');
    
    // Confirm
    await page.click('button:has-text("SÍ, CANCELAR")');
    
    // Verify
    await expect(page.locator('text=Cancelada')).toBeVisible();
  });
});
