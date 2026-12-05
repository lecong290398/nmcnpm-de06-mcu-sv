// Nhãn hiển thị dùng chung
export const TRANG_THAI_HS = {
  DangHoc: { ten: 'Đang học', mau: 'xanh' },
  BaoLuu: { ten: 'Bảo lưu', mau: 'vang' },
  NghiHoc: { ten: 'Nghỉ học', mau: 'do' }
}

export const TRANG_THAI_LOP = {
  Nhap: { ten: 'Nháp', mau: '' },
  DangMo: { ten: 'Đang mở', mau: 'xanh' },
  TamDung: { ten: 'Tạm dừng', mau: 'vang' },
  DaDong: { ten: 'Đã đóng', mau: 'do' }
}

export const TRANG_THAI_GHI_DANH = {
  DangHoc: { ten: 'Đang học', mau: 'xanh' },
  DaNghi: { ten: 'Đã nghỉ', mau: 'do' },
  HoanThanh: { ten: 'Hoàn thành', mau: '' }
}

export const TEN_THU = { 2: 'Thứ 2', 3: 'Thứ 3', 4: 'Thứ 4', 5: 'Thứ 5', 6: 'Thứ 6', 7: 'Thứ 7', 8: 'Chủ nhật' }
export const THU_NGAN = { 2: 'T2', 3: 'T3', 4: 'T4', 5: 'T5', 6: 'T6', 7: 'T7', 8: 'CN' }

export const gio = (t) => (t || '').slice(0, 5)
export const lichNgan = (ds) => (ds || []).map(c => `${THU_NGAN[c.thu]} ${gio(c.gioBatDau)}–${gio(c.gioKetThuc)}`).join(', ')
export const ngayVN = (d) => d ? d.split('-').reverse().join('/') : ''

// Thứ theo cách đếm Việt Nam (2..8) của một ngày yyyy-mm-dd
export function thuCua(ngay) {
  const d = new Date(ngay + 'T00:00:00').getDay()
  return d === 0 ? 8 : d + 1
}

export function homNay() {
  const d = new Date()
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
}
