<script setup lang="ts">
import { computed } from 'vue'
import { withBase } from 'vitepress'
import { data as posts } from '../posts.data'

// The newest few posts, for the home page.
const props = withDefaults(defineProps<{ count?: number }>(), { count: 3 })
const latest = computed(() => posts.slice(0, props.count))

const format = (time: number) =>
  new Date(time).toLocaleDateString('en-GB', { day: 'numeric', month: 'short', year: 'numeric', timeZone: 'UTC' })
</script>

<template>
  <div class="latest-posts">
    <a v-for="post in latest" :key="post.url" :href="withBase(post.url)" class="latest-posts__item">
      <time :datetime="post.date">{{ format(post.time) }}</time>
      <strong>{{ post.title }}</strong>
      <span>{{ post.description }}</span>
    </a>
  </div>
</template>

<style scoped>
.latest-posts { display: grid; grid-template-columns: repeat(auto-fit, minmax(240px, 1fr)); gap: 14px; margin: 18px 0 8px; }
.latest-posts__item { display: flex; flex-direction: column; gap: 6px; padding: 16px 18px; border: 1px solid var(--vp-c-divider); border-radius: var(--kit-radius-lg, 14px); background: var(--vp-c-bg-soft); color: var(--vp-c-text-1); text-decoration: none; }
.latest-posts__item:hover { border-color: var(--kit-brush-primary); }
.latest-posts__item:focus-visible { outline: 2px solid var(--kit-brush-focus-ring); outline-offset: 2px; }
.latest-posts__item time { color: var(--vp-c-text-2); font-size: 12.5px; }
.latest-posts__item strong { font-size: 16px; line-height: 1.35; }
.latest-posts__item span { color: var(--vp-c-text-2); font-size: 13.5px; line-height: 1.55; }
</style>
