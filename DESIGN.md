---
name: TaLibStandard reference site
description: A live function reference where chart, parameters and C# call are one instrument.
colors:
  signal-blue: "#2563eb"
  on-signal-blue: "#ffffff"
  ground: "#ffffff"
  panel: "#f6f7f9"
  hairline: "#dfe3e8"
  ink: "#1a1f29"
  slate: "#596273"
  warning: "#8a5300"
  error: "#c4202f"
  signal-blue-dark: "#7aa7ff"
  on-signal-blue-dark: "#0b1220"
  ground-dark: "#0f1115"
  panel-dark: "#171a20"
  hairline-dark: "#2b303a"
  ink-dark: "#e6e8ec"
  slate-dark: "#a0a8b6"
  warning-dark: "#f0b45a"
  error-dark: "#ff7a85"
  code-ground: "#12161f"
  code-line: "#272d3a"
  code-ground-dark: "#171a20"
  code-line-dark: "#2b303a"
  code-text: "#dfe4ee"
  code-label: "#a7b0c0"
  code-comment: "#97a1b3"
  code-keyword: "#c4a7ff"
  code-string: "#8fd6a8"
  code-number: "#ffb981"
  code-argument: "#8db4ff"
  chart-up: "#089981"
  chart-down: "#e5394a"
  chart-grid: "#f0f2f5"
  chart-1: "#2563eb"
  chart-2: "#c2570c"
  chart-3: "#7c3aed"
  chart-4: "#0e7490"
  chart-up-dark: "#26b59d"
  chart-down-dark: "#f2616e"
  chart-grid-dark: "#1b1f26"
  chart-1-dark: "#7aa7ff"
  chart-2-dark: "#f59e5b"
  chart-3-dark: "#b794f6"
  chart-4-dark: "#67d3e8"
typography:
  headline:
    fontFamily: "Geist, system-ui, sans-serif"
    fontSize: "1.875rem"
    fontWeight: 600
    lineHeight: 1.2
    letterSpacing: "-0.02em"
  title:
    fontFamily: "Geist, system-ui, sans-serif"
    fontSize: "1.25rem"
    fontWeight: 600
    lineHeight: 1.3
    letterSpacing: "-0.01em"
  subtitle:
    fontFamily: "Geist, system-ui, sans-serif"
    fontSize: "1rem"
    fontWeight: 600
    lineHeight: 1.6
  lede:
    fontFamily: "Geist, system-ui, sans-serif"
    fontSize: "1rem"
    fontWeight: 400
    lineHeight: 1.6
  body:
    fontFamily: "Geist, system-ui, sans-serif"
    fontSize: "0.9375rem"
    fontWeight: 400
    lineHeight: 1.6
  control:
    fontFamily: "Geist, system-ui, sans-serif"
    fontSize: "0.875rem"
    fontWeight: 400
  label:
    fontFamily: "Geist, system-ui, sans-serif"
    fontSize: "0.8125rem"
    fontWeight: 400
  chart:
    fontFamily: "Geist, system-ui, sans-serif"
    fontSize: "0.75rem"
    fontWeight: 400
    lineHeight: 1.5
    fontFeature: "tnum"
  code:
    fontFamily: "Geist Mono, ui-monospace, monospace"
    fontSize: "0.8125rem"
    fontWeight: 400
    lineHeight: 1.65
rounded:
  control: "0.375rem"
  box: "0.5rem"
spacing:
  control-gap: "0.5rem"
  stack: "1rem"
  gutter: "1.25rem"
  gutter-wide: "2.5rem"
  section: "2.75rem"
components:
  menu-link:
    textColor: "{colors.slate}"
    rounded: "{rounded.control}"
    padding: "0.3125rem 0.5rem"
  menu-link-hover:
    textColor: "{colors.ink}"
  field:
    backgroundColor: "{colors.ground}"
    textColor: "{colors.ink}"
    typography: "{typography.control}"
    rounded: "{rounded.control}"
    height: "2rem"
  button-ghost:
    textColor: "{colors.ink}"
    rounded: "{rounded.control}"
    height: "2rem"
  code-panel:
    backgroundColor: "{colors.code-ground}"
    textColor: "{colors.code-text}"
    typography: "{typography.code}"
    rounded: "{rounded.box}"
    padding: "0.875rem 1rem"
  result-list:
    typography: "{typography.code}"
    rounded: "{rounded.box}"
    padding: "0.75rem 1rem"
