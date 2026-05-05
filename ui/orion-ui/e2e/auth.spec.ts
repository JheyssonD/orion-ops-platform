import { test, expect } from '@playwright/test';

test.describe('Authentication & Layout Responsiveness', () => {
  
  test('should login successfully as SuperAdmin on Wide Screen', async ({ page }) => {
    await page.goto('/login');
    
    // Fill credentials
    await page.fill('input[type="email"]', 'admin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    
    // Verify redirection
    await expect(page).toHaveURL(/\/oee-dashboard/);
    
    // Verify Sidebar is visible on Wide Screen
    const sidebar = page.locator('aside');
    await expect(sidebar).toBeVisible();
    await expect(page.locator('text=Gestión de Plantas')).toBeVisible();
  });

  test('should have a responsive mobile layout', async ({ page, isMobile }) => {
    test.skip(!isMobile, 'This test is only for mobile viewports');
    
    await page.goto('/login');
    
    // Check login form at mobile width
    await expect(page.locator('form')).toBeVisible();
    
    await page.fill('input[type="email"]', 'admin@orion.com');
    await page.fill('input[type="password"]', 'password123');
    await page.click('button:has-text("LOGIN")');
    
    await expect(page).toHaveURL(/\/oee-dashboard/);
    
    // On mobile, the sidebar should be hidden or behind a hamburger menu
    // Assuming we use a standard responsive pattern
    const sidebar = page.locator('aside');
    await expect(sidebar).not.toBeInViewport();
  });
});
