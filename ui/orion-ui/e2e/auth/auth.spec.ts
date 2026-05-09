import { test, expect } from '@playwright/test';

/**
 * Suite E2E: Flujos de Autenticación
 * Cubre los flujos positivos y negativos del sistema de login.
 * DME §11 — Testing Strategy: auth failures, redirect, token handling.
 */
test.describe('Auth: Flujos de Autenticación', () => {

  test.beforeEach(async ({ page }) => {
    // Asegurarse de partir de un estado limpio (sin sesión)
    await page.goto('/login');
  });

  // ─── Flujos Positivos ────────────────────────────────────────────────────

  test('SystemAdmin puede iniciar sesión y es redirigido al dashboard', async ({ page }) => {
    await page.fill('input[type="email"]', 'admin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');

    await expect(page).toHaveURL(/\/oee-dashboard/);
    await expect(page.locator('nav')).toBeVisible();
  });

  test('PlantAdmin puede iniciar sesión y solo ve menú de su rol', async ({ page }) => {
    await page.fill('input[type="email"]', 'plantadmin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');

    await expect(page).toHaveURL(/\/oee-dashboard/);
    // Debe VER gestión de usuarios (su responsabilidad)
    await expect(page.locator('nav a[href="/admin/users"]')).toBeVisible();
    // NO debe VER gestión de plantas (responsabilidad del SystemAdmin)
    await expect(page.locator('nav a[href="/admin/plants"]')).not.toBeVisible();
  });

  // ─── Flujos Negativos ────────────────────────────────────────────────────

  test('Login con contraseña incorrecta muestra error y permanece en /login', async ({ page }) => {
    await page.fill('input[type="email"]', 'admin@orion.com');
    await page.fill('input[type="password"]', 'contraseña_incorrecta');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');

    // Debe seguir en /login
    await expect(page).toHaveURL(/\/login/);
    // Debe mostrar mensaje de error
    await expect(page.locator('text=Authentication failed')).toBeVisible();
  });

  test('Acceder a ruta protegida sin sesión redirige a /login', async ({ page }) => {
    // Intentar acceder directo a una ruta protegida sin autenticarse
    await page.goto('/oee-dashboard');
    await page.waitForLoadState('networkidle');

    await expect(page).toHaveURL(/\/login/);
  });

  test('SystemAdmin no puede acceder a /admin/plants si es PlantAdmin', async ({ page }) => {
    // Login como PlantAdmin
    await page.fill('input[type="email"]', 'plantadmin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');

    // Intentar navegar directamente a la ruta de SystemAdmin
    await page.goto('/admin/plants');
    await page.waitForLoadState('networkidle');

    // RoleGuard debe redirigir al dashboard principal
    await expect(page).toHaveURL(/\/oee-dashboard/);
    await expect(page).not.toHaveURL(/\/admin\/plants/);
  });

  test('El usuario puede cerrar sesión y es redirigido a /login', async ({ page }) => {
    // Login
    await page.fill('input[type="email"]', 'admin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');
    await expect(page).toHaveURL(/\/oee-dashboard/);

    // Logout — el botón está en el sidebar (abrir en móvil si es necesario)
    const hamburger = page.locator('button[aria-label="Abrir menú"]');
    if (await hamburger.isVisible()) {
      await hamburger.click();
    }
    await page.click('button[aria-label="Cerrar Sesión"]');
    await page.waitForLoadState('networkidle');

    await expect(page).toHaveURL(/\/login/);
  });
});
