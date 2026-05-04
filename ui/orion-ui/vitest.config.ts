import { defineConfig } from 'vitest/config';

export default defineConfig({
  plugins: [
    {
      name: 'angular-resources-loader',
      transform(code, id) {
        if (id.endsWith('.html')) {
          return {
            code: `export default ${JSON.stringify(code)}`,
            map: null,
          };
        }
        if (id.endsWith('.scss') || id.endsWith('.css')) {
          return {
            code: `export default ${JSON.stringify(code)}`,
            map: null,
          };
        }
      },
    },
  ],
  test: {
    globals: true,
    environment: 'jsdom',
    setupFiles: ['src/test-setup.ts'],
    include: ['src/**/*.spec.ts'],
  },
});
