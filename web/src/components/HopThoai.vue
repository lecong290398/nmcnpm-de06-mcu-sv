<script setup>
import Icon from './Icon.vue'
defineProps({ tieuDe: String, rong: { type: String, default: '640px' } })
const emit = defineEmits(['dong'])
</script>

<template>
  <div class="nen-mo" @click.self="emit('dong')" @keydown.esc="emit('dong')">
    <div class="hop-thoai" role="dialog" aria-modal="true" :style="{ width: `min(${rong}, 100%)` }">
      <div class="dau">
        <h3>{{ tieuDe }}</h3>
        <button class="nut-icon" title="Đóng" @click="emit('dong')"><Icon ten="dong" /></button>
      </div>
      <div class="than"><slot /></div>
      <div class="chan" v-if="$slots.chan"><slot name="chan" /></div>
    </div>
  </div>
</template>
