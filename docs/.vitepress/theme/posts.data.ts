import { createContentLoader } from 'vitepress'

export interface Post {
  title: string
  url: string
  /** Milliseconds since the epoch, for sorting. */
  time: number
  /** The date as written in the front matter, YYYY-MM-DD. */
  date: string
  description: string
  tags: string[]
  readingMinutes: number
}

declare const data: Post[]
export { data }

// Every blog/*.md with a date is a post; blog/index.md has none and so is left out. Adding a post
// is adding a file: the index, the home page's latest list and the sidebar all follow.
export default createContentLoader('blog/*.md', {
  includeSrc: true,
  transform(raw): Post[] {
    return raw
      .filter(page => page.frontmatter.date)
      .map(page => {
        const words = (page.src ?? '').replace(/```[\s\S]*?```/g, ' ').split(/\s+/).filter(Boolean).length

        return {
          title: page.frontmatter.title as string,
          url: page.url,
          time: new Date(page.frontmatter.date).getTime(),
          date: String(page.frontmatter.date).slice(0, 10),
          description: (page.frontmatter.description as string) ?? '',
          tags: (page.frontmatter.tags as string[]) ?? [],
          // Prose at about 200 words a minute; code is skimmed, so it is not counted.
          readingMinutes: Math.max(1, Math.round(words / 200)),
        }
      })
      .sort((a, b) => b.time - a.time)
  },
})
