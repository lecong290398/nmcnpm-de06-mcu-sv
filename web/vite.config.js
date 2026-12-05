import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

// Khi phát triển: web chạy ở cổng 5182, gọi /api được chuyển tiếp sang API ở cổng 5181.
// Khi build: kết quả được ghi vào wwwroot của McuSv.Api để chạy chung một địa chỉ.
export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5182,
    strictPort: true,
    proxy: { '/api': 'http://localhost:5181' }
  },
  build: {
    outDir: '../src/McuSv.Api/wwwroot',
    emptyOutDir: true
  }
})
