<script setup>
import { onMounted, reactive, ref } from 'vue'
import { api } from '../api'
import { thongBao } from '../thongBao'
import { TEN_THU, gio } from '../chung'
import HopThoai from './HopThoai.vue'
import Icon from './Icon.vue'

const props = defineProps({ lop: Object })
const emit = defineEmits(['dong', 'daLuu'])

const f = reactive({
  maLop: props.lop?.maLop ?? '',
  tenLop: props.lop?.tenLop ?? '',
  khoi: props.lop?.khoi ?? 10,
  giaoVienId: props.lop?.giaoVienId ?? '',
  siSoToiDa: props.lop?.siSoToiDa ?? 20,
  lichHocs: (props.lop?.lichHocs ?? [{ thu: 2, gioBatDau: '17:00', gioKetThuc: '18:30' }])
    .map(c => ({ thu: c.thu, gioBatDau: gio(c.gioBatDau), gioKetThuc: gio(c.gioKetThuc) }))
})
const giaoViens = ref([])
const loi = ref('')
const dangLuu = ref(false)

onMounted(async () => { giaoViens.value = await api.get('/api/giao-vien') })

const themCa = () => f.lichHocs.push({ thu: 4, gioBatDau: '17:00', gioKetThuc: '18:30' })

async function luu() {
  loi.value = ''
  if (!f.maLop.trim() || !f.tenLop.trim()) { loi.value = 'Vui lòng nhập mã lớp và tên lớp.'; return }
  if (!f.giaoVienId) { loi.value = 'Vui lòng chọn giáo viên phụ trách.'; return }
  const body = {
    ...f, khoi: Number(f.khoi), giaoVienId: Number(f.giaoVienId), siSoToiDa: Number(f.siSoToiDa),
    lichHocs: f.lichHocs.map(c => ({ thu: Number(c.thu), gioBatDau: c.gioBatDau + ':00', gioKetThuc: c.gioKetThuc + ':00' }))
  }
  dangLuu.value = true
  try {
    if (props.lop) await api.put(`/api/lop-hoc/${props.lop.id}`, body)
    else await api.post('/api/lop-hoc', body)
    thongBao(props.lop ? 'Đã cập nhật lớp học.' : 'Đã tạo lớp học ở trạng thái Nháp.')
    emit('daLuu')
  } catch (e) { loi.value = e.message } finally { dangLuu.value = false }
}
</script>

<template>
  <HopThoai :tieuDe="lop ? `Sửa lớp ${lop.maLop}` : 'Tạo lớp học'" @dong="emit('dong')">
    <div v-if="loi" class="canh-bao">{{ loi }}</div>
    <div class="luoi-form">
      <div class="truong"><label for="lop-1">Mã lớp <span class="bat-buoc">*</span></label><input id="lop-1" v-model="f.maLop" maxlength="20" placeholder="VD: L10A" /></div>
      <div class="truong">
        <label for="lop-2">Khối <span class="bat-buoc">*</span></label>
        <select id="lop-2" v-model="f.khoi"><option :value="10">10</option><option :value="11">11</option><option :value="12">12</option></select>
      </div>
      <div class="truong rong"><label for="lop-3">Tên lớp <span class="bat-buoc">*</span></label><input id="lop-3" v-model="f.tenLop" maxlength="100" /></div>
      <div class="truong">
        <label for="lop-4">Giáo viên phụ trách <span class="bat-buoc">*</span></label>
        <select id="lop-4" v-model="f.giaoVienId"><option value="">Chọn giáo viên</option><option v-for="g in giaoViens" :key="g.id" :value="g.id">{{ g.hoTen }}</option></select>
      </div>
      <div class="truong"><label for="lop-5">Sĩ số tối đa (1–100) <span class="bat-buoc">*</span></label><input id="lop-5" type="number" min="1" max="100" v-model="f.siSoToiDa" /></div>
      <div class="truong rong">
        <label>Lịch học trong tuần <span class="bat-buoc">*</span></label>
        <div v-for="(c, i) in f.lichHocs" :key="i" class="ca">
          <select :aria-label="`Thứ của ca ${i + 1}`" v-model="c.thu"><option v-for="(t, k) in TEN_THU" :key="k" :value="Number(k)">{{ t }}</option></select>
          <input type="time" :aria-label="`Giờ bắt đầu ca ${i + 1}`" v-model="c.gioBatDau" />
          <input type="time" :aria-label="`Giờ kết thúc ca ${i + 1}`" v-model="c.gioKetThuc" />
          <button class="nut-icon" title="Bỏ ca này" :disabled="f.lichHocs.length === 1" @click="f.lichHocs.splice(i, 1)"><Icon ten="xoa" :size="18" /></button>
        </div>
        <button class="nut nho" @click="themCa"><Icon ten="them" :size="16" /> Thêm ca học</button>
      </div>
    </div>
    <template #chan>
      <button class="nut" @click="emit('dong')">Hủy</button>
      <button class="nut chinh" :disabled="dangLuu" @click="luu">{{ dangLuu ? 'Đang lưu...' : 'Lưu' }}</button>
    </template>
  </HopThoai>
</template>

<style scoped>
.ca { display: grid; grid-template-columns: 1.3fr 1fr 1fr auto; gap: 8px; margin-bottom: 8px; align-items: center; }
</style>
