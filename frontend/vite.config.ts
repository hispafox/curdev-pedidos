import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// La API va por HTTPS con el certificado de desarrollo de .NET
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'https://localhost:5001',
        changeOrigin: true,
        secure: false
      }
    }
  }
})
