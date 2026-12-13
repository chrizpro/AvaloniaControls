<script setup lang="ts">
import { withBase } from 'vitepress'

// A grid of cards for the front page of a section: a title, a sentence, and where it leads. The
// optional `tag` is a small label above the title ("Concept", "Reference", "Guide").
defineProps<{
  items: { title: string; text: string; link: string; tag?: string }[]
}>()
</script>

<template>
  <div class="section-cards">
    <a v-for="item in items" :key="item.link" :href="withBase(item.link)" class="section-cards__item">
      <span v-if="item.tag" class="section-cards__tag">{{ item.tag }}</span>
      <strong>{{ item.title }}</strong>
      <span class="section-cards__text">{{ item.text }}</span>
    </a>
  </div>
</template>

<style scoped>
.section-cards { display: grid; grid-template-columns: repeat(auto-fill, minmax(260px, 1fr)); gap: 14px; margin: 20px 0 28px; }
.section-cards__item { display: flex; flex-direction: column; gap: 6px; padding: 16px 18px; border: 1px solid var(--vp-c-divider); border-radius: var(--kit-radius-lg, 14px); background: var(--vp-c-bg-soft); color: var(--vp-c-text-1); text-decoration: none; }
.section-cards__item:hover { border-color: var(--kit-brush-primary); background: var(--kit-brush-primary-subtle); }
.section-cards__item:focus-visible { outline: 2px solid var(--kit-brush-focus-ring); outline-offset: 2px; }
.section-cards__tag { color: var(--kit-brush-primary-text); font-size: 11px; font-weight: 700; letter-spacing: .05em; text-transform: uppercase; }
.section-cards__item strong { font-size: 16px; line-height: 1.35; }
.section-cards__text { color: var(--vp-c-text-2); font-size: 13.5px; line-height: 1.55; }
</style>
