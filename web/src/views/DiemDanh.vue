<script setup>
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { api, query } from '../api'
import { baoLoi, thongBao } from '../thongBao'
import { homNay, lichNgan, thuCua, TEN_THU, ngayVN } from '../chung'

const route = useRoute()
const router = useRouter()
const dsLop = ref([])
const lopId = ref(route.query.lop ? Number(route.query.lop) : '')
const ngay = ref(route.query.ngay || homNay())
const buoi = ref(null)
const dangLuu = ref(false)

const lop = computed(() => dsLop.value.find(l => l.id === lopId.value))
const soVang = computed(() => buoi.value?.hocSinhs.filter(h => h.coMat === false).length ?? 0)
const soChua = computed(() => buoi.value?.hocSinhs.filter(h => h.coMat === null).length ?? 0)

onMounted(async () => {
  try {
    dsLop.value = (await api.get('/api/lop-hoc')).filter(l => l.trangThai === 'DangMo')
    if (!lopId.value && dsLop.value.length) lopId.value = dsLop.value[0].id
  } catch (e) { baoLoi(e) }
})

async function taiBuoi() {
  if (!lopId.value || !ngay.value) return
  router.replace({ query: { lop: lopId.value, ngay: ngay.value } })
  try { buoi.value = await api.get('/api/diem-danh' + query({ lopHocId: lopId.value, ngay: ngay.value })) } catch (e) { baoLoi(e) }
}
watch([lopId, ngay], taiBuoi, { immediate: true })

const datTatCa = (coMat) => buoi.value.hocSinhs.forEach(h => { h.coMat = coMat })

async function luu() {
  if (soChua.value) { baoLoi(`Còn ${soChua.value} học sinh chưa chọn Có mặt hoặc Vắng.`); return }
  dangLuu.value = true
  try {
    await api.post('/api/diem-danh', {
      lopHocId: lopId.value, ngay: ngay.value,
      danhSach: buoi.value.hocSinhs.map(h => ({ hocSinhId: h.hocSinhId, coMat: h.coMat, ghiChu: h.ghiChu }))
    })
    thongBao(`Đã lưu điểm danh lớp ${buoi.value.maLop} ngày ${ngayVN(ngay.value)}: ${buoi.value.hocSinhs.length - soVang.value} có mặt, ${soVang.value} vắng.`)
    taiBuoi()
  } catch (e) { baoLoi(e) } finally { dangLuu.value = false }
}
</script>

<template>
  <div class="the">
    <div class="hang-cong-cu">
      <div class="truong" style="min-width:240px">
        <label for="dd-lop">Lớp</label>
        <select id="dd-lop" v-model="lopId"><option v-for="l in dsLop" :key="l.id" :value="l.id">{{ l.maLop }} – {{ l.tenLop }}</option></select>
      </div>
      <div class="truong">
        <label for="dd-ngay">Ngày học</label>
        <input id="dd-ngay" type="date" v-model="ngay" :max="homNay()" />
      </div>
      <div v-if="lop" class="lich">Lịch: {{ lichNgan(lop.lichHocs) }}<br /><small>{{ TEN_THU[thuCua(ngay)] }}, {{ ngayVN(ngay) }}</small></div>
    </div>
    <p v-if="!dsLop.length" class="trong">Bạn chưa có lớp nào đang mở.</p>
  </div>

  <div v-if="buoi" class="the">
    <div v-if="!buoi.duocSua" class="canh-bao">{{ buoi.lyDoKhongSua }}</div>
    <div class="hang-cong-cu">
      <h2 style="margin:0">{{ buoi.maLop }} · {{ buoi.hocSinhs.length }} học sinh</h2>
      <span class="nhan" :class="buoi.daDiemDanh ? 'xanh' : 'vang'">{{ buoi.daDiemDanh ? 'Đã điểm danh' : 'Chưa điểm danh' }}</span>
      <span class="gian"></span>
      <template v-if="buoi.duocSua">
        <button class="nut nho" @click="datTatCa(true)">Tất cả có mặt</button>
      </template>
    </div>

    <ul class="ds-dd">
      <li v-for="(h, i) in buoi.hocSinhs" :key="h.hocSinhId" :class="{ vang: h.coMat === false }">
        <span class="stt">{{ i + 1 }}</span>
        <div class="ten"><b>{{ h.hoTen }}</b><small>{{ h.maHocSinh }}</small></div>
        <input v-if="h.coMat === false" v-model="h.ghiChu" class="ghi-chu" placeholder="Lý do vắng" :disabled="!buoi.duocSua" :aria-label="`Ghi chú cho ${h.hoTen}`" />
        <div class="chon" role="group" :aria-label="`Điểm danh ${h.hoTen}`">
          <button :class="{ chon_co: h.coMat === true }" :disabled="!buoi.duocSua" :aria-pressed="h.coMat === true" @click="h.coMat = true">Có mặt</button>
          <button :class="{ chon_vang: h.coMat === false }" :disabled="!buoi.duocSua" :aria-pressed="h.coMat === false" @click="h.coMat = false">Vắng</button>
        </div>
      </li>
      <li v-if="!buoi.hocSinhs.length" class="trong">Buổi này lớp chưa có học sinh.</li>
    </ul>

    <div v-if="buoi.duocSua && buoi.hocSinhs.length" class="thanh-luu">
      <span>{{ buoi.hocSinhs.length - soVang - soChua }} có mặt · {{ soVang }} vắng<template v-if="soChua"> · {{ soChua }} chưa chọn</template></span>
      <button class="nut chinh" :disabled="dangLuu" @click="luu">{{ dangLuu ? 'Đang lưu...' : (buoi.daDiemDanh ? 'Cập nhật điểm danh' : 'Lưu điểm danh') }}</button>
    </div>
  </div>
</template>

<style scoped>
.lich { color: var(--chu-phu); font-size: 14px; align-self: flex-end; padding-bottom: 4px; }
.ds-dd { list-style: none; margin: 0; padding: 0; }
.ds-dd li { display: flex; align-items: center; gap: 12px; padding: 10px 6px; border-bottom: 1px solid #edf0f6; }
.ds-dd li.vang { background: #fff8f8; }
.stt { width: 26px; color: var(--chu-phu); text-align: right; }
.ten { flex: 1; min-width: 0; display: flex; flex-direction: column; }
.ten small { color: var(--chu-phu); }
.ghi-chu { max-width: 220px; padding: 7px 10px; }
.chon { display: flex; border: 1px solid var(--vien); border-radius: 10px; overflow: hidden; flex-shrink: 0; }
.chon button { border: 0; background: #fff; padding: 9px 14px; font: inherit; font-weight: 600; color: var(--chu-phu); cursor: pointer; }
.chon button + button { border-left: 1px solid var(--vien); }
.chon button.chon_co { background: var(--xanh); color: #fff; }
.chon button.chon_vang { background: var(--do); color: #fff; }
.chon button:disabled { cursor: not-allowed; opacity: .7; }
.thanh-luu { position: sticky; bottom: 0; display: flex; justify-content: space-between; align-items: center; gap: 12px; padding: 14px 4px 4px; background: #fff; font-weight: 600; }
@media (max-width: 900px) {
  .ds-dd li { flex-wrap: wrap; }
  .ghi-chu { order: 5; max-width: none; flex: 1 1 100%; margin-left: 38px; }
  .thanh-luu { bottom: 64px; }
}
</style>
