<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { dangNhap } from '../phien'

const route = useRoute()
const router = useRouter()
const tenDangNhap = ref('')
const matKhau = ref('')
const loi = ref('')
const dangGui = ref(false)

async function gui() {
  loi.value = ''
  if (!tenDangNhap.value.trim() || !matKhau.value) {
    loi.value = 'Vui lòng nhập tên đăng nhập và mật khẩu.'
    return
  }
  dangGui.value = true
  try {
    await dangNhap(tenDangNhap.value, matKhau.value)
    router.push(route.query.tiepTheo || '/')
  } catch (e) {
    loi.value = e.message
  } finally {
    dangGui.value = false
  }
}
</script>

<template>
  <div class="trang-dn">
    <div class="ben-trai">
      <div class="logo"><span class="logo-o">SV</span><div><b>MCU-SV</b><small>Quản lý học sinh</small></div></div>
      <h2>Hồ sơ, lớp học, ghi danh và điểm danh trên một hệ thống.</h2>
      <p>Phần mềm bài tập lớn học phần Nhập môn Công nghệ phần mềm, xây dựng theo nghiệp vụ của Trung tâm luyện thi Vật Lý MCU edu.</p>
    </div>
    <form class="o-dn" @submit.prevent="gui" novalidate>
      <h1>Đăng nhập</h1>
      <p class="phu">Dùng tài khoản do trung tâm cấp.</p>
      <div v-if="loi" class="canh-bao" role="alert">{{ loi }}</div>
      <div class="truong">
        <label for="ten">Tên đăng nhập</label>
        <input id="ten" v-model="tenDangNhap" autocomplete="username" autofocus />
      </div>
      <div class="truong">
        <label for="mk">Mật khẩu</label>
        <input id="mk" v-model="matKhau" type="password" autocomplete="current-password" />
      </div>
      <button class="nut chinh day" :disabled="dangGui">{{ dangGui ? 'Đang đăng nhập...' : 'Đăng nhập' }}</button>
    </form>
  </div>
</template>

<style scoped>
.trang-dn { min-height: 100vh; display: grid; grid-template-columns: 1.1fr 1fr; }
.ben-trai { background: var(--navy); color: #fff; padding: 48px; display: flex; flex-direction: column; justify-content: center; gap: 18px; }
.ben-trai h2 { font-size: 30px; line-height: 1.3; max-width: 460px; }
.ben-trai p { color: #c4cde3; max-width: 440px; line-height: 1.6; }
.ben-trai .logo small { color: #b9c3dd; }
.o-dn { align-self: center; justify-self: center; width: min(380px, 90%); display: flex; flex-direction: column; gap: 14px; }
.o-dn h1 { color: var(--navy); font-size: 26px; }
.phu { margin: -8px 0 4px; color: var(--chu-phu); }
.day { justify-content: center; padding: 12px; margin-top: 4px; }
@media (max-width: 900px) {
  .trang-dn { grid-template-columns: 1fr; }
  .ben-trai { padding: 28px 20px; gap: 10px; }
  .ben-trai h2 { font-size: 20px; }
  .ben-trai p { display: none; }
  .o-dn { padding: 28px 0; }
}
</style>