---

# Design System: TaLibStandard reference site

## Overview

**Creative North Star: "The Linked Instrument"**

A documentation page that behaves like a measuring instrument. The chart, the parameter row, the result values and the C# call all describe the same computation; everything else on the page is quiet enough not to compete with them.

The look is the documentation standard carried out plainly: flat surfaces, cool hairlines, one blue, compact type. The light and dark themes share one structure. Dark follows the system preference, and the top bar can override it.

**Key Characteristics:**
- Flat surfaces separated by 1px hairlines, with no shadows
- One accent, blue, outside charts and code
- Geist for reading and controls, Geist Mono for code and returned values
- A dark code panel in both themes
- Compact controls that grow to 44px for touch

## Colors

Cool neutrals and one blue, with separate palettes for the chart and the code panel. Each token ending in `-dark` is the dark-theme value of the same role.

### Primary
- **Signal Blue** (`signal-blue`): links in prose, function names in the index, the current menu entry, text selection and the focus ring on links. The current menu entry sits on a 12% tint of it.

### Neutral
- **Ground** (`ground`): the page, top bar and fields.
- **Panel** (`panel`): the function menu.
- **Hairline** (`hairline`): every divider and box border.
- **Ink** (`ink`): headings, body text and values.
- **Slate** (`slate`): secondary text, such as ledes, labels, field descriptions, notes and menu entries at rest.

### Status
- **Warning** (`warning`) and **Error** (`error`): outlined notices, always with a written explanation. The error colour is not the chart's falling red.

### Chart
- **Rising / Falling** (`chart-up`, `chart-down`): candles, and histogram bars by sign.
- **Series 1 to 4** (`chart-1`, `chart-2`, `chart-3`, `chart-4`): outputs in the order the library returns them. The lower Bollinger band reuses series 1, because the two outer bands are one envelope.

### Code
- The code palette (`code-text` and the syntax colours) is the same in both themes; only the panel's ground and line change.

### Named Rules
**The Chart Red Rule.** Rising green and falling red mean price direction or sign, and appear only inside a chart. Interface status uses the status colours.

**The Two-Theme Rule.** A colour that changes with the theme is a token defined in both. The chart reads its colours from those tokens and is redrawn when the theme changes.

## Typography

**Body Font:** Geist (with system-ui, sans-serif)
**Label/Mono Font:** Geist Mono (with ui-monospace, monospace)

**Character:** One neutral sans carries headings, prose and controls. The mono marks what belongs to the program. Both are self-hosted variable fonts.

### Hierarchy
- **Headline** (600, 1.875rem, 1.2): one page title, with balanced wrapping.
- **Title** (600, 1.25rem, 1.3): page sections.
- **Subtitle** (600, 1rem): groups inside a section.
- **Lede** (400, 1rem, 1.6): the sentence under the page title, in slate.
- **Body** (400, 0.9375rem, 1.6): prose, limited to 70ch.
- **Control** (400, 0.875rem): parameter fields, menu entries and notices.
- **Label** (400, 0.8125rem): field labels, chart notes, types and code captions, in sentence case.
- **Chart** (400, 0.75rem, 1.5): legend and axes; legend values are weight 500 in ink.
- **Code** (400, 0.8125rem, 1.65): code panels. The result list uses the same face and size.

### Named Rules
**The Program Voice Rule.** Mono is for code, identifiers inside prose, keyboard keys and the result list. Menu names, parameter fields and chart labels stay in Geist.

**The Steady Digits Rule.** Numbers that update or line up use tabular figures: fields, counts, legends and results.

## Layout

A 3.75rem sticky top bar sits above a 16.5rem function menu and the content. The function page puts the title, lede, parameters and chart first, then the reference text.

