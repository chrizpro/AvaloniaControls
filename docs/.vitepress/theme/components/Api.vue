<script setup lang="ts">
// Property reference. Authored beside the prose in markdown rather than generated from the XML
// docs: with three controls the generator would be more machinery than the thing it replaces.
// Worth revisiting once the component count makes hand-authoring the real cost.
export interface ApiEntry {
  name: string
  type: string
  default?: string
  summary: string
  platform?: 'desktop' | 'mobile' | 'web'
}

defineProps<{ rows: ApiEntry[] }>()
</script>

<template>
  <div class="kit-api">
    <table>
      <thead>
        <tr>
          <th>Property</th>
          <th>Type</th>
          <th>Default</th>
          <th>Description</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="row in rows" :key="row.name">
          <td><code class="kit-api__name">{{ row.name }}</code></td>
          <td><code class="kit-api__type">{{ row.type }}</code></td>
          <td><code class="kit-api__default">{{ row.default ?? '—' }}</code></td>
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
