<script setup lang="ts">
import { onMounted, onBeforeUnmount, ref, watch } from 'vue'
import { useData, useRoute } from 'vitepress'
import { useColorMode } from '@vueuse/core'

// Share VitePress's storage key so its built-in mobile switch stays in sync.
const mode = useColorMode({ storageKey: 'vitepress-theme-appearance', emitAuto: true })
const { isDark } = useData()
const route = useRoute()
const panel = ref<HTMLDetailsElement>()
const width = ref('comfortable')
const textSize = ref('default')
const ready = ref(false)

function savePreferences() {
  document.documentElement.dataset.readingWidth = width.value
  document.documentElement.dataset.textSize = textSize.value
  try {
    localStorage.setItem('kit-docs-reading', JSON.stringify({ width: width.value, textSize: textSize.value }))
  } catch { /* Preferences still work when browser storage is unavailable. */ }
}
function close(event?: Event) {
  if (!panel.value?.open) return
  if (event?.type === 'pointerdown' && panel.value.contains(event.target as Node)) return
  panel.value.open = false
  if (event?.type === 'keydown') panel.value.querySelector('summary')?.focus()
}
function keydown(event: KeyboardEvent) {
  if (event.key === 'Escape') close(event)
}
function reset() {
  mode.value = 'auto'
  width.value = 'comfortable'
  textSize.value = 'default'
}
onMounted(() => {
  try {
    const saved = JSON.parse(localStorage.getItem('kit-docs-reading') || '{}')
    if (['comfortable', 'wide'].includes(saved.width)) width.value = saved.width
    if (['default', 'large'].includes(saved.textSize)) textSize.value = saved.textSize
  } catch { /* Ignore invalid or inaccessible saved preferences. */ }
  ready.value = true
  savePreferences()
  document.addEventListener('pointerdown', close)
  document.addEventListener('keydown', keydown)
})
watch([width, textSize], () => { if (ready.value) savePreferences() })
watch(() => route.path, () => close())
onBeforeUnmount(() => {
  document.removeEventListener('pointerdown', close)
  document.removeEventListener('keydown', keydown)
})
</script>

<template>
  <details ref="panel" class="kit-appearance">
    <summary aria-label="Appearance settings" title="Appearance settings">
      <svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round">
        <path d="M4 6h16M4 12h16M4 18h16"/><circle cx="9" cy="6" r="2"/><circle cx="15" cy="12" r="2"/><circle cx="9" cy="18" r="2"/>
      </svg>
    </summary>
    <div class="kit-appearance__panel">
      <div class="kit-appearance__heading"><strong>Make yourself at home</strong><button type="button" aria-label="Close appearance settings" @click="close()">×</button></div>
      <p>Set up your reading space.</p>
      <fieldset :disabled="!ready">
        <legend>Color mode</legend>
        <div class="kit-choice">
          <label v-for="option in [['auto', 'System'], ['light', 'Light'], ['dark', 'Dark']]" :key="option[0]">
            <input v-model="mode" type="radio" name="kit-mode" :value="option[0]"/><span>{{ option[1] }}</span>
          </label>
        </div>
      </fieldset>
      <fieldset :disabled="!ready">
        <legend>Reading width</legend>
        <div class="kit-choice">
          <label v-for="option in [['comfortable', 'Comfortable'], ['wide', 'Wide']]" :key="option[0]">
            <input v-model="width" type="radio" name="kit-width" :value="option[0]"/><span>{{ option[1] }}</span>
          </label>
        </div>
      </fieldset>
      <fieldset :disabled="!ready">
        <legend>Text size</legend>
        <div class="kit-choice">
          <label v-for="option in [['default', 'Default'], ['large', 'Larger']]" :key="option[0]">
            <input v-model="textSize" type="radio" name="kit-text" :value="option[0]"/><span>{{ option[1] }}</span>
          </label>
        </div>
      </fieldset>
      <div class="kit-appearance__footer"><span>{{ isDark ? 'Dark' : 'Light' }} appearance</span><button type="button" :disabled="!ready" @click="reset">Reset</button></div>
    </div>
  </details>
</template>
