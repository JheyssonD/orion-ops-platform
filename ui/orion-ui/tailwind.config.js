/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {
      colors: {
        'orion-slate': 'var(--bg-primary)',
        'orion-card': 'rgb(var(--bg-card-rgb) / <alpha-value>)',
        'orion-cyan': 'rgb(var(--accent-rgb) / <alpha-value>)',
        'orion-amber': 'rgb(var(--orion-amber-rgb) / <alpha-value>)',
        'orion-danger': 'rgb(var(--orion-danger-rgb) / <alpha-value>)',
        'orion-success': 'rgb(var(--orion-success-rgb) / <alpha-value>)',
        'orion-border': 'rgb(var(--border-rgb) / <alpha-value>)',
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
