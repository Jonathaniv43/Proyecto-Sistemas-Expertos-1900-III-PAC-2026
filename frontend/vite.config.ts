/// <reference types="vitest/config" />
import { fileURLToPath, URL } from 'node:url'
import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd())

  return {
    plugins: [react(), tailwindcss()],
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    server: {
      // En desarrollo, /api va a la API local: mismo origen para el navegador, sin CORS.
      proxy: {
        '/api': {
          target: env.VITE_API_PROXY || 'http://localhost:5167',
          changeOrigin: true,
        },
      },
    },
    preview: {
      // E2E: bundle con baseURL `/api`; el proxy evita CORS en Playwright (véase Norvia.E2E).
      proxy: {
        '/api': {
          target: env.VITE_API_PROXY || 'http://127.0.0.1:5167',
          changeOrigin: true,
        },
      },
    },
    test: {
      environment: 'jsdom',
      // Todas las unitarias viven en src/test/ (no junto al código de producción).
      include: ['src/test/**/*.test.ts'],
      setupFiles: ['./src/test/setup.ts'],
    },
  }
})
