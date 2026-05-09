import { test, expect } from '@playwright/test';

test.describe('Order Planning & Control Tower (Hardened)', () => {
  test.beforeEach(async ({ page }) => {
    // Login
    await page.goto('/login');
    await page.fill('input[type="email"]', 'plantadmin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("ACCEDER AL SISTEMA")');
    await page.waitForURL('/oee-dashboard');
    
    // Go to Orders
    await page.click('text=Gestión de Órdenes');
  });

  test.describe('Option 1: Planning Refinement', () => {
    test('debe validar campos obligatorios y cantidades positivas', async ({ page }) => {
      await page.click('button:has-text("Crear Orden")');
      
      const submitBtn = page.locator('button:has-text("Confirmar Planificación")');
      // Verify disabled state if invalid
      await expect(submitBtn).toBeDisabled();
      
      await page.fill('input[placeholder*="OP-"]', 'TEST-VAL-001');
      await page.fill('input[type="number"]', '-5');
      await expect(submitBtn).toBeDisabled();
    });

    test('debe permitir previsualización de ruta al seleccionar proceso', async ({ page }) => {
      await page.click('button:has-text("Crear Orden")');
      
      const processSelect = page.locator('select:near(label:has-text("Hoja de Ruta"))');
      // Wait for catalogs to load
      await processSelect.locator('option').nth(1).waitFor({ state: 'attached', timeout: 10000 });
      await processSelect.selectOption({ index: 1 });
      
      // Verify preview section shows steps
      await expect(page.locator('text=Vista Previa de Ruta')).toBeVisible();
      await expect(page.locator('.w-6.h-6.bg-orion-cyan\\/10').first()).toBeVisible();
    });
  });

  test.describe('Option 2: Control Tower (List View)', () => {
    test('debe alternar entre vista Bento y vista de Tabla', async ({ page }) => {
      const toggleBtn = page.locator('button[aria-label="Toggle View"]');
      await expect(toggleBtn).toBeVisible();
      
      // Switch to List
      await toggleBtn.click();
      await expect(page.locator('table.industrial-table')).toBeVisible();
    });

    test('debe permitir selección múltiple para liberación masiva', async ({ page }) => {
      // Solo en vista de tabla
      await page.locator('button[aria-label="Toggle View"]').click();
      
      // Wait for table rows to load
      await page.locator('.table-row').first().waitFor({ state: 'visible', timeout: 10000 });
      
      const checkboxes = page.locator('input[type="checkbox"]');
      await checkboxes.nth(1).check();
      
      const bulkActionBar = page.locator('text=Órdenes Seleccionadas');
      await expect(bulkActionBar).toBeVisible();
      
      // Click Release Bulk
      const releaseBtn = page.locator('button:has-text("LIBERAR MASIVAMENTE")');
      await releaseBtn.click();
      
      // Verify selection cleared and snackbar/loading disappeared
      await expect(bulkActionBar).not.toBeVisible();
    });
  });

  test.describe('E2E Production Flow', () => {
    test('debe completar el ciclo de vida: Liberar -> Iniciar -> Completar', async ({ page }) => {
      // 1. Find a Planned Order and Open Details
      await page.click('text=Planeada'); // Filter to Planned
      const firstOrder = page.locator('.bento-card-interactive').first();
      await firstOrder.waitFor({ state: 'visible' });
      await firstOrder.click();
      
      // 2. Release
      await page.click('button:has-text("LIBERAR ORDEN")');
      await expect(page.locator('text=Liberada')).toBeVisible({ timeout: 10000 });
      
      // 3. Start Operation
      await page.click('button:has-text("INICIAR")');
      await expect(page.locator('text=En Curso')).toBeVisible();
      
      // 4. Complete Operation
      await page.click('button:has-text("COMPLETAR")');
      
      // Fill Complete Modal
      await page.fill('input[name="quantityOk"]', '100');
      await page.click('button:has-text("Finalizar Operación")');
      
      // 5. Verify Order status in list
      await page.click('text=Completada');
      await expect(page.locator('text=Completada').first()).toBeVisible();
    });

    test('debe permitir la cancelación de una orden liberada', async ({ page }) => {
      await page.click('text=Liberada');
      const order = page.locator('.bento-card-interactive').first();
      await order.click();
      
      await page.click('button:has-text("CANCELAR")');
      await page.click('button:has-text("CONFIRMAR CANCELACIÓN")');
      
      await page.click('text=Cancelada');
      await expect(page.locator('text=Cancelada').first()).toBeVisible();
    });
  });
});
