<script setup>
import { onMounted, reactive, ref, watch } from 'vue'
import { api, query } from '../api'
import { baoLoi, thongBao } from '../thongBao'
import { TRANG_THAI_HS, ngayVN } from '../chung'
import Icon from '../components/Icon.vue'
import HocSinhForm from '../components/HocSinhForm.vue'
import HopThoai from '../components/HopThoai.vue'

const loc = reactive({ tuKhoa: '', khoi: '', trangThai: '', trang: 1, soDong: 10 })
const kq = ref({ duLieu: [], tongSo: 0, soTrang: 1 })
const dangTai = ref(false)
const dangSua = ref(undefined)     // undefined: đóng; null: thêm; object: sửa
const canXoa = ref(null)

async function tai() {
  dangTai.value = true
  try { kq.value = await api.get('/api/hoc-sinh' + query(loc)) } catch (e) { baoLoi(e) } finally { dangTai.value = false }
}

let hen
watch(() => loc.tuKhoa, () => { clearTimeout(hen); hen = setTimeout(() => { loc.trang = 1; tai() }, 300) })
watch(() => [loc.khoi, loc.trangThai], () => { loc.trang = 1; tai() })
onMounted(tai)

function sangTrang(t) { loc.trang = t; tai() }
function daLuu() { dangSua.value = undefined; tai() }

async function xoa() {
  try {
    await api.del(`/api/hoc-sinh/${canXoa.value.id}`)
    thongBao(`Đã xóa học sinh ${canXoa.value.maHocSinh}.`)
    canXoa.value = null
    tai()
  } catch (e) { baoLoi(e) }
}

function xuatExcel() {
  const { tuKhoa, khoi, trangThai } = loc
  window.location.href = '/api/hoc-sinh/xuat-excel' + query({ tuKhoa, khoi, trangThai })
}
</script>

<template>
  <div class="the">
    <div class="hang-cong-cu">
      <div class="o-tim"><Icon ten="tim" :size="18" /><input v-model="loc.tuKhoa" placeholder="Tìm theo tên, mã HS, SĐT phụ huynh" /></div>
      <select v-model="loc.khoi" style="width:auto"><option value="">Tất cả khối</option><option>10</option><option>11</option><option>12</option></select>
      <select v-model="loc.trangThai" style="width:auto">
        <option value="">Mọi trạng thái</option>
        <option v-for="(v, k) in TRANG_THAI_HS" :key="k" :value="k">{{ v.ten }}</option>
      </select>
      <span class="gian"></span>
      <button class="nut" @click="xuatExcel"><Icon ten="excel" :size="18" /> Xuất Excel</button>
      <button class="nut chinh" @click="dangSua = null"><Icon ten="them" :size="18" /> Thêm học sinh</button>
    </div>

    <div class="cuon-ngang">
      <table class="bang">
        <thead>
          <tr><th>Mã HS</th><th>Họ và tên</th><th class="an-dt">Ngày sinh</th><th>Khối</th><th class="an-dt">Trường</th><th>Phụ huynh</th><th>Trạng thái</th><th></th></tr>
        </thead>
        <tbody>
          <tr v-for="h in kq.duLieu" :key="h.id">
            <td><b>{{ h.maHocSinh }}</b></td>
            <td>{{ h.hoTen }} <span v-if="h.coTaiKhoan" class="nhan" title="Có tài khoản đăng nhập">TK</span></td>
            <td class="an-dt">{{ ngayVN(h.ngaySinh) }}</td>
            <td class="giua">{{ h.khoi }}</td>
            <td class="an-dt">{{ h.truongHoc }}</td>
            <td>{{ h.tenPhuHuynh }}<br /><small>{{ h.sdtPhuHuynh }}</small></td>
            <td><span class="nhan" :class="TRANG_THAI_HS[h.trangThai].mau">{{ TRANG_THAI_HS[h.trangThai].ten }}</span></td>
            <td class="so" style="white-space:nowrap">
              <button class="nut-icon" title="Sửa" @click="dangSua = h"><Icon ten="sua" :size="18" /></button>
              <button class="nut-icon" title="Xóa" @click="canXoa = h"><Icon ten="xoa" :size="18" /></button>
            </td>
          </tr>
          <tr v-if="!dangTai && !kq.duLieu.length"><td colspan="8" class="trong">Không có học sinh phù hợp.</td></tr>
        </tbody>
      </table>
    </div>

    <div class="phan-trang">
      <span>Tổng {{ kq.tongSo }} học sinh · Trang {{ loc.trang }}/{{ kq.soTrang }}</span>
      <button class="nut nho" :disabled="loc.trang <= 1" @click="sangTrang(loc.trang - 1)">Trước</button>
      <button class="nut nho" :disabled="loc.trang >= kq.soTrang" @click="sangTrang(loc.trang + 1)">Sau</button>
    </div>
  </div>

  <HocSinhForm v-if="dangSua !== undefined" :hocSinh="dangSua" @dong="dangSua = undefined" @daLuu="daLuu" />

  <HopThoai v-if="canXoa" tieuDe="Xóa học sinh" rong="440px" @dong="canXoa = null">
    <p>Xóa hồ sơ <b>{{ canXoa.maHocSinh }} – {{ canXoa.hoTen }}</b>?</p>
    <p style="color:var(--chu-phu)">Hồ sơ được ẩn khỏi danh sách, tài khoản đăng nhập bị khóa. Lịch sử điểm danh vẫn được giữ lại.</p>
    <template #chan>
      <button class="nut" @click="canXoa = null">Hủy</button>
      <button class="nut chinh" style="background:var(--do);border-color:var(--do)" @click="xoa">Xóa</button>
    </template>
  </HopThoai>
</template>
