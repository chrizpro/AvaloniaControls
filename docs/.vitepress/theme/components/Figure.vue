<script setup lang="ts">
import { withBase } from 'vitepress'

// A figure is a frame painted by the real controls, rendered by the test suite into
// docs/public/snapshots at 2x. Light and dark are separate images because the controls themselves
// resolve different tokens in each variant; swapping them is how the figure follows the site theme.
defineProps<{
  src: string
  dark?: string
  alt: string
  caption?: string
  /** Rendered width in CSS pixels; the file itself is twice this. */
  width?: number
}>()
</script>

<template>
  <figure class="kit-figure">
    <img class="kit-figure__img kit-figure__img--light" :src="withBase(src)" :alt="alt"
         :style="width ? { maxWidth: `${width}px` } : undefined" />
    <img v-if="dark" class="kit-figure__img kit-figure__img--dark" :src="withBase(dark)" :alt="alt"
         :style="width ? { maxWidth: `${width}px` } : undefined" />
    <figcaption v-if="caption">{{ caption }}</figcaption>
  </figure>
</template>

<style scoped>
.kit-figure {
  margin: 24px 0;
  padding: 8px;
  border: 1px solid var(--vp-c-divider);
  border-radius: var(--kit-radius-lg, 14px);
  background: var(--kit-brush-surface, var(--vp-c-bg-soft));
  overflow-x: auto;
}

.kit-figure__img {
  display: block;
  width: 100%;
  /* Centered so a narrow figure — a phone screen, say — sits in the middle of the column rather
     than hugging the left edge with a gap beside it. */
  margin-inline: auto;
  height: auto;
  border-radius: var(--kit-radius-md, 10px);
}

.kit-figure__img--dark {
  display: none;
}

.dark .kit-figure__img--light {
  display: none;
}

.dark .kit-figure__img--dark {
  display: block;
}

.kit-figure figcaption {
  padding: 10px 6px 4px;
  font-size: 13px;
  color: var(--vp-c-text-2);
}
</style>
