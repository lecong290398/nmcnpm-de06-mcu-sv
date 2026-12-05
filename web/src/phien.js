import { reactive } from 'vue'
import { api } from './api'

// Trạng thái đăng nhập dùng chung cho toàn ứng dụng
export const phien = reactive({ nguoiDung: null, daTai: false })

export const TEN_VAI_TRO = { QuanTri: 'Quản trị', GiaoVien: 'Giáo viên', HocSinh: 'Học sinh' }

export async function taiPhien() {
  try {
    phien.nguoiDung = await api.get('/api/xac-thuc/toi')
  } catch {
    phien.nguoiDung = null
  }
  phien.daTai = true
}

export async function dangNhap(tenDangNhap, matKhau) {
  phien.nguoiDung = await api.post('/api/xac-thuc/dang-nhap', { tenDangNhap, matKhau })
}

export async function dangXuat() {
  try { await api.post('/api/xac-thuc/dang-xuat') } catch { /* bỏ qua */ }
  phien.nguoiDung = null
}

export function coVaiTro(...vaiTro) {
  return !!phien.nguoiDung && vaiTro.includes(phien.nguoiDung.vaiTro)
}
