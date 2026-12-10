<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref, watch } from 'vue'
import { withBase } from 'vitepress'
import { liveExample } from '../liveExample'

type DeviceId = 'desktop' | 'tablet' | 'phone'

const props = withDefaults(defineProps<{
  /** Route the playground app opens on, e.g. "button-emphasis". */
  example: string
  /** Poster shown until someone runs it. Also the section's reference figure. */
  poster: string
  posterDark?: string
  /** Height of the live desktop frame, in pixels. Device frames use the device's own height. */
  height?: number
  /** Optional caption under the poster. */
  caption?: string
  /** Which device the example starts on. */
  device?: DeviceId
  /** Restrict a platform-specific example to the phone frame. */
  phoneOnly?: boolean
}>(), {
  height: 560,
  device: 'desktop',
  phoneOnly: false,
})

/**
 * Real logical sizes, and the `?platform=` each one passes to the app.
 *
 * The app forces its adaptive axis from that parameter rather than inferring anything from the
 * frame, because a WebAssembly build reports its platform as the browser however narrow you make
 * it. Forcing it is what makes the phone frame run the phone code path instead of a squashed
 * desktop one.
 */
const DEVICES: Record<DeviceId, { label: string; platform: string | null; width: number; height: number }> = {
  desktop: { label: 'Desktop', platform: null, width: 0, height: 0 },
  tablet: { label: 'Tablet', platform: 'tablet', width: 834, height: 1112 },
  phone: { label: 'Phone', platform: 'mobile', width: 390, height: 844 },
}

// Only one example runs at a time on a page. Each live one is a whole Avalonia WebAssembly runtime
// in its own frame — tens of megabytes of heap apiece — so several idling behind scrolled-past
// headings would make the page worse than the static figures it replaced. Starting one stops the
// last; the assets come from the HTTP cache, so coming back to an example is quick.
const running = computed(() => liveExample.value === props.example)

const isDark = ref(false)
const src = ref('')
const device = ref<DeviceId>(props.phoneOnly ? 'phone' : props.device)
const landscape = ref(false)

const frame = ref<HTMLElement | null>(null)
const available = ref(0)

const preset = computed(() => DEVICES[device.value])
const isDeviceFrame = computed(() => device.value !== 'desktop')

const size = computed(() => {
  const { width, height } = preset.value
  return landscape.value ? { width: height, height: width } : { width, height }
})

// A device frame keeps its own pixel size and is scaled down to fit the column. Scaling the frame
// rather than resizing it is deliberate: the app inside still lays out at 390 CSS pixels, so what
// you see is a phone rendered small, not a phone-shaped desktop window.
// Properties, preview and code now stack, so a frame needs room for all three. A page's own height
// is a minimum for a simple control, never less than this.
const frameHeight = computed(() => Math.max(props.height, 700))

const scale = computed(() => {
  if (!isDeviceFrame.value || !available.value) return 1
  return Math.min(1, available.value / (size.value.width + 24))
})

function url(): string {
  const theme = isDark.value ? 'dark' : 'light'
  const platform = preset.value.platform
  const query = `control=${encodeURIComponent(props.example)}&theme=${theme}` +
    (platform ? `&platform=${platform}` : '')

  // The explicit filename matters. VitePress's dev server does not resolve a directory path in
  // docs/public to its index.html — it hands back the SPA shell, which renders VitePress's own 404
  // page inside the frame. The built site resolves either form, so this one works in both.
  // The Browser publish replaces fingerprinted runtime assets. A fresh document request ensures an
  // iframe never starts from an older cached index/main.js pair that still names removed assets.
  return withBase(`/playground/index.html?${query}&v=${Date.now()}`)
}

function readTheme() {
  isDark.value = document.documentElement.classList.contains('dark')
}

function start() {
  readTheme()
  src.value = url()
  liveExample.value = props.example
}

function stop() {
  liveExample.value = null
}

