/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {
      colors: {
        'orion-slate': 'var(--bg-primary)',
        'orion-card': 'rgba(var(--bg-card-rgb), <alpha-value>)',
        'orion-cyan': 'rgba(var(--accent-rgb), <alpha-value>)',
        'orion-amber': 'rgba(var(--orion-amber-rgb), <alpha-value>)',
        'orion-danger': 'rgba(var(--orion-danger-rgb), <alpha-value>)',
        'orion-success': 'rgba(var(--orion-success-rgb), <alpha-value>)',
        'orion-border': 'rgba(var(--border-rgb), <alpha-value>)',
        'orion-text-primary': 'var(--text-primary)',
        'orion-text-secondary': 'var(--text-secondary)',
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
