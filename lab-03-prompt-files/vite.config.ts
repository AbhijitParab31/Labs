/// <reference types="vitest/config" />
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// Vite runs the page on http://localhost:5173. Vitest runs the tests in a simulated browser (jsdom).
export default defineConfig({
  plugins: [react()],
  server: { port: 5173, open: true },
  test: { environment: 'jsdom', setupFiles: ['./src/setupTests.ts'] },
});