// The app reads its platform once at startup, so switching devices has to reload the frame. That is
// the honest cost of the app being a real build rather than a simulation of one.
function choose(id: DeviceId) {
  if (props.phoneOnly && id !== 'phone') return
  if (device.value === id) return
  device.value = id
  if (id === 'desktop') landscape.value = false
  if (running.value) src.value = url()
}

function rotate() {
  landscape.value = !landscape.value
}

// Handing the frame back when another example takes over frees the runtime rather than leaving it
// parked off screen.
watch(running, isRunning => {
  if (!isRunning) src.value = ''
})

let themeObserver: MutationObserver | undefined
let sizeObserver: ResizeObserver | undefined

onMounted(() => {
  readTheme()

  themeObserver = new MutationObserver(readTheme)
  themeObserver.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] })

  if (frame.value) {
    sizeObserver = new ResizeObserver(entries => {
      available.value = entries[0].contentRect.width
    })
    sizeObserver.observe(frame.value)
  }
})

onUnmounted(() => {
  themeObserver?.disconnect()
  sizeObserver?.disconnect()
})
</script>

<template>
  <div class="kit-example">
    <div class="kit-example__bar">
      <div class="kit-example__devices" role="group" aria-label="Preview device">
        <button
          v-for="(entry, id) in DEVICES"
          :key="id"
          type="button"
          class="kit-example__device"
          :class="{ 'is-active': device === id }"
          :disabled="phoneOnly && id !== 'phone'"
          :aria-pressed="device === id"
          @click="choose(id as DeviceId)"
        >{{ entry.label }}</button>

        <button
          v-if="isDeviceFrame"
          type="button"
          class="kit-example__device kit-example__rotate"
          :class="{ 'is-active': landscape }"
          :aria-pressed="landscape"
          title="Rotate"
          @click="rotate"
        >&#10561;</button>
      </div>

      <div class="kit-example__actions">
        <a
          v-if="running"
          class="kit-example__link"
          :href="url()"
          target="_blank"
          rel="noopener"
        >Full screen &#8599;</a>

        <button v-if="running" type="button" class="kit-example__stop" @click="stop">Stop</button>
        <button v-else type="button" class="kit-example__run" @click="start">Try it</button>
      </div>
    </div>

    <div ref="frame" class="kit-example__body">
      <!-- Not running: the section's own figure, which is what "Try it" replaces in place. -->
      <button v-if="!running" type="button" class="kit-example__poster" @click="start">
        <img class="kit-example__img kit-example__img--light" :src="withBase(poster)" alt="" />
        <img
          v-if="posterDark"
          class="kit-example__img kit-example__img--dark"
          :src="withBase(posterDark)"
          alt=""
        />
      </button>

      <!-- Running on desktop: the app fills the column. -->
      <div v-else-if="!isDeviceFrame" class="kit-example__fluid" :style="{ height: `${frameHeight}px` }">
        <iframe :src="src" :title="`${example} example`" loading="lazy" />
      </div>

      <!-- Running on a device: a fixed-size screen inside a neutral bezel, scaled to fit. -->
      <div v-else class="kit-example__stage" :style="{ height: `${(size.height + 24) * scale}px` }">
        <div
          class="kit-example__device-frame"
          :style="{
            width: `${size.width + 24}px`,
            height: `${size.height + 24}px`,
            transform: `scale(${scale})`,
          }"
        >
          <div class="kit-example__screen">
            <iframe :src="src" :title="`${example} example`" loading="lazy" />
          </div>
        </div>
      </div>
    </div>

    <p v-if="running && isDeviceFrame" class="kit-example__caption">
      Real layout at {{ size.width }}&times;{{ size.height }} with touch input and compact density
      forced &mdash; the same code path a phone runs. Your mouse still fires hover states that a
      finger never would, and there is no system keyboard or safe-area inset here.
    </p>

    <p v-else-if="caption && !running" class="kit-example__caption">{{ caption }}</p>
  </div>
</template>

<style scoped>
.kit-example {
  margin: 20px 0;
  border: 1px solid var(--vp-c-divider);
  border-radius: var(--kit-radius-lg, 14px);
  background: var(--vp-c-bg-soft);
  overflow: hidden;
}

