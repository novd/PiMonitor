/** @type {import('tailwindcss').Config} */
export default {
  content: ['./src/**/*.{html,js,svelte,ts}'],
  theme: {
    extend: {
      boxShadow: {
        panel: '0 16px 40px rgba(0,0,0,.45)',
        glow: '0 0 0 1px rgba(255,214,10,.35), 0 0 64px rgba(255,214,10,.18)'
      },
      borderRadius: { xl2: '1.25rem' }
    }
  },
  plugins: []
};
