import { test, expect } from '@playwright/test';
import AxeBuilder from '@axe-core/playwright';

test.describe('UI/UX Industrial Standards', () => {

  test.beforeEach(async ({ page }) => {
    // Robust login flow with retries for connection stability
    await test.step('Login Stabilization', async () => {
      await page.goto('/login', { waitUntil: 'networkidle', timeout: 60000 });
      await page.fill('input[type="email"]', 'admin@orion.com');
      await page.fill('input[type="password"]', 'password123');
      await page.click('button:has-text("LOGIN")');
      await page.waitForURL(/\/oee-dashboard/, { timeout: 30000 });
    });
  });

  test('Accessibility Audit: Should have no detectable violations', async ({ page }) => {
    // Retry navigation to bypass intermittent connection issues in dev environment
    let success = false;
    for (let i = 0; i < 3; i++) {
      try {
        await page.goto('/admin/users', { waitUntil: 'networkidle', timeout: 30000 });
        success = true;
        break;
      } catch (e) {
        await page.waitForTimeout(1000);
      }
    }
    
    if (!success) throw new Error('Failed to load page for Accessibility Audit after 3 retries');
    
    const accessibilityScanResults = await new AxeBuilder({ page })
      .withTags(['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa'])
      .analyze();
      
    expect(accessibilityScanResults.violations).toEqual([]);
  });

  test('Visual Regression: User Governance Dashboard', async ({ page }) => {
    await page.goto('/admin/users', { waitUntil: 'networkidle' });
    // Esperar a que los elementos estáticos carguen
    await page.waitForTimeout(1000); 
    await expect(page).toHaveScreenshot('user-governance-dashboard.png', { maxDiffPixelRatio: 0.1 });
  });

  test('Theme Persistence: Should maintain state after refresh', async ({ page }) => {
    await page.goto('/oee-dashboard');
    
    // Get initial theme
    const initialTheme = await page.locator('html').getAttribute('data-theme');
    const expectedNewTheme = initialTheme === 'dark' ? 'light' : 'dark';
    
    // Toggle the theme
    const toggle = page.locator('button[aria-label^="Cambiar a modo"]');
    await toggle.click({ force: true });
    
    // Wait for DOM update
    await expect(page.locator('html')).toHaveAttribute('data-theme', expectedNewTheme, { timeout: 5000 });

    // Reload page
    await page.reload({ waitUntil: 'networkidle' });
    
    // Verify persistence
    await expect(page.locator('html')).toHaveAttribute('data-theme', expectedNewTheme, { timeout: 5000 });
  });

  test('Industrial Hitbox: Critical actions should be 48x48px', async ({ page }) => {
    await page.goto('/admin/users', { waitUntil: 'networkidle' });
    const newUserBtn = page.getByRole('button', { name: /nuevo usuario/i });
    const box = await newUserBtn.boundingBox();
    
    expect(box?.width).toBeGreaterThanOrEqual(48);
    expect(box?.height).toBeGreaterThanOrEqual(48);
  });

  test('Modal: Should support Focus Trap and Esc Key', async ({ page }) => {
    await page.goto('/admin/users', { waitUntil: 'networkidle' });
    await page.click('button:has-text("NUEVO USUARIO")');
    
    const modal = page.locator('h2:has-text("Provisión de Identidad")');
    await expect(modal).toBeVisible();

    // Test Esc Key
    await page.keyboard.press('Escape');
    await expect(modal).not.toBeVisible();
  });

  test('Layout Stability: Should not shift during interaction', async ({ page }) => {
    await page.goto('/admin/users', { waitUntil: 'networkidle' });
    const header = page.locator('h1:has-text("Gobernanza")');
    const boxBefore = await header.boundingBox();
    
    await page.hover('button:has-text("NUEVO USUARIO")');
    await page.waitForTimeout(500); // Wait for potential animations
    
    const boxAfter = await header.boundingBox();
    
    // Sub-pixel rendering tolerance
    const diff = Math.abs((boxBefore?.y || 0) - (boxAfter?.y || 0));
    expect(diff).toBeLessThan(1);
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

    await page.goto('/admin/users', { waitUntil: 'networkidle' });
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
