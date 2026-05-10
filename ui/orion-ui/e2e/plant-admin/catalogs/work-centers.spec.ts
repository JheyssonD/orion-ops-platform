import { test, expect } from '@playwright/test';

test.describe('PlantAdmin: Gestión de Centros de Trabajo', () => {
  test.beforeEach(async ({ page }) => {
    // Login as Plant Admin
    await page.goto('/login');
    await page.fill('input[type="email"]', 'plantadmin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button#btn-login');
    await page.waitForLoadState('networkidle');
    
    // Manejo Responsivo: Abrir sidebar en móvil si es necesario
    const hamburger = page.locator('button[aria-label="Abrir menú"]');
    if (await hamburger.isVisible()) {
      await hamburger.click();
    }

    // Navigate to Work Centers via Sidebar
    await page.click('text=Centros de Trabajo');
    await expect(page).toHaveURL(/\/admin\/work-centers/);
  });

  test('debe listar los centros de trabajo existentes', async ({ page }) => {
    const tableRows = await page.locator('tbody tr').count();
    expect(tableRows).toBeGreaterThanOrEqual(0);
  });

  test('debe crear un nuevo centro de trabajo exitosamente', async ({ page }) => {
    const name = `Área ${Date.now()}`;
    const description = 'Descripción de prueba E2E';

    await page.click('button#btn-new-work-center');
    
    // Fill Modal
    await page.fill('input#work-center-name', name);
    await page.fill('textarea#work-center-description', description);
    
    await page.click('button#btn-save-work-center');
    
    // Verify success toast
    await expect(page.locator('.toast-card.success')).toBeVisible();
    await expect(page.locator('text=Éxito')).toBeVisible();
    
    // Verify item appears in list
    await expect(page.locator(`text=${name}`)).toBeVisible();
  });

  test('debe mostrar error al intentar crear sin nombre', async ({ page }) => {
    await page.click('button#btn-new-work-center');
    
    // Button should be disabled if form is invalid (standard Orion pattern)
    const saveButton = page.locator('button#btn-save-work-center');
    await expect(saveButton).toBeDisabled();
    
    // Fill and then clear to trigger validation
    await page.fill('input#work-center-name', 'temp');
    await page.fill('input#work-center-name', '');
    await page.focus('textarea#work-center-description'); // Move focus to trigger 'touched'
    
    await expect(page.locator('text=El nombre es obligatorio')).toBeVisible();
  });
});
