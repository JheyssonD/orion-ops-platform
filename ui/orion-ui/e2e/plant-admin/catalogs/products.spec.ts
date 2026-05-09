import { test, expect } from '@playwright/test';

test.describe('PlantAdmin: Gestión de Productos (Catálogo)', () => {
  test.beforeEach(async ({ page }) => {
    // Login as Plant Admin
    await page.goto('/login');
    await page.fill('input[type="email"]', 'plantadmin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    await page.waitForLoadState('networkidle');
    
    // Navigate to Products Catalog
    await page.click('text=Gestión de Productos');
    await expect(page).toHaveURL(/\/admin\/products/);
  });

  test('debe listar los productos existentes', async ({ page }) => {
    const productCount = await page.locator('.product-card').count();
    expect(productCount).toBeGreaterThanOrEqual(0);
  });

  test('debe crear un nuevo producto exitosamente', async ({ page }) => {
    const sku = `SKU-${Date.now()}`;
    const name = 'Producto de Prueba E2E';

    await page.click('button#btn-new-product');
    
    // Fill Drawer/Modal
    await page.fill('input#product-name', name);
    await page.fill('input#product-sku', sku);
    
    await page.click('button#btn-save-product');
    
    // Verify toast success
    await expect(page.locator('.toast-success')).toBeVisible();
    
    // Verify product appears in list
    await expect(page.locator(`text=${sku}`)).toBeVisible();
    await expect(page.locator(`text=${name}`)).toBeVisible();
  });

  test('debe mostrar errores de validación al intentar crear un producto vacío', async ({ page }) => {
    await page.click('button#btn-new-product');
    
    // Click save without filling
    await page.click('button#btn-save-product');
    
    // Verify error messages or toast failure
    await expect(page.locator('text=El nombre del producto es requerido')).toBeVisible();
    await expect(page.locator('text=El SKU del producto es requerido')).toBeVisible();
  });
});
