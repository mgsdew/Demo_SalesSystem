import { defineConfig } from 'vite'
import { loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

// https://vitejs.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, '.', '')

  return {
    plugins: [tailwindcss(), react()],
    server: {
      port: 3000,
      proxy: {
        '/api/user': {
          target: env.VITE_USER_API_URL,
          changeOrigin: true,
          rewrite: (path) => path.replace(/^\/api\/user/, '/api/User')
        },
        '/api/payment': {
          target: env.VITE_PAYMENT_API_URL,
          changeOrigin: true,
          rewrite: (path) => path.replace(/^\/api\/payment/, '/api/CardPayment')
        }
      }
    }
  }
})
