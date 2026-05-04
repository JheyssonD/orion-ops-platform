/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {
      colors: {
        'orion-slate': '#0f172a',
        'orion-cyan': '#06b6d4',
        'orion-amber': '#f59e0b',
        'orion-danger': '#ef4444',
        'orion-success': '#10b981',
      },
      fontFamily: {
        'sans': ['Inter', 'system-ui', 'sans-serif'],
      },
    },
  },
  plugins: [],
}
