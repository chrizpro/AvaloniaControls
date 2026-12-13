<script setup lang="ts">
import { withBase } from 'vitepress'
import { computed, ref } from 'vue'
import { categories, extensionCategories } from '../../components'

const props = defineProps<{ extensions?: boolean }>()
const catalog = computed(() => props.extensions ? extensionCategories : categories)
const query = ref('')
const normalize = (text: string) => text.toLowerCase().replace(/[\s-]/g, '')

// Each category keeps its alphabetical order; a search keeps only the matches and drops empty categories.
const groups = computed(() => {
  const search = normalize(query.value.trim())
  return catalog.value
    .map(category => ({
      ...category,
      items: category.items.filter(item => [item.text, ...(item.aliases ?? [])].some(name => normalize(name).includes(search))),
    }))
    .filter(category => category.items.length > 0)
})
const total = computed(() => catalog.value.reduce((sum, category) => sum + category.items.length, 0))
const shown = computed(() => groups.value.reduce((sum, category) => sum + category.items.length, 0))

// Each entry maps to one docs/components/*.md page. The SVG fragments are authored here so the
// catalog stays self-contained and every icon depicts the control it opens.
const icons: Record<string, string> = {
  "accordion": '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M7 8h10m-10 7h10m-7-9 2 2 2-2m-4 7 2 2 2-2"/>',
  "action-sheet": '<rect x="3" y="7" width="18" height="14" rx="2"/><path d="M8 11h8M8 15h8"/>',
  "alert": '<path d="M12 3 2.5 20h19L12 3Z"/><path d="M12 9v5m0 3h.01"/>',
  "area-chart": '<path d="M3 20h18M4 17l5-6 4 2 7-8v12H4Z"/>',
  "autocomplete": '<rect x="2" y="4" width="20" height="6" rx="2"/><path d="M5 7h6m-6 6h14m-14 4h10"/>',
  "avatar": '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="9" r="3"/><path d="M5.5 18c1.2-2.5 3.4-4 6.5-4s5.3 1.5 6.5 4"/>',
  "badge": '<rect x="3" y="6" width="18" height="12" rx="6"/><circle cx="12" cy="12" r="2"/>',
  "bar-chart": '<path d="M3 20h18M5 17v-6h3v6m3 0V6h3v11m3 0v-9h3v9"/>',
  "bottom-navigation": '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M2 15h20m-15 3h.01M12 18h.01M17 18h.01"/>',
  "box-plot": '<path d="M5 12h14M12 3v4m-2 0h4v10h-4V7Zm2 10v4M9 3h6m-6 18h6m1-9h4"/>',
  "breadcrumb": '<path d="m4 9 3 3-3 3m6-6 3 3-3 3m6-6 3 3-3 3"/>',
  "bubble-map": '<path d="M3 3v18h18"/><circle cx="7" cy="15" r="2"/><circle cx="14" cy="10" r="3"/><circle cx="19" cy="6" r="1"/>',
  "button": '<rect x="3" y="7" width="18" height="10" rx="3"/><path d="M9 12h6"/>',
  "calendar": '<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M7 3v4m10-4v4M3 10h18M8 14h.01M12 14h.01M16 14h.01M8 18h.01M12 18h.01"/>',
  "card": '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M3 9h18M7 13h7m-7 4h10"/>',
  "carousel": '<rect x="7" y="6" width="10" height="12" rx="2"/><path d="m4 9-3 3 3 3m16-6 3 3-3 3M11 10v5"/>',
  "checkbox": '<rect x="4" y="4" width="16" height="16" rx="2"/><path d="m8 12 3 3 5-6"/>',
  "chip": '<rect x="2" y="6" width="20" height="12" rx="6"/><path d="M8 12h6m3-2 2 2-2 2"/>',
  "color-picker": '<path d="M12 3a9 9 0 1 0 0 18h2a2 2 0 0 0 1-4 2 2 0 0 1 1-3h2a4 4 0 0 0 4-4c0-4-4-7-10-7Z"/><circle cx="7" cy="11" r="1"/><circle cx="11" cy="7" r="1"/><circle cx="17" cy="9" r="1"/>',
  "command-palette": '<path d="M3 3h18v18H3zM3 9h18M9 9v12M12 13h6M12 17h6"/>',
  "compare": '<rect x="2" y="4" width="20" height="16" rx="2"/><path d="M12 4v16m-3-8-2 2 2 2m6-4 2 2-2 2"/>',
  "context-menu": '<rect x="4" y="3" width="16" height="18" rx="2"/><path d="M8 8h8M8 12h8M8 16h5"/>',
  "data-grid": '<rect x="2" y="3" width="20" height="18" rx="1"/><path d="M2 9h20M2 15h20M9 3v18m6-12v12"/>',
  "data-view": '<path d="M3 3h18v18H3zM3 9h18M9 9v12M12 13h6M12 17h6"/>',
  "date-time-field": '<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M7 3v4m10-4v4M3 10h18m-13 5h3m3-1 3 3"/>',
  "dial": '<circle cx="12" cy="12" r="9"/><path d="M12 12 17 7M12 4v2m-6 6H4m16 0h-2"/>',
  "dialog": '<rect x="2" y="4" width="20" height="16" rx="2"/><path d="M2 9h20m-14 5h8m-4 3h4"/>',
  "divider": '<path d="M2 12h8m4 0h8"/><circle cx="12" cy="12" r="1"/>',
  "dropdown": '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M3 10h18m-5-4 2 2 2-2M7 14h8m-8 3h5"/>',
  "empty-state": '<rect x="3" y="4" width="18" height="16" rx="2"/><path d="M8 9h8m-6 4h4m-4 4h4"/>',
  "file-upload": '<path d="M5 3h9l5 5v13H5V3Z"/><path d="M14 3v5h5m-7 9v-7m-3 3 3-3 3 3"/>',
  "floating-action-button": '<circle cx="12" cy="12" r="9"/><path d="M12 7v10M7 12h10"/>',
  "heat-map": '<rect x="3" y="3" width="5" height="5"/><rect x="10" y="3" width="5" height="5"/><rect x="17" y="3" width="5" height="5"/><rect x="3" y="10" width="5" height="5"/><rect x="10" y="10" width="5" height="5"/><rect x="17" y="10" width="5" height="5"/><rect x="3" y="17" width="5" height="5"/><rect x="10" y="17" width="5" height="5"/><rect x="17" y="17" width="5" height="5"/>',
  "histogram": '<path d="M3 20h18M4 20v-4h3v4m0 0V9h3v11m0 0V5h3v15m0 0V9h3v11m0 0v-5h3v5"/>',
  "knob": '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="12" r="6"/><path d="m12 12 3-4"/>',
  "line-chart": '<path d="M3 20h18M4 16l5-5 4 3 6-8"/><circle cx="9" cy="11" r="1"/><circle cx="19" cy="6" r="1"/>',
  "list": '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M9 8h9M9 12h9M9 16h9M6 8h.01M6 12h.01M6 16h.01"/>',
  "meter-group": '<rect x="2" y="9" width="20" height="6" rx="3"/><path d="M9 9v6m6-6v6"/>',
  "navigation-drawer": '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M10 3v18M5 8h2m-2 4h2m-2 4h2"/>',
  "navigation-stack": '<rect x="4" y="5" width="14" height="16" rx="2"/><path d="M8 2h12v16m-9-9-3 4 3 4"/>',
  "numeric-field": '<rect x="2" y="5" width="20" height="14" rx="2"/><path d="M17 5v14M7 12h5m7-3h2m-2 6h2"/>',
  "otp-field": '<rect x="2" y="7" width="4" height="10" rx="1"/><rect x="10" y="7" width="4" height="10" rx="1"/><rect x="18" y="7" width="4" height="10" rx="1"/><path d="M4 12h.01m8 0h.01"/>',
  "page-indicator": '<circle cx="4" cy="12" r="1"/><circle cx="9" cy="12" r="1"/><circle cx="14" cy="12" r="2"/><circle cx="20" cy="12" r="1"/>',
  "pick-list": '<rect x="2" y="4" width="8" height="16" rx="1"/><rect x="14" y="4" width="8" height="16" rx="1"/><path d="M4 8h4m-4 4h4m8-4h4m-4 4h4m-9 3 2-3-2-3"/>',
  "pie-chart": '<path d="M11 3a9 9 0 1 0 10 10H11V3Z"/><path d="M14 3v7h7a8 8 0 0 0-7-7Z"/>',
  "popover": '<rect x="3" y="3" width="18" height="12" rx="2"/><path d="m9 15 3 4 3-4"/>',
  "progress": '<circle cx="12" cy="12" r="9" stroke-opacity=".35"/><path d="M12 3a9 9 0 0 1 9 9"/><path d="M7 12h5"/>',
  "pull-to-refresh": '<path d="M12 3v9m-4-4 4 4 4-4M4 17a8 8 0 0 0 16 0m-3 1 3-1 1 3"/>',
  "radar-chart": '<path d="m12 2 9.5 7-3.6 11H6.1L2.5 9 12 2Zm0 0v10m9.5-3L12 12m5.9 8L12 12m-5.9 8L12 12m-9.5-3L12 12m0-7 6 5-3 6H8l-2-5 6-6Z"/>',
  "radio-button": '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="12" r="4"/>',
  "rating": '<path d="m12 2 3 6 7 .9-5 4.8 1.2 7L12 17.4l-6.2 3.3 1.2-7-5-4.8L9 8l3-6Z"/>',
  "rich-text-editor": '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M2 9h20M6 6h.01M10 6h.01M6 13h12m-12 4h8"/>',
  "scatter-plot": '<path d="M3 3v18h18"/><circle cx="7" cy="15" r="1"/><circle cx="10" cy="9" r="1"/><circle cx="15" cy="12" r="1"/><circle cx="19" cy="6" r="1"/>',
  "search-bar": '<rect x="2" y="5" width="20" height="14" rx="7"/><circle cx="10" cy="12" r="3"/><path d="m12 14 3 3"/>',
  "sectioned-list": '<path d="M3 3h18v18H3zM3 9h18M3 16h18M7 6h8M7 12h11M7 19h7"/>',
  "segmented-control": '<rect x="2" y="6" width="20" height="12" rx="3"/><rect x="3" y="7" width="7" height="10" rx="2"/><path d="M16 10v4"/>',
  "sheet": '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M2 11h20m-13 3h6"/>',
  "skeleton": '<circle cx="6" cy="6" r="3"/><path d="M12 4h9M12 8h6M3 14h18M3 19h13"/>',
  "slide-to-confirm": '<rect x="2" y="8" width="20" height="8" rx="4"/><circle cx="7" cy="12" r="2.5"/><path d="m13 10 2 2-2 2m3-4 2 2-2 2"/>',
  "slider": '<path d="M3 12h18"/><circle cx="14" cy="12" r="4"/>',
  "sparkline": '<path d="M2 18h20M3 15l4-5 4 3 4-7 6 3"/><circle cx="21" cy="9" r="1"/>',
  "speed-dial": '<circle cx="16" cy="16" r="5"/><path d="M16 13v6m-3-3h6M5 4h.01M9 5h.01M5 9h.01"/>',
  "split-button": '<rect x="2" y="7" width="20" height="10" rx="3"/><path d="M16 7v10m2-6 2 2 2-2M6 12h6"/>',
  "splitter": '<rect x="2" y="4" width="20" height="16" rx="2"/><path d="M10 4v16m4-9v2"/>',
  "steps": '<circle cx="4" cy="12" r="2"/><circle cx="12" cy="12" r="2"/><circle cx="20" cy="12" r="2"/><path d="M6 12h4m4 0h4"/>',
  "swipe-action-row": '<rect x="2" y="6" width="16" height="12" rx="2"/><path d="M7 12h6m7-3 2 3-2 3"/>',
  "switch": '<rect x="2" y="7" width="20" height="10" rx="5"/><circle cx="16" cy="12" r="3"/>',
  "tabs": '<path d="M2 19h20M3 6h7v9H3zM10 9h6m2 0h4M10 15h12"/>',
  "text-area": '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M7 8h10M7 12h10M7 16h6"/>',
  "text-field": '<rect x="2" y="6" width="20" height="12" rx="2"/><path d="M7 10v5m-2-5h4m-4 5h4m4-3h5"/>',
  "time-field": '<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>',
  "timeline": '<path d="M6 3v18M10 6h10m-10 6h8m-8 6h10"/><circle cx="6" cy="6" r="2"/><circle cx="6" cy="12" r="2"/><circle cx="6" cy="18" r="2"/>',
  "toast-host": '<rect x="4" y="4" width="16" height="6" rx="2"/><rect x="2" y="12" width="20" height="8" rx="2"/><path d="M6 16h9"/>',
  "tooltip": '<path d="M3 4h18v13H10l-4 4v-4H3V4Z"/><path d="M8 10h8"/>',
  "top-app-bar": '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M2 10h20M5 6h3m9 0h2"/>',
  "tree": '<path d="M5 3v18m0-14h5m-5 6h5m-5 6h5"/><rect x="10" y="4" width="11" height="6" rx="1"/><rect x="10" y="11" width="11" height="6" rx="1"/><path d="M10 20h11"/>',
  "tree-grid": '<path d="M3 3h18v18H3zM3 9h18M9 9v12M12 13h6M12 17h6"/>',
  "tree-select": '<path d="M3 3h18v18H3zM3 9h18M9 9v12M12 13h6M12 17h6"/>',
}
</script>

