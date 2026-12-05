import { createRouter, createWebHistory } from 'vue-router'
import { phien, taiPhien } from './phien'

// Mỗi trang khai báo vai trò được vào (meta.vaiTro). Menu cũng lấy từ danh sách này.
export const routes = [
  { path: '/dang-nhap', component: () => import('./views/DangNhap.vue'), meta: { congKhai: true, tieuDe: 'Đăng nhập' } },
  { path: '/', component: () => import('./views/TongQuan.vue'), meta: { tieuDe: 'Tổng quan', menu: 'Tổng quan', icon: 'nha', vaiTro: ['QuanTri', 'GiaoVien', 'HocSinh'] } },
  { path: '/hoc-sinh', component: () => import('./views/HocSinh.vue'), meta: { tieuDe: 'Hồ sơ học sinh', menu: 'Học sinh', icon: 'hocsinh', vaiTro: ['QuanTri'] } },
  { path: '/lop-hoc', component: () => import('./views/LopHoc.vue'), meta: { tieuDe: 'Lớp học', menu: 'Lớp học', icon: 'lop', vaiTro: ['QuanTri', 'GiaoVien'] } },
  { path: '/lop-hoc/:id', component: () => import('./views/LopChiTiet.vue'), meta: { tieuDe: 'Chi tiết lớp học', vaiTro: ['QuanTri', 'GiaoVien'], menuCha: '/lop-hoc' } },
  { path: '/diem-danh', component: () => import('./views/DiemDanh.vue'), meta: { tieuDe: 'Điểm danh', menu: 'Điểm danh', icon: 'diemdanh', vaiTro: ['QuanTri', 'GiaoVien'] } },
  { path: '/bao-cao', component: () => import('./views/BaoCao.vue'), meta: { tieuDe: 'Báo cáo chuyên cần', menu: 'Báo cáo', icon: 'baocao', vaiTro: ['QuanTri', 'GiaoVien'] } },
  { path: '/nhat-ky', component: () => import('./views/NhatKy.vue'), meta: { tieuDe: 'Nhật ký thao tác', menu: 'Nhật ký', icon: 'nhatky', vaiTro: ['QuanTri'] } },
  { path: '/:pathMatch(.*)*', component: () => import('./views/KhongTimThay.vue'), meta: { tieuDe: 'Không tìm thấy', vaiTro: ['QuanTri', 'GiaoVien', 'HocSinh'] } }
]

const router = createRouter({ history: createWebHistory(), routes })

router.beforeEach(async (to) => {
  if (!phien.daTai) await taiPhien()
  if (to.meta.congKhai) return phien.nguoiDung && to.path === '/dang-nhap' ? '/' : true
  if (!phien.nguoiDung) return { path: '/dang-nhap', query: { tiepTheo: to.fullPath } }
  if (to.meta.vaiTro && !to.meta.vaiTro.includes(phien.nguoiDung.vaiTro)) return '/'
  return true
})

router.afterEach((to) => { document.title = `${to.meta.tieuDe || 'MCU-SV'} · MCU-SV` })

export default router
