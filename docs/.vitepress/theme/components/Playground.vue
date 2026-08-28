<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'
import { withBase } from 'vitepress'

const props = withDefaults(defineProps<{
  /** Which control the playground app should open on. */
  control: string
  /** Height of the embedded frame once it is running, in pixels. */
  height?: number
  /** Poster image shown before the runtime is downloaded. */
  poster?: string
  posterDark?: string
}>(), {
  height: 620,
})

const loaded = ref(false)
const src = ref('')
const isDark = ref(false)

function url() {
  // The app reads both of these off its own URL, so the embedded frame opens on the right control
  // in the same theme as the page around it.
  const theme = isDark.value ? 'dark' : 'light'
  return withBase(`/playground/?control=${encodeURIComponent(props.control)}&theme=${theme}`)
}

function readTheme() {
  isDark.value = document.documentElement.classList.contains('dark')
}

// The playground is a separate Avalonia WebAssembly app, and it is not downloaded until someone
// asks for it: reading an API table should not cost a multi-megabyte runtime. The iframe also gives
// the canvas its own scroll context instead of floating it over the document.
function start() {
  readTheme()
  src.value = url()
  loaded.value = true
}

let observer: MutationObserver | undefined

onMounted(() => {
  readTheme()

  // Follow the site's theme toggle. Only the not-yet-loaded state and the full-screen link react —
  // reloading a running WebAssembly app to change its colours would be a poor trade, and the
  // playground has its own theme button for that.
  observer = new MutationObserver(readTheme)
  observer.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] })
})

onUnmounted(() => observer?.disconnect())
</script>

<template>
  <div class="kit-playground">
    <div class="kit-playground__bar">
      <span class="kit-playground__label">Interactive playground</span>
      <a class="kit-playground__link" :href="url()" target="_blank" rel="noopener">
        Open full screen ↗
      </a>
    </div>

    <div class="kit-playground__frame" :style="loaded ? { height: `${height}px` } : undefined">
      <iframe
        v-if="loaded"
        :src="src"
        :title="`${control} playground`"
        loading="lazy"
      />

      <button v-else type="button" class="kit-playground__start" @click="start">
        <img
          v-if="poster"
          class="kit-playground__poster kit-playground__poster--light"
          :src="withBase(poster)"
          alt=""
        />
        <img
          v-if="posterDark"
          class="kit-playground__poster kit-playground__poster--dark"
          :src="withBase(posterDark)"
          alt=""
        />
        <span class="kit-playground__cta">
          <strong>Run the {{ control }} playground</strong>
          <small>Loads the Avalonia WebAssembly runtime — a few megabytes, once per visit.</small>
        </span>
      </button>
    </div>
  </div>
</template>

<style scoped>
.kit-playground {
  margin: 24px 0;
  border: 1px solid var(--vp-c-divider);
  border-radius: var(--kit-radius-lg, 14px);
  overflow: hidden;
  background: var(--vp-c-bg-soft);
}

.kit-playground__bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  padding: 10px 16px;
  border-bottom: 1px solid var(--vp-c-divider);
  font-size: 13px;
}

.kit-playground__label {
  font-weight: 600;
  color: var(--vp-c-text-2);
}

.kit-playground__link {
  color: var(--kit-brush-primary-text, var(--vp-c-brand-1));
  font-weight: 600;
  text-decoration: none;
}

.kit-playground__link:hover {
  text-decoration: underline;
}

.kit-playground__frame iframe {
  display: block;
  width: 100%;
  height: 100%;
  border: 0;
}

/* Before it runs, the block is only as tall as the poster: a fixed frame height would letterbox a
   wide strip of controls inside a mostly empty box. */
.kit-playground__start {
  position: relative;
  display: block;
  width: 100%;
  padding: 0;
  border: 0;
  cursor: pointer;
  background: var(--kit-brush-surface-sunken, var(--vp-c-bg-alt));
  min-height: 220px;
}

.kit-playground__poster {
  display: block;
  width: 100%;
  height: auto;
  opacity: 0.4;
  transition: opacity 0.2s ease;
}

.kit-playground__poster--dark {
  display: none;
}

.dark .kit-playground__poster--light {
  display: none;
}

.dark .kit-playground__poster--dark {
  display: block;
}

.kit-playground__start:hover .kit-playground__poster {
  opacity: 0.25;
}

.kit-playground__cta {
  position: absolute;
  inset: 0;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 8px;
  text-align: center;
  padding: 16px;
}

.kit-playground__cta strong {
  display: inline-block;
  padding: 10px 18px;
  border-radius: var(--kit-radius-pill, 999px);
  background: var(--kit-brush-primary, var(--vp-c-brand-1));
  color: var(--kit-brush-foreground-on-accent, #fff);
  font-size: 14px;
  box-shadow: var(--kit-shadow-2);
}

.kit-playground__cta small {
  color: var(--vp-c-text-2);
  font-size: 12px;
  max-width: 34ch;
}
</style>
