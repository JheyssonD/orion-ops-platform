import { test, expect } from '@playwright/test';

test.describe('UI/UX Industrial Standards', () => {

  test.beforeEach(async ({ page }) => {
    await page.goto('/login');
    await page.fill('input[type="email"]', 'admin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForURL(/\/oee-dashboard/);
  });

  test('Modal should NOT close when clicking outside (Accidental Close Prevention)', async ({ page }) => {
    await page.goto('/admin/users');
    await page.click('button:has-text("NUEVO USUARIO")');
    
    // Verify modal is open
    const modal = page.locator('h2:has-text("Provisión de Usuario")');
    await expect(modal).toBeVisible();

    // Click on the backdrop (using precise coordinates outside the modal box)
    // The modal box is centered, so clicking top-left corner should be backdrop
    await page.mouse.click(10, 10);

    // Verify modal is STILL open
    await expect(modal).toBeVisible();
  });

  test('Layout should cover 100% of viewport without overflow issues', async ({ page }) => {
    const vh = await page.evaluate(() => window.innerHeight);
    const bodyHeight = await page.evaluate(() => document.body.scrollHeight);
    
    // Body should not be taller than viewport (unless we explicitly have long content)
    // In our shell, we use h-screen and overflow-hidden on the main container
    expect(bodyHeight).toBeLessThanOrEqual(vh);
  });

  test('Dropdowns should be accessible and fully visible', async ({ page }) => {
    await page.goto('/admin/users');
    await page.click('button:has-text("NUEVO USUARIO")');
    
    const roleSelect = page.locator('select[formControlName="roleId"]');
    await expect(roleSelect).toBeVisible();
    await expect(roleSelect).toBeInViewport();
  });

  test('Responsive Sidebar should adapt on Mobile', async ({ page, isMobile }) => {
    test.skip(!isMobile, 'Only for mobile');
    
    const sidebar = page.locator('aside');
    await expect(sidebar).not.toBeInViewport();
  });

  test('RFC 7807 Error Handling: Should show validation details in Toast', async ({ page }) => {
    // Intercept the API call and mock a 400 Problem Details response
    await page.route('**/api/users', route => route.fulfill({
      status: 400,
      contentType: 'application/problem+json',
      body: JSON.stringify({
        title: 'Error de Validación',
        detail: 'Uno o más campos son inválidos.',
        instance: '/api/users/provision',
        errors: {
          email: ['El correo ya está en uso'],
          password: ['La contraseña es demasiado débil']
        }
      })
    }));

    await page.goto('/admin/users');
    await page.click('button:has-text("NUEVO USUARIO")');
    await page.fill('input[type="email"]', 'duplicate@orion.com');
    await page.fill('input[type="password"]', 'password123');
    // Role and Plant are required but for this mock we just submit
    await page.selectOption('select[formControlName="plantId"]', { index: 1 });
    await page.selectOption('select[formControlName="roleId"]', { index: 1 });
    
    await page.click('button:has-text("CREAR USUARIO")');

    // Verify Toast appears with concatenated validation errors
    const toast = page.locator('.toast-card.error').first();
    await expect(toast).toBeVisible();
    await expect(toast).toContainText('El correo ya está en uso. La contraseña es demasiado débil');
    await expect(toast).toContainText('/api/users/provision');
  });
});
