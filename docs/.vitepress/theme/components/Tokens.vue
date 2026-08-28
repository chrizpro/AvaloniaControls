<script setup lang="ts">
import { onMounted, ref } from 'vue'

// Reads the resolved value of each custom property from the document rather than repeating hex
// values in markdown. It follows the theme toggle for the same reason the Avalonia version did:
// the page is meant to show what the tokens are right now, including any override.
const props = defineProps<{ tokens: { name: string; desc: string }[] }>()

const swatches = ref(props.tokens.map(t => ({ ...t, value: '' })))

function read() {
  const styles = getComputedStyle(document.documentElement)
  swatches.value = props.tokens.map(t => ({
    ...t,
    value: styles.getPropertyValue(`--${t.name}`).trim(),
  }))
}

onMounted(() => {
  read()
  // VitePress toggles `.dark` on <html>; re-read whenever that changes.
  const observer = new MutationObserver(read)
  observer.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] })
})
</script>

<template>
  <div class="kit-tokens">
    <div v-for="token in swatches" :key="token.name" class="kit-token">
      <span class="kit-token__swatch">
        <span class="kit-token__fill" :style="{ background: `var(--${token.name})` }" />
      </span>
      <span class="kit-token__text">
        <span class="kit-token__name">{{ token.name }}</span>
        <span class="kit-token__desc">{{ token.desc }}<template v-if="token.value"> · {{ token.value }}</template></span>
      </span>
    </div>
  </div>
</template>

<style scoped>
.kit-token__name,
.kit-token__desc {
  display: block;
}
</style>
