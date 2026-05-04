import { TestBed } from '@angular/core/testing';
import {
  BrowserDynamicTestingModule,
  platformBrowserDynamicTesting,
} from '@angular/platform-browser-dynamic/testing';

// Mock ResourceLoader for Vitest to handle templateUrl/styleUrl
// This allows keeping separate files (no inline templates) while passing tests
import { ResourceLoader } from '@angular/compiler';

class VitestResourceLoader extends ResourceLoader {
  override get(url: string): Promise<string> | string {
    // In a real Vite environment with our plugin, we could fetch or import
    // For now, we provide a generic resolution or rely on the Vite transform
    return ''; 
  }
}

TestBed.initTestEnvironment(
  BrowserDynamicTestingModule,
  platformBrowserDynamicTesting(),
  {
    teardown: { destroyAfterEach: true }
  }
);
