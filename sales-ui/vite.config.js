import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [tailwindcss(), react()],
  server: {
    port: 3000,
    proxy: {
      '/api/user': {
        target: 'http://localhost:5160',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api\/user/, '/api/User')
      },
      '/api/payment': {
        target: 'http://localhost:5159',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api\/payment/, '/api/CardPayment')
      }
    }
  }
})
