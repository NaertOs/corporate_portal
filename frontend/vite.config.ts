import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000,
    proxy: {
      '/signin-oidc': 'http://localhost',
      '/connect': 'http://localhost',
      '/account': 'http://localhost',
      '/Identity': 'http://localhost',
    }
  }
});