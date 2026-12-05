<script setup>
import { onMounted, ref } from 'vue'
import { api } from '../api'
import { baoLoi } from '../thongBao'

const ds = ref([])
const dangTai = ref(true)

onMounted(async () => {
  try { ds.value = await api.get('/api/nhat-ky') } catch (e) { baoLoi(e) } finally { dangTai.value = false }
})

const dinhDang = (t) => new Date(t).toLocaleString('vi-VN')
</script>

<template>
  <div class="the">
    <h2>200 thao tác gần nhất</h2>
    <div class="cuon-ngang">
      <table class="bang">
        <thead><tr><th>Thời gian</th><th>Người thực hiện</th><th>Hành động</th><th>Đối tượng</th><th>Mô tả</th></tr></thead>
        <tbody>
          <tr v-for="x in ds" :key="x.id">
            <td>{{ dinhDang(x.thoiGian) }}</td><td>{{ x.tenNguoiDung }}</td>
            <td><span class="nhan">{{ x.hanhDong }}</span></td><td>{{ x.doiTuong }}</td><td>{{ x.moTa }}</td>
          </tr>
          <tr v-if="!dangTai && !ds.length"><td colspan="5" class="trong">Chưa có thao tác nào.</td></tr>
        </tbody>
      </table>
    </div>
  </div>
</template>
