<script setup lang="ts">
import { computed } from 'vue'
import { useData, withBase } from 'vitepress'
import { data as posts } from '../posts.data'

// Shown above a blog post's own heading: the date, the reading time and the tags. It renders
// nothing on any other page, so it can sit in the theme's layout slot without a condition at the
// call site.
const { page, frontmatter } = useData()

const post = computed(() => {
  if (!frontmatter.value.date || !page.value.relativePath.startsWith('blog/')) return null
  return posts.find(p => p.url.replace(/\.html$/, '') === `/${page.value.relativePath.replace(/\.md$/, '')}` || p.url === `/${page.value.relativePath.replace(/\.md$/, '')}`) ?? null
})

// Fixed to UTC: a date written as 2026-09-30 is that day everywhere, not the day before in a
// timezone west of Greenwich.
const formatted = computed(() =>
  post.value
    ? new Date(post.value.time).toLocaleDateString('en-GB', { day: 'numeric', month: 'long', year: 'numeric', timeZone: 'UTC' })
    : '')
</script>

<template>
  <div v-if="post" class="post-header">
    <a class="post-header__back" :href="withBase('/blog/')">← All posts</a>
    <div class="post-header__meta">
      <time :datetime="post.date">{{ formatted }}</time>
      <span aria-hidden="true">·</span>
      <span>{{ post.readingMinutes }} min read</span>
    </div>
    <ul v-if="post.tags.length" class="post-header__tags">
      <li v-for="tag in post.tags" :key="tag">{{ tag }}</li>
    </ul>
  </div>
</template>

<style scoped>
.post-header { margin-bottom: 4px; }
.post-header__back { font-size: 13px; font-weight: 600; text-decoration: none; }
.post-header__meta { display: flex; gap: 8px; margin-top: 14px; color: var(--vp-c-text-2); font-size: 14px; }
.post-header__tags { display: flex; flex-wrap: wrap; gap: 6px; margin: 10px 0 0; padding: 0; list-style: none; }
.post-header__tags li { margin: 0; padding: 2px 10px; border-radius: 999px; background: var(--kit-brush-primary-subtle, var(--vp-c-brand-soft)); color: var(--kit-brush-primary-text, var(--vp-c-brand-1)); font-size: 12px; font-weight: 600; }
</style>
