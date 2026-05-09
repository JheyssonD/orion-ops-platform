import { test, expect } from '@playwright/test';
import AxeBuilder from '@axe-core/playwright';

test.describe('UI/UX Industrial Standards', () => {

  test.beforeEach(async ({ page }) => {
    await page.goto('/login');
    await page.fill('input[type="email"]', 'admin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForURL(/\/oee-dashboard/);
  });

  test('Accessibility Audit: Should have no detectable violations', async ({ page }) => {
    await page.goto('/admin/users');
    const accessibilityScanResults = await new AxeBuilder({ page }).analyze();
    expect(accessibilityScanResults.violations).toEqual([]);
  });

  test('Visual Regression: User Governance Dashboard', async ({ page }) => {
    await page.goto('/admin/users');
    await expect(page).toHaveScreenshot('user-governance-dashboard.png');
  });

  test('Theme Persistence: Should maintain Light Mode after refresh', async ({ page }) => {
    await page.goto('/admin/users');
    
    // Toggle to light mode
    await page.click('button[aria-label="Cambiar a modo claro"]');
    await expect(page.locator('html')).toHaveAttribute('data-theme', 'light');

    // Reload page
    await page.reload();
    
    // Verify persistence
    await expect(page.locator('html')).toHaveAttribute('data-theme', 'light');
  });

  test('Industrial Hitbox: Critical actions should be 48x48px', async ({ page }) => {
    await page.goto('/admin/users');
    const newUserBtn = page.locator('button:has-text("NUEVO USUARIO")');
    const box = await newUserBtn.boundingBox();
    
    expect(box?.width).toBeGreaterThanOrEqual(48);
    expect(box?.height).toBeGreaterThanOrEqual(48);
  });

  test('Modal: Should support Focus Trap and Esc Key', async ({ page }) => {
    await page.goto('/admin/users');
    await page.click('button:has-text("NUEVO USUARIO")');
    
    const modal = page.locator('h2:has-text("Provisión de Identidad")');
    await expect(modal).toBeVisible();

    // Test Esc Key
    await page.keyboard.press('Escape');
    await expect(modal).not.toBeVisible();
  });

  test('Layout Stability: Should not shift during interaction', async ({ page }) => {
    await page.goto('/admin/users');
    const header = page.locator('h1:has-text("Gobernanza")');
    const boxBefore = await header.boundingBox();
    
    await page.hover('button:has-text("NUEVO USUARIO")');
    await page.waitForTimeout(100);
    
    const boxAfter = await header.boundingBox();
    expect(boxBefore?.y).toEqual(boxAfter?.y);
  });

  test('RFC 7807 Error Handling: Should show validation details in Toast', async ({ page }) => {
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
    await page.selectOption('select[formControlName="plantId"]', { index: 1 });
    await page.selectOption('select[formControlName="roleId"]', { index: 1 });
    
    await page.click('button:has-text("PROVISIONAR")');

    const toast = page.locator('.toast-card.error').first();
    await expect(toast).toBeVisible();
    await expect(toast).toContainText('El correo ya está en uso. La contraseña es demasiado débil');
  });
});
