<script setup>
// Bộ biểu tượng SVG nhỏ dùng trong menu và nút bấm
defineProps({ ten: String, size: { type: Number, default: 20 } })
const paths = {
  nha: 'M3 11l9-7 9 7v9a1 1 0 0 1-1 1h-5v-6H9v6H4a1 1 0 0 1-1-1z',
  hocsinh: 'M12 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zm-7 9a7 7 0 0 1 14 0',
  lop: 'M4 5h16v11H4zM8 20h8M12 16v4',
  diemdanh: 'M9 11l2 2 4-4M5 4h14a1 1 0 0 1 1 1v15H4V5a1 1 0 0 1 1-1zM8 2v4M16 2v4',
  baocao: 'M4 20V10M10 20V4M16 20v-7M22 20H2',
  nhatky: 'M6 3h9l3 3v15H6zM9 9h6M9 13h6M9 17h4',
  thoat: 'M15 4h4v16h-4M10 8l-4 4 4 4M6 12h11',
  them: 'M12 5v14M5 12h14',
  sua: 'M4 20h4L19 9l-4-4L4 16zM14 6l4 4',
  xoa: 'M5 7h14M9 7V4h6v3M7 7l1 13h8l1-13',
  tim: 'M11 18a7 7 0 1 0 0-14 7 7 0 0 0 0 14zM21 21l-5-5',
  excel: 'M6 3h9l4 4v14H6zM9 12l5 6M14 12l-5 6',
  dong: 'M6 6l12 12M18 6L6 18',
  lich: 'M5 5h14v15H5zM5 10h14M9 3v4M15 3v4'
}
</script>

<template>
  <svg :width="size" :height="size" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9"
       stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
    <path :d="paths[ten]" />
  </svg>
</template>
