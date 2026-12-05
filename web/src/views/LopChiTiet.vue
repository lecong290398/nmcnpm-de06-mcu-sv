<script setup>
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { api, query } from '../api'
import { baoLoi, thongBao } from '../thongBao'
import { coVaiTro } from '../phien'
import { TRANG_THAI_LOP, TRANG_THAI_GHI_DANH, lichNgan, ngayVN } from '../chung'
import Icon from '../components/Icon.vue'
import HopThoai from '../components/HopThoai.vue'

const route = useRoute()
const id = route.params.id
const lop = ref(null)
const dsHocSinh = ref([])
const caDaNghi = ref(false)
const laQuanTri = computed(() => coVaiTro('QuanTri'))

const moThem = ref(false)
const tuKhoa = ref('')
const ungVien = ref([])
const loiThem = ref('')
const canKetThuc = ref(null)

async function tai() {
  try {
    lop.value = await api.get(`/api/lop-hoc/${id}`)
    dsHocSinh.value = await api.get(`/api/lop-hoc/${id}/hoc-sinh` + query({ caDaNghi: caDaNghi.value || '' }))
  } catch (e) { baoLoi(e) }
}
onMounted(tai)
watch(caDaNghi, tai)

async function taiUngVien() {
  try { ungVien.value = await api.get(`/api/lop-hoc/${id}/ung-vien` + query({ tuKhoa: tuKhoa.value })) } catch (e) { baoLoi(e) }
}
let hen
watch(tuKhoa, () => { clearTimeout(hen); hen = setTimeout(taiUngVien, 250) })
function moHopThem() { moThem.value = true; loiThem.value = ''; tuKhoa.value = ''; taiUngVien() }

async function ghiDanh(hs) {
  loiThem.value = ''
  try {
    await api.post('/api/ghi-danh', { hocSinhId: hs.id, lopHocId: Number(id) })
    thongBao(`Đã ghi danh ${hs.maHocSinh} vào lớp ${lop.value.maLop}.`)
    await tai(); await taiUngVien()
  } catch (e) { loiThem.value = e.message }
}

async function ketThuc(trangThai) {
  try {
    await api.put(`/api/ghi-danh/${canKetThuc.value.ghiDanhId}/ket-thuc`, { trangThai })
    thongBao(`${canKetThuc.value.hoTen}: ${TRANG_THAI_GHI_DANH[trangThai].ten}.`)
    canKetThuc.value = null
    tai()
  } catch (e) { baoLoi(e) }
}
</script>

