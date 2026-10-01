<script setup lang="ts">
import { withBase } from 'vitepress'

// Each entry maps to one docs/components/*.md page. The SVG fragments are authored here so the
// catalogue stays self-contained and every icon depicts the control it opens.
const components = [
  ['Accordion', 'accordion', '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M7 8h10m-10 7h10m-7-9 2 2 2-2m-4 7 2 2 2-2"/>'],
  ['Action sheet', 'action-sheet', '<rect x="3" y="7" width="18" height="14" rx="2"/><path d="M8 11h8M8 15h8"/>'],
  ['Alert', 'alert', '<path d="M12 3 2.5 20h19L12 3Z"/><path d="M12 9v5m0 3h.01"/>'],
  ['Area chart', 'area-chart', '<path d="M3 20h18M4 17l5-6 4 2 7-8v12H4Z"/>'],
  ['Avatar', 'avatar', '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="9" r="3"/><path d="M5.5 18c1.2-2.5 3.4-4 6.5-4s5.3 1.5 6.5 4"/>'],
  ['Badge', 'badge', '<rect x="3" y="6" width="18" height="12" rx="6"/><circle cx="12" cy="12" r="2"/>'],
  ['Bar chart', 'bar-chart', '<path d="M3 20h18M5 17v-6h3v6m3 0V6h3v11m3 0v-9h3v9"/>'],
  ['Bottom navigation', 'bottom-navigation', '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M2 15h20m-15 3h.01M12 18h.01M17 18h.01"/>'],
  ['Box plot', 'box-plot', '<path d="M5 12h14M12 3v4m-2 0h4v10h-4V7Zm2 10v4M9 3h6m-6 18h6m1-9h4"/>'],
  ['Breadcrumb', 'breadcrumb', '<path d="m4 9 3 3-3 3m6-6 3 3-3 3m6-6 3 3-3 3"/>'],
  ['Bubble map', 'bubble-map', '<path d="M3 3v18h18"/><circle cx="7" cy="15" r="2"/><circle cx="14" cy="10" r="3"/><circle cx="19" cy="6" r="1"/>'],
  ['Button', 'button', '<rect x="3" y="7" width="18" height="10" rx="3"/><path d="M9 12h6"/>'],
  ['Card', 'card', '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M3 9h18M7 13h7m-7 4h10"/>'],
  ['Checkbox', 'checkbox', '<rect x="4" y="4" width="16" height="16" rx="2"/><path d="m8 12 3 3 5-6"/>'],
  ['Chip', 'chip', '<rect x="2" y="6" width="20" height="12" rx="6"/><path d="M8 12h6m3-2 2 2-2 2"/>'],
  ['Color picker', 'color-picker', '<path d="M12 3a9 9 0 1 0 0 18h2a2 2 0 0 0 1-4 2 2 0 0 1 1-3h2a4 4 0 0 0 4-4c0-4-4-7-10-7Z"/><circle cx="7" cy="11" r="1"/><circle cx="11" cy="7" r="1"/><circle cx="17" cy="9" r="1"/>'],
  ['Context menu', 'context-menu', '<rect x="4" y="3" width="16" height="18" rx="2"/><path d="M8 8h8M8 12h8M8 16h5"/>'],
  ['Data grid', 'data-grid', '<rect x="2" y="3" width="20" height="18" rx="1"/><path d="M2 9h20M2 15h20M9 3v18m6-12v12"/>'],
  ['Date and time fields', 'date-field', '<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M7 3v4m10-4v4M3 10h18m-13 5h3m3-1 3 3"/>'],
  ['Dial', 'dial', '<circle cx="12" cy="12" r="9"/><path d="M12 12 17 7M12 4v2m-6 6H4m16 0h-2"/>'],
  ['Dialog', 'dialog', '<rect x="2" y="4" width="20" height="16" rx="2"/><path d="M2 9h20m-14 5h8m-4 3h4"/>'],
  ['Divider', 'divider', '<path d="M2 12h8m4 0h8"/><circle cx="12" cy="12" r="1"/>'],
  ['Dropdown', 'dropdown', '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M3 10h18m-5-4 2 2 2-2M7 14h8m-8 3h5"/>'],
  ['Empty state', 'empty-state', '<rect x="3" y="4" width="18" height="16" rx="2"/><path d="M8 9h8m-6 4h4m-4 4h4"/>'],
  ['Expansion panel', 'expansion-panel', '<rect x="3" y="4" width="18" height="16" rx="2"/><path d="M3 10h18m-11-4 2 2 2-2m-8 7h10"/>'],
  ['File upload', 'file-upload', '<path d="M5 3h9l5 5v13H5V3Z"/><path d="M14 3v5h5m-7 9v-7m-3 3 3-3 3 3"/>'],
  ['Floating action button', 'floating-action-button', '<circle cx="12" cy="12" r="9"/><path d="M12 7v10M7 12h10"/>'],
  ['Heat map', 'heat-map', '<rect x="3" y="3" width="5" height="5"/><rect x="10" y="3" width="5" height="5"/><rect x="17" y="3" width="5" height="5"/><rect x="3" y="10" width="5" height="5"/><rect x="10" y="10" width="5" height="5"/><rect x="17" y="10" width="5" height="5"/><rect x="3" y="17" width="5" height="5"/><rect x="10" y="17" width="5" height="5"/><rect x="17" y="17" width="5" height="5"/>'],
  ['Histogram', 'histogram', '<path d="M3 20h18M4 20v-4h3v4m0 0V9h3v11m0 0V5h3v15m0 0V9h3v11m0 0v-5h3v5"/>'],
  ['Knob', 'knob', '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="12" r="6"/><path d="m12 12 3-4"/>'],
  ['Line chart', 'line-chart', '<path d="M3 20h18M4 16l5-5 4 3 6-8"/><circle cx="9" cy="11" r="1"/><circle cx="19" cy="6" r="1"/>'],
  ['Linear progress', 'linear-progress', '<rect x="2" y="10" width="20" height="4" rx="2"/><path d="M4 12h10"/>'],
  ['List', 'list', '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M9 8h9M9 12h9M9 16h9M6 8h.01M6 12h.01M6 16h.01"/>'],
  ['List item', 'list-item', '<rect x="3" y="4" width="18" height="16" rx="2"/><circle cx="7" cy="9" r="1"/><path d="M11 9h7M6 15h12"/>'],
  ['Navigation drawer', 'navigation-drawer', '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M10 3v18M5 8h2m-2 4h2m-2 4h2"/>'],
  ['Navigation stack', 'navigation-stack', '<rect x="4" y="5" width="14" height="16" rx="2"/><path d="M8 2h12v16m-9-9-3 4 3 4"/>'],
  ['Numeric field', 'numeric-field', '<rect x="2" y="5" width="20" height="14" rx="2"/><path d="M17 5v14M7 12h5m7-3h2m-2 6h2"/>'],
  ['Page indicator', 'page-indicator', '<circle cx="4" cy="12" r="1"/><circle cx="9" cy="12" r="1"/><circle cx="14" cy="12" r="2"/><circle cx="20" cy="12" r="1"/>'],
  ['Pager', 'pager', '<rect x="7" y="6" width="10" height="12" rx="2"/><path d="m4 9-3 3 3 3m16-6 3 3-3 3M11 10v5"/>'],
  ['Password field', 'password-field', '<rect x="3" y="9" width="18" height="12" rx="2"/><path d="M7 9V6a5 5 0 0 1 10 0v3m-5 5v3"/>'],
  ['Pick list', 'pick-list', '<rect x="2" y="4" width="8" height="16" rx="1"/><rect x="14" y="4" width="8" height="16" rx="1"/><path d="M4 8h4m-4 4h4m8-4h4m-4 4h4m-9 3 2-3-2-3"/>'],
  ['Pie chart', 'pie-chart', '<path d="M11 3a9 9 0 1 0 10 10H11V3Z"/><path d="M14 3v7h7a8 8 0 0 0-7-7Z"/>'],
  ['PIN field', 'pin-field', '<rect x="2" y="7" width="4" height="10" rx="1"/><rect x="10" y="7" width="4" height="10" rx="1"/><rect x="18" y="7" width="4" height="10" rx="1"/><path d="M4 12h.01m8 0h.01"/>'],
  ['Progress ring', 'progress-ring', '<circle cx="12" cy="12" r="9" stroke-opacity=".35"/><path d="M12 3a9 9 0 0 1 9 9"/>'],
  ['Pull to refresh', 'pull-to-refresh', '<path d="M12 3v9m-4-4 4 4 4-4M4 17a8 8 0 0 0 16 0m-3 1 3-1 1 3"/>'],
  ['Radio button', 'radio-button', '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="12" r="4"/>'],
  ['Rating', 'rating', '<path d="m12 2 3 6 7 .9-5 4.8 1.2 7L12 17.4l-6.2 3.3 1.2-7-5-4.8L9 8l3-6Z"/>'],
  ['Rich text editor', 'rich-text-editor', '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M2 9h20M6 6h.01M10 6h.01M6 13h12m-12 4h8"/>'],
  ['Scatter plot', 'scatter-plot', '<path d="M3 3v18h18"/><circle cx="7" cy="15" r="1"/><circle cx="10" cy="9" r="1"/><circle cx="15" cy="12" r="1"/><circle cx="19" cy="6" r="1"/>'],
  ['Search bar', 'search-bar', '<rect x="2" y="5" width="20" height="14" rx="7"/><circle cx="10" cy="12" r="3"/><path d="m12 14 3 3"/>'],
  ['Sectioned list', 'sectioned-list', '<path d="M3 3h18v18H3zM3 9h18M3 16h18M7 6h8M7 12h11M7 19h7"/>'],
  ['Segmented button', 'segmented-button', '<rect x="2" y="7" width="20" height="10" rx="5"/><path d="M9 7v10m6-10v10"/>'],
  ['Segmented control', 'segmented-control', '<rect x="2" y="6" width="20" height="12" rx="3"/><rect x="3" y="7" width="7" height="10" rx="2"/><path d="M16 10v4"/>'],
  ['Settings row', 'settings-row', '<path d="M3 6h18M3 12h18M3 18h18"/><circle cx="8" cy="6" r="2"/><circle cx="16" cy="12" r="2"/><circle cx="10" cy="18" r="2"/>'],
  ['Sheet', 'sheet', '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M2 11h20m-13 3h6"/>'],
  ['Skeleton', 'skeleton', '<circle cx="6" cy="6" r="3"/><path d="M12 4h9M12 8h6M3 14h18M3 19h13"/>'],
  ['Slider', 'slider', '<path d="M3 12h18"/><circle cx="14" cy="12" r="4"/>'],
  ['Snackbar', 'snackbar', '<rect x="2" y="8" width="20" height="11" rx="3"/><path d="M6 13h9m3 0h1"/>'],
  ['Sparkline', 'sparkline', '<path d="M2 18h20M3 15l4-5 4 3 4-7 6 3"/><circle cx="21" cy="9" r="1"/>'],
  ['Speed dial', 'speed-dial', '<circle cx="16" cy="16" r="5"/><path d="M16 13v6m-3-3h6M5 4h.01M9 5h.01M5 9h.01"/>'],
  ['Split button', 'split-button', '<rect x="2" y="7" width="20" height="10" rx="3"/><path d="M16 7v10m2-6 2 2 2-2M6 12h6"/>'],
  ['Stepper', 'stepper', '<rect x="2" y="7" width="20" height="10" rx="2"/><path d="M7 12H4m9 0h1m5-2v4m-2-2h4"/>'],
  ['Steps', 'steps', '<circle cx="4" cy="12" r="2"/><circle cx="12" cy="12" r="2"/><circle cx="20" cy="12" r="2"/><path d="M6 12h4m4 0h4"/>'],
  ['Swipe action row', 'swipe-action-row', '<rect x="2" y="6" width="16" height="12" rx="2"/><path d="M7 12h6m7-3 2 3-2 3"/>'],
  ['Switch', 'switch', '<rect x="2" y="7" width="20" height="10" rx="5"/><circle cx="16" cy="12" r="3"/>'],
  ['Tabs', 'tabs', '<path d="M2 19h20M3 6h7v9H3zM10 9h6m2 0h4M10 15h12"/>'],
  ['Text area', 'text-area', '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M7 8h10M7 12h10M7 16h6"/>'],
  ['Text field', 'text-field', '<rect x="2" y="6" width="20" height="12" rx="2"/><path d="M7 10v5m-2-5h4m-4 5h4m4-3h5"/>'],
  ['Timeline', 'timeline', '<path d="M6 3v18M10 6h10m-10 6h8m-8 6h10"/><circle cx="6" cy="6" r="2"/><circle cx="6" cy="12" r="2"/><circle cx="6" cy="18" r="2"/>'],
  ['Toast host', 'toast-host', '<rect x="4" y="4" width="16" height="6" rx="2"/><rect x="2" y="12" width="20" height="8" rx="2"/><path d="M6 16h9"/>'],
  ['Tooltip', 'tooltip', '<path d="M3 4h18v13H10l-4 4v-4H3V4Z"/><path d="M8 10h8"/>'],
  ['Top app bar', 'top-app-bar', '<rect x="2" y="3" width="20" height="18" rx="2"/><path d="M2 10h20M5 6h3m9 0h2"/>'],
  ['Tree', 'tree', '<path d="M5 3v18m0-14h5m-5 6h5m-5 6h5"/><rect x="10" y="4" width="11" height="6" rx="1"/><rect x="10" y="11" width="11" height="6" rx="1"/><path d="M10 20h11"/>'],
] as const
</script>

