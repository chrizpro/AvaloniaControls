import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const docs = path.join(root, 'docs')
const memberHeadings = /^(#{2,4}) (Properties|Methods)\s*$/
const checkOnly = process.argv.includes('--check')

function filesIn(directory) {
  return fs.readdirSync(directory, { withFileTypes: true }).flatMap(entry => {
    const item = path.join(directory, entry.name)
    return entry.isDirectory() ? filesIn(item) : entry.name.endsWith('.md') ? [item] : []
  })
}

function memberName(row) {
  const name = row.split('|')[1]?.replaceAll('`', '').trim() ?? ''
  // Accessibility modifiers describe a member; they are not its alphabetical key.
  return name.replace(/^(?:(?:public|protected|private|internal|static|virtual|override|abstract|sealed|async)\s+)+/i, '')
}

function isTableStart(line) {
  return line.startsWith('|')
}

let changed = 0
const outOfOrder = []
for (const file of filesIn(docs)) {
  const source = fs.readFileSync(file, 'utf8')
  const newline = source.includes('\r\n') ? '\r\n' : '\n'
  const lines = source.split(/\r?\n/)
  let inFence = false
  let modified = false

  for (let index = 0; index < lines.length; index++) {
    if (/^\s*```/.test(lines[index])) {
      inFence = !inFence
      continue
    }
    if (inFence || !memberHeadings.test(lines[index])) continue

    let table = index + 1
    while (table < lines.length && !isTableStart(lines[table]) && !/^#{1,4} /.test(lines[table])) table++
    if (table >= lines.length || !isTableStart(lines[table]) || !/^\|\s*(?:Name|Property|Method)\s*\|/i.test(lines[table])) continue
    if (!/^\|[\s|:-]+\|\s*$/.test(lines[table + 1] ?? '')) continue

    const rows = []
    let end = table + 2
    while (end < lines.length && isTableStart(lines[end])) rows.push(lines[end++])
    if (rows.length < 2 || rows.some(row => row.includes('| — |'))) continue

    const sorted = [...rows].sort((left, right) => memberName(left).localeCompare(memberName(right), undefined, { sensitivity: 'base' }))
    if (rows.some((row, rowIndex) => row !== sorted[rowIndex])) {
      outOfOrder.push(path.relative(root, file))
      if (checkOnly) continue
      lines.splice(table + 2, rows.length, ...sorted)
      modified = true
    }
    index = end - 1
  }

  if (modified) {
    fs.writeFileSync(file, lines.join(newline))
    changed++
  }
}

if (checkOnly && outOfOrder.length) {
  console.error(`Property or method tables are not alphabetical in:\n${[...new Set(outOfOrder)].join('\n')}`)
  process.exitCode = 1
} else {
  console.log(checkOnly ? 'Property and method tables are alphabetical.' : `Sorted property and method tables in ${changed} documentation files.`)
}
