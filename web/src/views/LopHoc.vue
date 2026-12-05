<script setup>
import { computed, onMounted, ref } from 'vue'
import { api } from '../api'
import { baoLoi, thongBao } from '../thongBao'
import { coVaiTro } from '../phien'
import { TRANG_THAI_LOP, lichNgan } from '../chung'
import Icon from '../components/Icon.vue'
import LopForm from '../components/LopForm.vue'

const ds = ref([])
const loc = ref('')
const dangSua = ref(undefined)
const laQuanTri = computed(() => coVaiTro('QuanTri'))
const hienThi = computed(() => loc.value ? ds.value.filter(l => l.trangThai === loc.value) : ds.value)

async function tai() { try { ds.value = await api.get('/api/lop-hoc') } catch (e) { baoLoi(e) } }
onMounted(tai)

async function doiTrangThai(l, trangThai) {
  try {
    await api.put(`/api/lop-hoc/${l.id}/trang-thai`, { trangThai })
    thongBao(`Lớp ${l.maLop}: ${TRANG_THAI_LOP[trangThai].ten}.`)
    tai()
  } catch (e) { baoLoi(e) }
}
async function xoa(l) {
  if (!confirm(`Xóa lớp ${l.maLop}?`)) return
  try { await api.del(`/api/lop-hoc/${l.id}`); thongBao('Đã xóa lớp.'); tai() } catch (e) { baoLoi(e) }
}
function daLuu() { dangSua.value = undefined; tai() }
const phanTram = (l) => Math.min(100, Math.round(l.siSoHienTai * 100 / l.siSoToiDa))
</script>

<template>
  <div class="hang-cong-cu">
    <select v-model="loc" style="width:auto">
      <option value="">Mọi trạng thái</option>
      <option v-for="(v, k) in TRANG_THAI_LOP" :key="k" :value="k">{{ v.ten }}</option>
    </select>
    <span class="gian"></span>
    <button v-if="laQuanTri" class="nut chinh" @click="dangSua = null"><Icon ten="them" :size="18" /> Tạo lớp</button>
  </div>

  <div class="luoi-lop">
    <div v-for="l in hienThi" :key="l.id" class="the lop">
      <div class="dong-1">
        <span class="ma">{{ l.maLop }}</span>
        <span class="nhan" :class="TRANG_THAI_LOP[l.trangThai].mau">{{ TRANG_THAI_LOP[l.trangThai].ten }}</span>
      </div>
      <h2>{{ l.tenLop }}</h2>
      <p class="phu">Khối {{ l.khoi }} · GV {{ l.tenGiaoVien }}</p>
      <p class="phu"><Icon ten="lich" :size="15" /> {{ lichNgan(l.lichHocs) }}</p>
      <div class="si-so">
        <div class="thanh"><div :style="{ width: phanTram(l) + '%' }" :class="{ day: l.siSoHienTai >= l.siSoToiDa }"></div></div>
        <small>{{ l.siSoHienTai }}/{{ l.siSoToiDa }} học sinh</small>
      </div>
      <div class="hanh-dong">
        <router-link :to="`/lop-hoc/${l.id}`" class="nut nho chinh">Xem lớp</router-link>
        <template v-if="laQuanTri">
          <button class="nut nho" @click="dangSua = l"><Icon ten="sua" :size="16" /> Sửa</button>
          <button v-if="l.trangThai === 'Nhap' || l.trangThai === 'TamDung'" class="nut nho" @click="doiTrangThai(l, 'DangMo')">Mở lớp</button>
          <button v-if="l.trangThai === 'DangMo'" class="nut nho" @click="doiTrangThai(l, 'TamDung')">Tạm dừng</button>
          <button v-if="l.trangThai !== 'DaDong' && l.trangThai !== 'Nhap'" class="nut nho nguy-hiem" @click="doiTrangThai(l, 'DaDong')">Đóng lớp</button>
          <button v-if="l.trangThai === 'Nhap'" class="nut nho nguy-hiem" @click="xoa(l)">Xóa</button>
        </template>
      </div>
    </div>
    <div v-if="!hienThi.length" class="the trong">Chưa có lớp học nào.</div>
  </div>

  <LopForm v-if="dangSua !== undefined" :lop="dangSua" @dong="dangSua = undefined" @daLuu="daLuu" />
</template>

<style scoped>
.luoi-lop { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 16px; }
.the.lop + .the.lop { margin-top: 0; }
.dong-1 { display: flex; justify-content: space-between; align-items: center; margin-bottom: 6px; }
.ma { font-weight: 800; color: var(--navy); background: var(--vang-nhat); padding: 2px 8px; border-radius: 6px; }
.lop h2 { margin-bottom: 4px; }
.phu { margin: 4px 0; color: var(--chu-phu); display: flex; align-items: center; gap: 6px; }
.si-so { margin: 12px 0; }
.thanh { height: 8px; background: #edf0f6; border-radius: 9px; overflow: hidden; }
.thanh div { height: 100%; background: var(--navy); }
.thanh div.day { background: var(--do); }
.hanh-dong { display: flex; flex-wrap: wrap; gap: 8px; }
</style>
