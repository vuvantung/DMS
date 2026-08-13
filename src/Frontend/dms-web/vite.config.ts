import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': {
        // Prefer HTTP so Set-Cookie is not forced Secure via the TLS hop.
        target: 'http://localhost:5293',
        changeOrigin: true,
        secure: false,
      },
    },
  },
})
