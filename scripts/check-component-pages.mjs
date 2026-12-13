import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const directory = path.join(root, 'docs/components')
const failures = []
const tableHeadings = {
  Properties: 'Property|Type|Default|Description',
  Methods: 'Method|Returns|Description',
  Events: 'Event|Arguments|Description',
  Styling: 'Token or style target|Purpose',
}
const files = fs.readdirSync(directory).filter(file => file.endsWith('.md') && file !== 'index.md')
for (const file of files) {
  const text = fs.readFileSync(path.join(directory, file), 'utf8')
  // Code samples can contain Markdown headings; only inspect document headings.
  const document = text.replace(/^\s*```[^\n]*\n[\s\S]*?^\s*```\s*$/gm, '')
  const sections = [...document.matchAll(/^## (.+)$/gm)].map(match => match[1].trim())
  const expected = sections.includes('Usage notes') ? ['Overview', 'Examples', 'Usage notes', 'API'] : ['Overview', 'Examples', 'API']
  if (sections.join('|') !== expected.join('|')) failures.push(`${file}: use ${expected.join(' → ')}; API must be last.`)
  const api = document.slice(document.lastIndexOf('\n## API'))
  const categories = [...api.matchAll(/^### (.+)$/gm)].map(match => match[1].trim())
  if (categories.join('|') !== 'Properties|Methods|Events|Styling') failures.push(`${file}: API must contain Properties → Methods → Events → Styling.`)
  for (const category of ['Properties', 'Methods', 'Events', 'Styling']) {
    const body = api.split(`### ${category}`)[1]?.split(/^### /m)[0] ?? ''
    const table = /^(\|.+\|)\s*\n\|[ \-|]+\|/m.exec(body)
    if (!table) failures.push(`${file}: ${category} needs a table, including an explicit empty-state row when it has no members.`)
    else if (table[1].slice(1, -1).split('|').map(cell => cell.trim()).join('|') !== tableHeadings[category])
      failures.push(`${file}: ${category} table columns must be ${tableHeadings[category].split('|').join(', ')}.`)
  }
  if (/<Api\b/.test(document)) failures.push(`${file}: keep API reference tables in the final API section.`)
}
if (failures.length) {
  console.error(failures.join('\n'))
  process.exitCode = 1
} else console.log(`Component page structure verified (${files.length} pages).`)
