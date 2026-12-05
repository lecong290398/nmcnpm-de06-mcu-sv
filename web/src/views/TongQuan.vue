<script setup>
import { phien, TEN_VAI_TRO } from '../phien'
</script>

<template>
  <div class="the">
    <h2>Xin chào, {{ phien.nguoiDung.hoTen }}</h2>
    <p>Bạn đang đăng nhập với vai trò <b>{{ TEN_VAI_TRO[phien.nguoiDung.vaiTro] }}</b>. Chọn chức năng ở menu để bắt đầu.</p>
  </div>
</template>