- **From 80rem:** the function page has two columns, content and a code column of `clamp(20rem, 27vw, 25rem)` with a 2.5rem gap. The code column is sticky and scrolls on its own when it is taller than the window. The page is limited to 100rem.
- **From 64rem:** the menu is permanent, page gutters are 2.5rem and paired blocks sit side by side. Below that, the menu is a drawer opened from the top bar.
- **Below 80rem:** the code column follows the chart and comes before the reference text.
- **Other pages** are limited to 72rem.

Sections are 2.75rem apart. Parameters flow in a grid of columns at least 6.25rem wide, 0.5rem apart; the first field spans two. On touch devices, fields, menu entries, index links and buttons are at least 2.75rem high, and field text is 1rem.

## Elevation & Depth

The system is flat: no shadows and no texture. Depth comes from the panel tone behind the menu, the dark code panel and 1px hairlines. The top bar stays opaque over scrolling content.

### Named Rules
**The Hairline Rule.** Separate with a 1px line or a tone, never a shadow.

## Shapes

Gently rounded rectangles in two sizes: 0.375rem for things you operate (fields, buttons, menu entries) and 0.5rem for things that contain (chart, code panel, result list, notices). Lists of parameters and outputs have no box, only a hairline between rows. Icons are inline line drawings with a 1.5 stroke, round caps and the current text colour.

## Components

### Buttons
- **Shape:** 0.375rem corners, 2rem high, no visible border at rest.
- **Style:** transparent, in ink. Used for the menu, the theme switch and Reset. There is no filled primary button.
- **Copy:** a text button in the code panel's caption, with a translucent white fill on hover and press. Its label becomes "Copied" and is announced.
- **Reset** appears only when a parameter differs from its default.

### Cards / Containers
- **Chart and result list:** 0.5rem corners, 1px hairline, no fill of their own.
- **Notice:** outlined, no icon, in the status colour. It sits above the parameters when a function differs from TA-Lib and below the chart when a call fails.

### Inputs / Fields
- **Style:** 2rem high, ground fill, 1px border, 0.375rem corners, slate label above.
- **Focus:** a 2px ring offset by 2px. Fields and library buttons use ink; links and other elements use blue; the code panel uses an inset light blue.
- **Behaviour:** number fields recompute on each keystroke. An invalid call is explained in a notice.

### Navigation
- **Function menu:** collapsible groups with a count, slate entries, a 6% ink tint on hover, and the blue tint with weight 500 for the current page. Filtering opens the matching groups; `/` focuses the filter.
- **Pager:** previous and next functions, under a hairline at the end of the page.

### Code Panel
Dark in both themes, with a caption row for the language or purpose and Copy. Multi-line code scrolls sideways; a single command wraps.

### Chart
TradingView Lightweight Charts, inside the bordered box.
- **Panes:** outputs on the price scale are drawn over the candles in a 400px chart. Others get a second pane below, in a 3:2 split of a 520px chart. The overview uses a 330px example.
- **Marks:** lines are 2px; parabolic SAR outputs are dots; histograms are coloured by sign; oscillator thresholds are dashed lines.
- **Patterns:** blue arrows, pointing up below the bar for positive results and down above it for negative ones. Their values are written when there are 12 or fewer.
- **Legend:** top left of each pane, with a colour key, name and value for each output. It follows the crosshair and otherwise shows the last bar.
- **First value:** a blue dot labelled `BegIdx` marks where output starts, unless that is within the first sixteenth of the bars. The result list always gives the number.
- **Scrolling:** the mouse wheel scrolls the page, never the chart.
- **Provenance:** a note below says that prices are synthetic.

### Motion
Only the component library's short state transitions. They are effectively removed when the visitor prefers reduced motion.

## Do's and Don'ts

### Do:
- **Do** compute the chart, result list and C# example from the same call.
- **Do** name each series and show its value in the legend; colour alone does not identify it.
- **Do** define a new theme-dependent colour in both themes.
- **Do** keep prose within 70ch, and let the chart use the full column.
- **Do** give touch targets at least 2.75rem of height.

### Don't:
- **Don't** use the chart's green and red for interface status.
- **Don't** add shadows; use a hairline or a tone.
- **Don't** add a second accent outside charts and code.
- **Don't** set menu names, labels or prose in mono.
- **Don't** let the chart capture the mouse wheel.
