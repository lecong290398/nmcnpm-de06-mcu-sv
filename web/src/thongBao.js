import { reactive } from 'vue'

// Thông báo nhỏ (toast) ở góc màn hình
export const dsThongBao = reactive([])
let dem = 0

export function thongBao(noiDung, loai = 'thanhcong') {
  const id = ++dem
  dsThongBao.push({ id, noiDung, loai })
  setTimeout(() => {
    const i = dsThongBao.findIndex(t => t.id === id)
    if (i >= 0) dsThongBao.splice(i, 1)
  }, 3500)
}

export const baoLoi = (e) => thongBao(e?.message || String(e), 'loi')
