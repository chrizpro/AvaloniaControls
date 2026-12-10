# Findings from the consumer verification app

These are observations to investigate during the manual release pass, not changes to the Kit.

| Component / platform | Observation | Reproduction / status |
| --- | --- | --- |
| Accordion / Browser | The default collapsed indicator (`AccordionItem.ExpandIcon`, U+2304) renders as stacked placeholder bars. The expanded indicator renders as a chevron, and expanding the first item correctly reveals its content. | Run `Verification.Browser`, select Accordion → Default. Compare the collapsed second item with the expanded first item. A missing glyph or font fallback issue is a possible cause; not yet confirmed. The desktop headless render shows the collapsed chevron correctly. |
| Android host | The SDK warns that native SkiaSharp 2.88.9 libraries do not support 16 KB page sizes. | Build succeeds. Device compatibility on systems requiring 16 KB pages needs verification. This dependency comes through Avalonia's Android packages. |

The property checklists remain available for your manual results. Add issue links, package version,
platform/device details, and reproduction steps here as you find further problems.
