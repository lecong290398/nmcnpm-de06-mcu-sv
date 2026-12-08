<script setup>
import { computed, onMounted, ref, watch } from 'vue'
import { api, query } from '../api'
import { baoLoi } from '../thongBao'
import { homNay, ngayVN } from '../chung'

const dsLop = ref([])
const lopId = ref('')
const denNgay = ref(homNay())
const tuNgay = ref((() => { const d = new Date(); d.setDate(d.getDate() - 30); return d.toISOString().slice(0, 10) })())
const bc = ref(null)
const chiDuoi75 = ref(false)

// Danh sách hiển thị: khi đánh dấu ô lọc thì chỉ giữ học sinh có tỉ lệ có mặt dưới 75%
const dsHienThi = computed(() => {
  if (!bc.value) return []
  return chiDuoi75.value ? bc.value.hocSinhs.filter(h => h.tiLe < 75) : bc.value.hocSinhs
})

onMounted(async () => {
  try {
    dsLop.value = await api.get('/api/lop-hoc')
    if (dsLop.value.length) lopId.value = dsLop.value[0].id
  } catch (e) { baoLoi(e) }
})

async function tai() {
  if (!lopId.value) return
  try { bc.value = await api.get('/api/bao-cao/chuyen-can' + query({ lopHocId: lopId.value, tuNgay: tuNgay.value, denNgay: denNgay.value })) }
  catch (e) { bc.value = null; baoLoi(e) }
}
watch([lopId, tuNgay, denNgay], tai)

const mau = (t) => t >= 90 ? 'xanh' : t >= 75 ? 'vang' : 'do'
function xuatExcel() {
  window.location.href = '/api/bao-cao/chuyen-can/xuat-excel' + query({ lopHocId: lopId.value, tuNgay: tuNgay.value, denNgay: denNgay.value })
}
</script>

<template>
  <div class="the">
    <div class="hang-cong-cu">
      <div class="truong" style="min-width:240px"><label for="bc-lop">Lớp</label>
        <select id="bc-lop" v-model="lopId"><option v-for="l in dsLop" :key="l.id" :value="l.id">{{ l.maLop }} – {{ l.tenLop }}</option></select></div>
      <div class="truong"><label for="bc-tu">Từ ngày</label><input id="bc-tu" type="date" v-model="tuNgay" /></div>
      <div class="truong"><label for="bc-den">Đến ngày</label><input id="bc-den" type="date" v-model="denNgay" /></div>
      <span class="gian"></span>
      <button class="nut" :disabled="!bc" @click="xuatExcel">Xuất Excel</button>
    </div>
  </div>

  <template v-if="bc">
    <div class="the-so">
      <div class="o"><small>Số buổi đã điểm danh</small><b>{{ bc.soBuoiDaDiemDanh }}</b></div>
      <div class="o"><small>Tỉ lệ có mặt chung</small><b>{{ bc.tiLeChung }}%</b></div>
      <div class="o"><small>Học sinh dưới 75%</small><b>{{ bc.hocSinhs.filter(h => h.tiLe < 75).length }}</b></div>
      <div class="o"><small>Khoảng thời gian</small><b style="font-size:17px">{{ ngayVN(bc.tuNgay) }} – {{ ngayVN(bc.denNgay) }}</b></div>
    </div>
    <div class="the">
      <div class="hang-cong-cu">
        <h2 style="margin:0">Chuyên cần từng học sinh (tỉ lệ thấp ở trên)</h2>
        <label class="chon"><input type="checkbox" v-model="chiDuoi75" /> Chỉ hiện học sinh dưới 75%</label>
      </div>
      <div class="cuon-ngang">
        <table class="bang">
          <thead><tr><th>Mã HS</th><th>Họ và tên</th><th class="so">Số buổi</th><th class="so">Có mặt</th><th class="so">Vắng</th><th style="width:34%">Tỉ lệ có mặt</th></tr></thead>
          <tbody>
            <tr v-for="h in dsHienThi" :key="h.hocSinhId">
              <td><b>{{ h.maHocSinh }}</b></td><td>{{ h.hoTen }}</td>
              <td class="so">{{ h.soBuoi }}</td><td class="so">{{ h.coMat }}</td><td class="so">{{ h.vang }}</td>
              <td><div class="ti-le"><div class="thanh"><div :class="mau(h.tiLe)" :style="{ width: h.tiLe + '%' }"></div></div><span class="nhan" :class="mau(h.tiLe)">{{ h.tiLe }}%</span></div></td>
            </tr>
            <tr v-if="!dsHienThi.length"><td colspan="6" class="trong">{{ chiDuoi75 && bc.hocSinhs.length ? 'Không có học sinh nào dưới 75%.' : 'Chưa có dữ liệu điểm danh trong khoảng này.' }}</td></tr>
          </tbody>
        </table>
      </div>
    </div>
  </template>
</template>

<style scoped>
.ti-le { display: flex; align-items: center; gap: 10px; }
.thanh { flex: 1; height: 8px; background: #edf0f6; border-radius: 9px; overflow: hidden; }
.thanh div { height: 100%; }
.thanh .xanh { background: var(--xanh); } .thanh .vang { background: #e0a100; } .thanh .do { background: var(--do); }
.chon { display: flex; align-items: center; gap: 6px; color: var(--chu-phu); }
.chon input { width: auto; }
</style>
