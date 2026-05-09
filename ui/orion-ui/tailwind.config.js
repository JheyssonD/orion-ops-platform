/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {
      colors: {
        'orion-slate': 'var(--bg-primary)',
        'orion-card': 'var(--bg-card)',
        'orion-cyan': 'var(--accent)',
        'orion-amber': 'var(--orion-amber)',
        'orion-danger': 'var(--orion-danger)',
        'orion-success': 'var(--orion-success)',
        'orion-border': 'var(--border-color)',
        'slate': {
          '100': 'var(--text-primary)',
          '500': 'var(--text-secondary)',
        }
      },
      fontFamily: {
        'sans': ['Inter', 'system-ui', 'sans-serif'],
      },
      boxShadow: {
        'industrial': 'var(--shadow-sm)',
      }
    },
  },
  plugins: [],
}
