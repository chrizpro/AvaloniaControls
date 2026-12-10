import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const components = path.join(root, 'docs', 'components')
const marker = '<!-- styling-reference-note -->'
const checkOnly = process.argv.includes('--check')
let changed = 0

for (const entry of fs.readdirSync(components)) {
  if (!entry.endsWith('.md')) continue
  const file = path.join(components, entry)
  const source = fs.readFileSync(file, 'utf8')
  if (!source.includes('### Styling') || source.includes(marker)) continue

  const title = source.match(/^# (.+)$/m)?.[1]
  if (!title) throw new Error(`A component page needs a title: ${path.relative(root, file)}`)
  const typeName = title.replace(/[^A-Za-z0-9]/g, '')
  const note = `${marker}\n\nThis table is a styling reference, not a list of properties to set on the control. ` +
    `Use the component type in an Avalonia selector—for example, \`kit|${typeName}\`. ` +
    `Entries written as \`:state\` or \`${typeName}:state\` are selector forms: append the pseudo-class to the ` +
    `type selector, such as \`kit|${typeName}:state\`. Entries beginning with \`Kit\` are theme ` +
    `resources; reference them with \`{DynamicResource …}\` in a setter. See the ` +
    `[Styling guide](/guide/styling) for complete examples.\n`
  const updated = source.replace('### Styling', `### Styling\n\n${note}`)

  if (checkOnly) {
    console.error(`Component styling guidance needs adding in: ${path.relative(root, file)}`)
    process.exitCode = 1
  } else {
    fs.writeFileSync(file, updated)
    changed++
  }
}

if (!checkOnly) console.log(`Added styling guidance to ${changed} component pages.`)
