<script setup>
import { onMounted, ref } from 'vue'
import { api } from '../api'
import { phien, TEN_VAI_TRO } from '../phien'
import { lichNgan, ngayVN } from '../chung'

const lopCuaToi = ref([])

onMounted(async () => {
  if (phien.nguoiDung.vaiTro === 'HocSinh') {
    try { lopCuaToi.value = await api.get('/api/toi/lop-hoc') } catch { /* bỏ qua */ }
  }
})
</script>

<template>
  <div class="the">
    <h2>Xin chào, {{ phien.nguoiDung.hoTen }}</h2>
    <p>Bạn đang đăng nhập với vai trò <b>{{ TEN_VAI_TRO[phien.nguoiDung.vaiTro] }}</b>.</p>
  </div>

  <div v-if="phien.nguoiDung.vaiTro === 'HocSinh'" class="the">
    <h2>Lớp của tôi</h2>
    <div v-for="l in lopCuaToi" :key="l.lopHocId" class="lop-toi">
      <b>{{ l.maLop }} – {{ l.tenLop }}</b>
      <span>Giáo viên {{ l.tenGiaoVien }} · {{ lichNgan(l.lichHocs) }} · Ghi danh từ {{ ngayVN(l.ngayGhiDanh) }}</span>
    </div>
    <p v-if="!lopCuaToi.length" class="trong">Bạn chưa được ghi danh vào lớp nào.</p>
  </div>
</template>

<style scoped>
.lop-toi { display: flex; flex-direction: column; gap: 3px; padding: 10px 0; border-bottom: 1px solid #edf0f6; }
.lop-toi span { color: var(--chu-phu); font-size: 14px; }
</style>
