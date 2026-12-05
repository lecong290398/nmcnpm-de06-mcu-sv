<script setup>
import { computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { routes } from './router'
import { phien, dangXuat, TEN_VAI_TRO } from './phien'
import { dsThongBao } from './thongBao'
import Icon from './components/Icon.vue'

const route = useRoute()
const router = useRouter()

// Menu: chỉ hiện trang mà vai trò hiện tại được vào
const menu = computed(() => routes.filter(r => r.meta?.menu && phien.nguoiDung && r.meta.vaiTro.includes(phien.nguoiDung.vaiTro)))

async function thoat() {
  await dangXuat()
  router.push('/dang-nhap')
}

onMounted(() => {
  window.addEventListener('het-phien', () => {
    phien.nguoiDung = null
    if (route.path !== '/dang-nhap') router.push({ path: '/dang-nhap', query: { tiepTheo: route.fullPath } })
  })
})
</script>

<template>
  <router-view v-if="route.meta.congKhai" />

  <div v-else-if="phien.nguoiDung" class="khung">
    <aside class="thanh-ben">
      <div class="logo"><span class="logo-o">SV</span><div><b>MCU-SV</b><small>Quản lý học sinh</small></div></div>
      <nav>
        <router-link v-for="m in menu" :key="m.path" :to="m.path" class="muc-menu" :class="{ 'dang-chon': route.path === m.path || route.meta.menuCha === m.path }">
          <Icon :ten="m.meta.icon" /> <span>{{ m.meta.menu }}</span>
        </router-link>
      </nav>
      <div class="tai-khoan">
        <div class="avatar">{{ phien.nguoiDung.hoTen.split(' ').pop()[0] }}</div>
        <div class="tk-ten"><b>{{ phien.nguoiDung.hoTen }}</b><small>{{ TEN_VAI_TRO[phien.nguoiDung.vaiTro] }}</small></div>
        <button class="nut-icon" title="Đăng xuất" @click="thoat"><Icon ten="thoat" /></button>
      </div>
    </aside>

    <main class="noi-dung">
      <header class="dau-trang">
        <h1>{{ route.meta.tieuDe }}</h1>
        <button class="nut-icon chi-dien-thoai" title="Đăng xuất" @click="thoat"><Icon ten="thoat" /></button>
      </header>
      <router-view />
    </main>

    <!-- Thanh menu dưới cùng khi dùng điện thoại -->
    <nav class="menu-duoi">
      <router-link v-for="m in menu" :key="m.path" :to="m.path" :class="{ 'dang-chon': route.path === m.path || route.meta.menuCha === m.path }">
        <Icon :ten="m.meta.icon" :size="22" /><span>{{ m.meta.menu }}</span>
      </router-link>
    </nav>
  </div>

  <div class="ds-thong-bao" aria-live="polite">
    <div v-for="t in dsThongBao" :key="t.id" class="thong-bao" :class="t.loai">{{ t.noiDung }}</div>
  </div>
</template>
