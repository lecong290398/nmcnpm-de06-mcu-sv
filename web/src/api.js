// Gọi API của MCU-SV. Cookie đăng nhập được trình duyệt tự gửi kèm (cùng địa chỉ).
export class LoiApi extends Error {
  constructor(message, status) {
    super(message)
    this.status = status
  }
}

async function goi(method, url, body) {
  const res = await fetch(url, {
    method,
    credentials: 'same-origin',
    headers: body !== undefined ? { 'Content-Type': 'application/json' } : {},
    body: body !== undefined ? JSON.stringify(body) : undefined
  })
  if (res.status === 401) {
    window.dispatchEvent(new CustomEvent('het-phien'))
    throw new LoiApi('Phiên đăng nhập đã hết, vui lòng đăng nhập lại.', 401)
  }
  if (res.status === 403) throw new LoiApi('Bạn không có quyền thực hiện thao tác này.', 403)
  const text = await res.text()
  const data = text ? JSON.parse(text) : null
  if (!res.ok) throw new LoiApi(data?.loi || 'Có lỗi xảy ra, vui lòng thử lại.', res.status)
  return data
}

export const api = {
  get: (url) => goi('GET', url),
  post: (url, body = {}) => goi('POST', url, body),
  put: (url, body = {}) => goi('PUT', url, body),
  del: (url) => goi('DELETE', url)
}

// Tạo chuỗi truy vấn, bỏ các giá trị rỗng
export function query(params) {
  const q = new URLSearchParams()
  Object.entries(params).forEach(([k, v]) => { if (v !== '' && v !== null && v !== undefined) q.set(k, v) })
  const s = q.toString()
  return s ? `?${s}` : ''
}