<template>
  <div v-if="lop">
    <router-link to="/lop-hoc" class="quay-lai">‹ Danh sách lớp</router-link>
    <div class="the thong-tin">
      <div>
        <div class="dong-1"><span class="ma">{{ lop.maLop }}</span>
          <span class="nhan" :class="TRANG_THAI_LOP[lop.trangThai].mau">{{ TRANG_THAI_LOP[lop.trangThai].ten }}</span></div>
        <h2>{{ lop.tenLop }}</h2>
        <p class="phu">Khối {{ lop.khoi }} · Giáo viên {{ lop.tenGiaoVien }} · {{ lichNgan(lop.lichHocs) }}</p>
      </div>
      <div class="si-so-lon" :class="{ day: lop.siSoHienTai >= lop.siSoToiDa }">
        <b>{{ lop.siSoHienTai }}/{{ lop.siSoToiDa }}</b><small>học sinh</small>
      </div>
    </div>

    <div class="the">
      <div class="hang-cong-cu">
        <h2 style="margin:0">Danh sách học sinh</h2>
        <label class="chon"><input type="checkbox" v-model="caDaNghi" /> Hiện cả học sinh đã nghỉ</label>
        <span class="gian"></span>
        <router-link :to="`/diem-danh?lop=${lop.id}`" class="nut"><Icon ten="diemdanh" :size="18" /> Điểm danh</router-link>
        <button v-if="laQuanTri" class="nut chinh" @click="moHopThem"><Icon ten="them" :size="18" /> Ghi danh học sinh</button>
      </div>
      <div class="cuon-ngang">
        <table class="bang">
          <thead><tr><th>#</th><th>Mã HS</th><th>Họ và tên</th><th class="an-dt">SĐT phụ huynh</th><th>Ngày ghi danh</th><th>Trạng thái</th><th v-if="laQuanTri"></th></tr></thead>
          <tbody>
            <tr v-for="(h, i) in dsHocSinh" :key="h.ghiDanhId">
              <td>{{ i + 1 }}</td><td><b>{{ h.maHocSinh }}</b></td><td>{{ h.hoTen }}</td><td class="an-dt">{{ h.sdtPhuHuynh }}</td>
              <td>{{ ngayVN(h.ngayGhiDanh) }}<small v-if="h.ngayKetThuc"> – {{ ngayVN(h.ngayKetThuc) }}</small></td>
              <td><span class="nhan" :class="TRANG_THAI_GHI_DANH[h.trangThai].mau">{{ TRANG_THAI_GHI_DANH[h.trangThai].ten }}</span></td>
              <td v-if="laQuanTri" class="so"><button v-if="h.trangThai === 'DangHoc'" class="nut nho" @click="canKetThuc = h">Cho nghỉ</button></td>
            </tr>
            <tr v-if="!dsHocSinh.length"><td colspan="7" class="trong">Lớp chưa có học sinh.</td></tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>

  <HopThoai v-if="moThem" :tieuDe="`Ghi danh vào lớp ${lop.maLop} (${lop.siSoHienTai}/${lop.siSoToiDa})`" @dong="moThem = false">
    <div v-if="loiThem" class="canh-bao" role="alert">{{ loiThem }}</div>
    <div class="o-tim" style="margin-bottom:12px"><Icon ten="tim" :size="18" /><input v-model="tuKhoa" placeholder="Tìm học sinh theo tên hoặc mã" aria-label="Tìm học sinh" /></div>
    <table class="bang">
      <tbody>
        <tr v-for="h in ungVien" :key="h.id">
          <td><b>{{ h.maHocSinh }}</b></td><td>{{ h.hoTen }}<br /><small>Khối {{ h.khoi }} · {{ h.truongHoc }}</small></td>
          <td class="so"><button class="nut nho chinh" @click="ghiDanh(h)">Ghi danh</button></td>
        </tr>
        <tr v-if="!ungVien.length"><td class="trong">Không có học sinh phù hợp.</td></tr>
      </tbody>
    </table>
  </HopThoai>

  <HopThoai v-if="canKetThuc" tieuDe="Kết thúc ghi danh" rong="460px" @dong="canKetThuc = null">
    <p><b>{{ canKetThuc.maHocSinh }} – {{ canKetThuc.hoTen }}</b> rời lớp {{ lop.maLop }}. Chọn lý do:</p>
    <template #chan>
      <button class="nut" @click="canKetThuc = null">Hủy</button>
      <button class="nut" @click="ketThuc('HoanThanh')">Hoàn thành khóa</button>
      <button class="nut chinh" @click="ketThuc('DaNghi')">Nghỉ giữa chừng</button>
    </template>
  </HopThoai>
</template>

<style scoped>
.quay-lai { display: inline-block; margin-bottom: 10px; color: var(--chu-phu); text-decoration: none; font-weight: 600; }
.thong-tin { display: flex; justify-content: space-between; align-items: center; gap: 16px; }
.dong-1 { display: flex; gap: 8px; align-items: center; margin-bottom: 6px; }
.ma { font-weight: 800; color: var(--navy); background: var(--vang-nhat); padding: 2px 8px; border-radius: 6px; }
.phu { margin: 4px 0 0; color: var(--chu-phu); }
.si-so-lon { text-align: center; background: var(--nen); border-radius: 12px; padding: 10px 18px; }
.si-so-lon b { display: block; font-size: 26px; color: var(--navy); }
.si-so-lon.day b { color: var(--do); }
.chon { display: flex; align-items: center; gap: 6px; color: var(--chu-phu); }
.chon input { width: auto; }
</style>
