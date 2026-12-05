<script setup>
import { computed, onMounted, ref } from 'vue'
import { api } from '../api'
import { phien, TEN_VAI_TRO } from '../phien'
import { gio, lichNgan, ngayVN, homNay } from '../chung'

const laHocSinh = computed(() => phien.nguoiDung.vaiTro === 'HocSinh')
const soLieu = ref(null)
const lopCuaToi = ref([])
const lichSu = ref([])
const tiLeCuaToi = computed(() => lichSu.value.length ? Math.round(lichSu.value.filter(x => x.coMat).length * 1000 / lichSu.value.length) / 10 : 0)

onMounted(async () => {
  try {
    if (laHocSinh.value) {
      [lopCuaToi.value, lichSu.value] = await Promise.all([api.get('/api/toi/lop-hoc'), api.get('/api/toi/diem-danh')])
    } else {
      soLieu.value = await api.get('/api/tong-quan')
    }
  } catch { /* bỏ qua */ }
})
</script>

<template>
  <div class="the chao">
    <div>
      <h2>Xin chào, {{ phien.nguoiDung.hoTen }}</h2>
      <p>Vai trò: <b>{{ TEN_VAI_TRO[phien.nguoiDung.vaiTro] }}</b> · Hôm nay {{ ngayVN(homNay()) }}</p>
    </div>
  </div>

  <!-- Quản trị và giáo viên -->
  <template v-if="soLieu">
    <div class="the-so">
      <div class="o"><small>Học sinh đang học</small><b>{{ soLieu.soHocSinhDangHoc }}</b></div>
      <div class="o"><small>Lớp đang mở</small><b>{{ soLieu.soLopDangMo }}</b></div>
      <div class="o"><small>Chuyên cần 30 ngày</small><b>{{ soLieu.tiLeChuyenCan30Ngay }}%</b></div>
      <div class="o"><small>Lượt vắng 30 ngày</small><b>{{ soLieu.soLuotVang30Ngay }}</b></div>
    </div>
    <div class="the">
      <h2>Buổi học hôm nay</h2>
      <div v-for="b in soLieu.buoiHomNay" :key="b.lopHocId" class="buoi">
        <div><b>{{ gio(b.gioBatDau) }}–{{ gio(b.gioKetThuc) }}</b> · {{ b.maLop }} – {{ b.tenLop }}</div>
        <span class="nhan" :class="b.daDiemDanh ? 'xanh' : 'vang'">{{ b.daDiemDanh ? 'Đã điểm danh' : 'Chưa điểm danh' }}</span>
        <router-link :to="`/diem-danh?lop=${b.lopHocId}`" class="nut nho chinh">Điểm danh</router-link>
      </div>
      <p v-if="!soLieu.buoiHomNay.length" class="trong">Hôm nay không có buổi học nào.</p>
    </div>
  </template>

  <!-- Học sinh -->
  <template v-if="laHocSinh">
    <div class="the-so">
      <div class="o"><small>Lớp đang học</small><b>{{ lopCuaToi.length }}</b></div>
      <div class="o"><small>Buổi đã điểm danh (90 ngày)</small><b>{{ lichSu.length }}</b></div>
      <div class="o"><small>Tỉ lệ có mặt</small><b>{{ tiLeCuaToi }}%</b></div>
      <div class="o"><small>Số buổi vắng</small><b>{{ lichSu.filter(x => !x.coMat).length }}</b></div>
    </div>
    <div class="the">
      <h2>Lớp của tôi</h2>
      <div v-for="l in lopCuaToi" :key="l.lopHocId" class="lop-toi">
        <b>{{ l.maLop }} – {{ l.tenLop }}</b>
        <span>Giáo viên {{ l.tenGiaoVien }} · {{ lichNgan(l.lichHocs) }} · Ghi danh từ {{ ngayVN(l.ngayGhiDanh) }}</span>
      </div>
      <p v-if="!lopCuaToi.length" class="trong">Bạn chưa được ghi danh vào lớp nào.</p>
    </div>
    <div class="the">
      <h2>Lịch sử điểm danh</h2>
      <div class="cuon-ngang">
        <table class="bang">
          <thead><tr><th>Ngày</th><th>Lớp</th><th>Kết quả</th><th>Ghi chú</th></tr></thead>
          <tbody>
            <tr v-for="x in lichSu" :key="x.ngay + x.maLop">
              <td>{{ ngayVN(x.ngay) }}</td><td>{{ x.maLop }}</td>
              <td><span class="nhan" :class="x.coMat ? 'xanh' : 'do'">{{ x.coMat ? 'Có mặt' : 'Vắng' }}</span></td><td>{{ x.ghiChu }}</td>
            </tr>
            <tr v-if="!lichSu.length"><td colspan="4" class="trong">Chưa có dữ liệu điểm danh.</td></tr>
          </tbody>
        </table>
      </div>
    </div>
  </template>
</template>

<style scoped>
.chao p { margin: 6px 0 0; color: var(--chu-phu); }
.buoi { display: flex; align-items: center; gap: 12px; padding: 10px 0; border-bottom: 1px solid #edf0f6; }
.buoi div { flex: 1; }
.lop-toi { display: flex; flex-direction: column; gap: 3px; padding: 10px 0; border-bottom: 1px solid #edf0f6; }
.lop-toi span { color: var(--chu-phu); font-size: 14px; }
</style>
