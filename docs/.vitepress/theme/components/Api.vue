<script setup lang="ts">
import { computed } from 'vue'
// Compact member reference. Entries stay beside the explanatory prose so the docs can describe
// intent rather than reproduce XML comments; `kind` gives properties, methods, commands and events
// the vocabulary they actually use.
export interface ApiEntry {
  name: string
  type: string
  default?: string
  summary: string
  platform?: 'desktop' | 'mobile' | 'web'
}

const props = withDefaults(defineProps<{
  rows: ApiEntry[]
  kind?: 'properties' | 'methods' | 'commands' | 'events' | 'members'
}>(), {
  kind: 'properties',
})

const headings = {
  properties: ['Property', 'Type', 'Default', 'Description'],
  methods: ['Method', 'Returns', '', 'Description'],
  commands: ['Command', 'Type', '', 'Description'],
  events: ['Event', 'Arguments', '', 'Description'],
  members: ['Member', 'Type', 'Default', 'Description'],
} as const

// API reference rows should be scannable by name even when the prose keeps related
// declarations together in the source document.
const orderedRows = computed(() =>
  props.kind === 'properties' || props.kind === 'methods'
    ? [...props.rows].sort((left, right) => left.name.localeCompare(right.name, undefined, { sensitivity: 'base' }))
    : props.rows,
)
</script>

<template>
  <div class="kit-api">
    <table>
      <thead>
        <tr>
          <th>{{ headings[props.kind][0] }}</th>
          <th>{{ headings[props.kind][1] }}</th>
          <th v-if="headings[props.kind][2]">{{ headings[props.kind][2] }}</th>
          <th>{{ headings[props.kind][3] }}</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="row in orderedRows" :key="row.name">
          <td><code class="kit-api__name">{{ row.name }}</code></td>
          <td><code class="kit-api__type">{{ row.type }}</code></td>
          <td v-if="headings[props.kind][2]"><code class="kit-api__default">{{ row.default ?? '—' }}</code></td>
          <td>{{ row.summary }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.kit-api {
  overflow-x: auto;
  margin: 24px 0;
}

.kit-api table {
  width: 100%;
  display: table;
  border-collapse: collapse;
}

.kit-api th {
  text-align: left;
  font-size: 11px;
  letter-spacing: 0.04em;
  text-transform: uppercase;
  color: var(--vp-c-text-3);
  padding: 8px 12px;
  border-bottom: 1px solid var(--vp-c-divider);
}

.kit-api td {
  padding: 10px 12px;
  border-bottom: 1px solid var(--vp-c-divider);
  vertical-align: top;
  font-size: 14px;
}

.kit-api code {
  font-size: 12.5px;
  background: none;
  padding: 0;
}

.kit-api__type {
  color: var(--kit-brush-primary-text, var(--vp-c-brand-1));
}

.kit-api__default {
  color: var(--vp-c-text-3);
}
</style>