<template>
  <div class="component-index">
    <p class="component-index__count">{{ components.length }} components · A–Z</p>
    <nav class="component-index__grid" aria-label="All components">
      <a v-for="[name, slug, icon] in components" :key="slug" :href="withBase(`/components/${slug}`)" class="component-index__item">
        <span class="component-index__icon" aria-hidden="true">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" v-html="icon" />
        </span>
        <span class="component-index__name">{{ name }}</span>
      </a>
    </nav>
  </div>
</template>

<style scoped>
.component-index { margin-top: 24px; }
.component-index__count { margin: 0 0 14px; color: var(--vp-c-text-2); font-size: 13px; }
.component-index__grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(205px, 1fr)); gap: 8px; }
.component-index__item { display: flex; min-height: 64px; align-items: center; gap: 14px; padding: 9px 12px; border: 1px solid var(--vp-c-divider); border-radius: var(--kit-radius-md, 10px); color: var(--vp-c-text-1); background: var(--vp-c-bg); text-decoration: none; font-size: 14px; font-weight: 550; line-height: 1.3; }
.component-index__item:hover { border-color: var(--kit-brush-primary); background: var(--kit-brush-primary-subtle); color: var(--vp-c-text-1); }
.component-index__item:focus-visible { outline: 2px solid var(--kit-brush-focus-ring); outline-offset: 2px; }
.component-index__icon { display: grid; place-items: center; width: 42px; height: 42px; flex: 0 0 42px; border-radius: var(--kit-radius-sm, 6px); color: var(--kit-brush-primary-text); background: var(--kit-brush-primary-subtle); }
.component-index__icon svg { width: 23px; height: 23px; }
.component-index__name { min-width: 0; }
@media (max-width: 480px) { .component-index__grid { grid-template-columns: 1fr 1fr; } .component-index__item { flex-direction: column; align-items: flex-start; gap: 8px; min-height: 100px; } }
</style>
