<script setup>
import { reactive, ref } from 'vue'
import { api } from '../api'
import { thongBao } from '../thongBao'
import HopThoai from './HopThoai.vue'

const props = defineProps({ hocSinh: Object })   // null = thêm mới
const emit = defineEmits(['dong', 'daLuu'])

const f = reactive({
  hoTen: props.hocSinh?.hoTen ?? '',
  ngaySinh: props.hocSinh?.ngaySinh ?? '',
  gioiTinh: props.hocSinh?.gioiTinh ?? '',
  khoi: props.hocSinh?.khoi ?? 10,
  truongHoc: props.hocSinh?.truongHoc ?? '',
  soDienThoai: props.hocSinh?.soDienThoai ?? '',
  tenPhuHuynh: props.hocSinh?.tenPhuHuynh ?? '',
  sdtPhuHuynh: props.hocSinh?.sdtPhuHuynh ?? '',
  trangThai: props.hocSinh?.trangThai ?? 'DangHoc',
  taoTaiKhoan: false
})
const loiTruong = reactive({})
const loi = ref('')
const dangLuu = ref(false)
const SDT = /^0\d{9}$/

// Kiểm tra ngay trên trình duyệt; máy chủ vẫn kiểm tra lại lần nữa
function kiemTra() {
  Object.keys(loiTruong).forEach(k => delete loiTruong[k])
  if (f.hoTen.trim().length < 2) loiTruong.hoTen = 'Họ tên phải có ít nhất 2 ký tự.'
  if (!f.sdtPhuHuynh.trim()) loiTruong.sdtPhuHuynh = 'Vui lòng nhập số điện thoại phụ huynh.'
  else if (!SDT.test(f.sdtPhuHuynh.trim())) loiTruong.sdtPhuHuynh = 'Gồm 10 chữ số, bắt đầu bằng 0.'
  if (f.soDienThoai.trim() && !SDT.test(f.soDienThoai.trim())) loiTruong.soDienThoai = 'Gồm 10 chữ số, bắt đầu bằng 0.'
  return Object.keys(loiTruong).length === 0
}

async function luu() {
  loi.value = ''
  if (!kiemTra()) return
  dangLuu.value = true
  const body = { ...f, ngaySinh: f.ngaySinh || null, khoi: Number(f.khoi) }
  try {
    if (props.hocSinh) {
      await api.put(`/api/hoc-sinh/${props.hocSinh.id}`, body)
      thongBao('Đã cập nhật hồ sơ học sinh.')
    } else {
      const kq = await api.post('/api/hoc-sinh', body)
      thongBao(kq.tenDangNhap
        ? `Đã thêm ${kq.hocSinh.maHocSinh}. Tài khoản: ${kq.tenDangNhap} / ${kq.matKhauTam}`
        : `Đã thêm học sinh ${kq.hocSinh.maHocSinh}.`)
    }
    emit('daLuu')
  } catch (e) {
    loi.value = e.message
  } finally {
    dangLuu.value = false
  }
}
</script>

<template>
  <HopThoai :tieuDe="hocSinh ? `Sửa hồ sơ ${hocSinh.maHocSinh}` : 'Thêm học sinh'" @dong="emit('dong')">
    <div v-if="loi" class="canh-bao">{{ loi }}</div>
    <div class="luoi-form">
      <div class="truong rong">
        <label for="hs-1">Họ và tên <span class="bat-buoc">*</span></label>
        <input id="hs-1" v-model="f.hoTen" maxlength="100" />
        <div class="loi-truong" v-if="loiTruong.hoTen">{{ loiTruong.hoTen }}</div>
      </div>
      <div class="truong"><label for="hs-2">Ngày sinh</label><input id="hs-2" type="date" v-model="f.ngaySinh" /></div>
      <div class="truong">
        <label for="hs-3">Giới tính</label>
        <select id="hs-3" v-model="f.gioiTinh"><option value="">Chưa chọn</option><option>Nam</option><option>Nữ</option></select>
      </div>
      <div class="truong">
        <label for="hs-4">Khối <span class="bat-buoc">*</span></label>
        <select id="hs-4" v-model="f.khoi"><option :value="10">10</option><option :value="11">11</option><option :value="12">12</option></select>
      </div>
      <div class="truong"><label for="hs-5">Trường đang học</label><input id="hs-5" v-model="f.truongHoc" maxlength="150" /></div>
      <div class="truong">
        <label for="hs-6">SĐT học sinh</label><input id="hs-6" v-model="f.soDienThoai" inputmode="tel" maxlength="10" />
        <div class="loi-truong" v-if="loiTruong.soDienThoai">{{ loiTruong.soDienThoai }}</div>
      </div>
      <div class="truong"><label for="hs-7">Họ tên phụ huynh</label><input id="hs-7" v-model="f.tenPhuHuynh" maxlength="100" /></div>
      <div class="truong">
        <label for="hs-8">SĐT phụ huynh <span class="bat-buoc">*</span></label><input id="hs-8" v-model="f.sdtPhuHuynh" inputmode="tel" maxlength="10" />
        <div class="loi-truong" v-if="loiTruong.sdtPhuHuynh">{{ loiTruong.sdtPhuHuynh }}</div>
      </div>
      <div class="truong" v-if="hocSinh">
        <label for="hs-9">Trạng thái</label>
        <select id="hs-9" v-model="f.trangThai"><option value="DangHoc">Đang học</option><option value="BaoLuu">Bảo lưu</option><option value="NghiHoc">Nghỉ học</option></select>
      </div>
      <label v-if="!hocSinh" class="rong chon"><input type="checkbox" v-model="f.taoTaiKhoan" /> Tạo tài khoản đăng nhập cho học sinh</label>
    </div>
    <template #chan>
      <button class="nut" @click="emit('dong')">Hủy</button>
      <button class="nut chinh" :disabled="dangLuu" @click="luu">{{ dangLuu ? 'Đang lưu...' : 'Lưu' }}</button>
    </template>
  </HopThoai>
</template>

<style scoped>
.chon { display: flex; align-items: center; gap: 8px; font-weight: 500; }
.chon input { width: auto; }
</style>