.kit-example__bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  padding: 7px 8px;
  border-bottom: 1px solid var(--vp-c-divider);
}

.kit-example__devices {
  display: flex;
  gap: 2px;
  padding: 2px;
  border-radius: 999px;
  background: var(--vp-c-bg-alt);
}

.kit-example__device {
  padding: 4px 11px;
  border: 0;
  border-radius: 999px;
  background: transparent;
  color: var(--vp-c-text-2);
  font-size: 12.5px;
  font-weight: 500;
  cursor: pointer;
}

.kit-example__device:hover {
  color: var(--vp-c-text-1);
}

.kit-example__device:disabled {
  opacity: 0.38;
  cursor: not-allowed;
}

.kit-example__device.is-active {
  background: var(--vp-c-bg);
  color: var(--vp-c-text-1);
  box-shadow: 0 1px 2px rgb(0 0 0 / 12%);
}

.kit-example__rotate {
  padding: 4px 9px;
  font-size: 14px;
  line-height: 1;
}

.kit-example__actions {
  display: flex;
  align-items: center;
  gap: 10px;
}

.kit-example__link {
  color: var(--vp-c-text-2);
  font-size: 12.5px;
  font-weight: 500;
  text-decoration: none;
  white-space: nowrap;
}

.kit-example__link:hover {
  color: var(--vp-c-text-1);
}

.kit-example__run,
.kit-example__stop {
  padding: 5px 14px;
  border: 0;
  border-radius: 999px;
  font-size: 12.5px;
  font-weight: 600;
  cursor: pointer;
}

.kit-example__run {
  background: var(--kit-brush-primary, var(--vp-c-brand-1));
  color: var(--kit-brush-foreground-on-accent, #fff);
}

.kit-example__stop {
  background: transparent;
  border: 1px solid var(--vp-c-divider);
  color: var(--vp-c-text-2);
}

.kit-example__stop:hover {
  color: var(--vp-c-text-1);
}

.kit-example__body {
  background: var(--kit-brush-surface, var(--vp-c-bg));
}

.kit-example__fluid iframe,
.kit-example__screen iframe {
  display: block;
  width: 100%;
  height: 100%;
  border: 0;
}

/* The poster is the section's own figure, so the still frame and the live frame are painted by the
   same controls. Clicking it is the same as pressing "Try it". */
.kit-example__poster {
  display: block;
  width: 100%;
  padding: 10px 6px;
  border: 0;
  background: transparent;
  cursor: pointer;
}

.kit-example__img {
  display: block;
  width: 100%;
  max-width: 100%;
  height: auto;
  margin-inline: auto;
}

.kit-example__img--dark {
  display: none;
}

.dark .kit-example__img--light {
  display: none;
}

.dark .kit-example__img--dark {
  display: block;
}

/* The stage reserves the scaled height; the frame keeps its true pixel size so the app inside lays
   out at real device dimensions. */
.kit-example__stage {
  display: flex;
  justify-content: center;
  padding: 16px 0;
  background: var(--vp-c-bg-alt);
}

.kit-example__device-frame {
  flex: none;
  padding: 12px;
  border-radius: 30px;
  background: var(--vp-c-gray-1, #e3e3e5);
  box-shadow: 0 8px 30px rgb(0 0 0 / 18%);
  transform-origin: top center;
}

.dark .kit-example__device-frame {
  background: #2a2a30;
}

/* Deliberately a plain bezel. A photorealistic handset would imply a fidelity this does not have,
   and would look dated long before the controls do. */
.kit-example__screen {
  width: 100%;
  height: 100%;
  overflow: hidden;
  border-radius: 20px;
  background: var(--vp-c-bg);
}

.kit-example__caption {
  margin: 0;
  padding: 10px 14px 12px;
  border-top: 1px solid var(--vp-c-divider);
  color: var(--vp-c-text-2);
  font-size: 12.5px;
  line-height: 1.6;
}
</style>