<template>
  <div class="component-index">
    <div class="component-index__toolbar">
      <label class="component-index__filter">Find a component
        <input v-model="query" type="search" placeholder="Try button, password, snackbar, or chart…" />
      </label>
      <p class="component-index__count" role="status">{{ shown }} of {{ total }} components</p>
    </div>
    <section v-for="group in groups" :key="group.text" :id="group.text.toLowerCase().replace(/[^a-z]+/g, '-')" class="component-index__group">
      <h2>{{ group.text }} <small>{{ group.items.length }}</small></h2>
      <nav class="component-index__grid" :aria-label="group.text">
        <a v-for="item in group.items" :key="item.slug" :href="withBase(`/components/${item.slug}`)" class="component-index__item">
          <span class="component-index__icon" aria-hidden="true">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" v-html="icons[item.slug]" />
          </span>
          <span class="component-index__name">{{ item.text }}</span>
        </a>
      </nav>
    </section>
    <div v-if="groups.length === 0" class="component-index__empty">
      <p>No components match “{{ query }}”. Try a different name.</p>
      <button type="button" @click="query = ''">Clear filter</button>
    </div>
  </div>
</template>

<style scoped>
.component-index { margin-top: 24px; }
.component-index__toolbar { display: flex; align-items: flex-end; justify-content: space-between; flex-wrap: wrap; gap: 12px; margin-bottom: 20px; }
.component-index__filter { display: flex; flex-direction: column; gap: 8px; width: min(100%, 360px); font-size: 13px; font-weight: 600; }
.component-index__filter input { min-height: 44px; padding: 10px 13px; border: 1px solid var(--vp-c-divider); border-radius: 8px; background: var(--vp-c-bg); color: var(--vp-c-text-1); font: inherit; font-weight: 400; }
.component-index__filter input::placeholder { color: var(--vp-c-text-2); }
.component-index__empty { padding: 24px; border: 1px dashed var(--vp-c-divider); border-radius: 8px; font-size: 14px; }
.component-index__empty button { color: var(--vp-c-brand-1); font-weight: 600; cursor: pointer; }
.component-index__count { margin: 0 0 14px; color: var(--vp-c-text-2); font-size: 13px; }
.component-index__group { margin: 0 0 28px; }
.component-index__group h2 { margin: 0 0 12px; padding: 0; border: 0; font-size: 18px; letter-spacing: 0; }
.component-index__group h2 small { margin-left: 8px; color: var(--vp-c-text-2); font-size: 13px; font-weight: 500; }
.component-index__grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(205px, 1fr)); gap: 8px; }
.component-index__item { display: flex; min-height: 64px; align-items: center; gap: 14px; padding: 9px 12px; border: 1px solid var(--vp-c-divider); border-radius: var(--kit-radius-md, 10px); color: var(--vp-c-text-1); background: var(--vp-c-bg); text-decoration: none; font-size: 14px; font-weight: 550; line-height: 1.3; }
.component-index__item:hover { border-color: var(--kit-brush-primary); background: var(--kit-brush-primary-subtle); color: var(--vp-c-text-1); }
.component-index__item:focus-visible { outline: 2px solid var(--kit-brush-focus-ring); outline-offset: 2px; }
.component-index__icon { display: grid; place-items: center; width: 42px; height: 42px; flex: 0 0 42px; border-radius: var(--kit-radius-sm, 6px); color: var(--kit-brush-primary-text); background: var(--kit-brush-primary-subtle); }
.component-index__icon svg { width: 23px; height: 23px; }
.component-index__name { min-width: 0; }
@media (max-width: 480px) { .component-index__grid { grid-template-columns: 1fr 1fr; } .component-index__item { flex-direction: column; align-items: flex-start; gap: 8px; min-height: 100px; } }
</style>
