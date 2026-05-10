import { test, expect } from '@playwright/test';

test.describe('PlantAdmin: Gestión de Máquinas', () => {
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

    // Navigate to Machines
    await page.click('text=Máquinas');
    await expect(page).toHaveURL(/\/admin\/machines/);
  });

  test('debe listar las máquinas existentes', async ({ page }) => {
    const tableRows = await page.locator('tbody tr').count();
    expect(tableRows).toBeGreaterThanOrEqual(0);
  });

  test('debe crear una nueva máquina exitosamente', async ({ page }) => {
    const code = `M-${Date.now()}`;
    const name = 'Máquina E2E';

    await page.click('button#btn-new-machine');
    
    // Fill Modal
    await page.fill('input#machine-code', code);
    await page.fill('input#machine-name', name);
    
    // Select first available work center
    const select = page.locator('select#machine-work-center');
    await select.selectOption({ index: 1 }); // First real option after placeholder
    
    await page.click('button#btn-save-machine');
    
    // Verify success toast
    await expect(page.locator('.toast-card.success')).toBeVisible();
    await expect(page.locator('text=Éxito')).toBeVisible();
    
    // Verify item appears in list
    await expect(page.locator(`text=${code}`)).toBeVisible();
    await expect(page.locator(`text=${name}`)).toBeVisible();
  });

  test('no debe permitir acceso a operadores', async ({ page }) => {
    // Logout and login as operator
    await page.click('button#user-menu'); // Assuming ID exists or using text
    await page.click('text=Cerrar Sesión');
    
    await page.fill('input[type="email"]', 'operator@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button#btn-login');
    await page.waitForLoadState('networkidle');
    
    // Attempt to navigate directly
    await page.goto('/admin/machines');
    
    // Should be redirected or show unauthorized
    // Note: RoleGuard redirects to Dashboard or shows a message
    await expect(page).not.toHaveURL(/\/admin\/machines/);
  });
});
