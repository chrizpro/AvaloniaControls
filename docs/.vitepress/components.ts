// Core and extension controls, by category. The sidebar, the All Components page and the
// previous/next bar all read it, so they cannot disagree. Categories and the components inside them
// are in alphabetical order. `aliases` are other names people search for, such as "snackbar" for a toast or
// "password" for a text field; the All Components filter and the site search both match them.
export interface ComponentLink { text: string; slug: string; aliases?: string[] }
export interface ComponentCategory { text: string; items: ComponentLink[] }

export const categories: ComponentCategory[] = [
  {
    text: "Data display",
    items: [
      { text: "Avatar", slug: "avatar", aliases: ["profile picture", "user image", "initials"] },
      { text: "Badge", slug: "badge", aliases: ["count", "notification dot", "counter"] },
      { text: "Chip", slug: "chip", aliases: ["tag", "pill", "token"] },
      { text: "Compare", slug: "compare", aliases: ["before after", "diff", "image comparison", "slider compare"] },
      { text: "Data Grid", slug: "data-grid", aliases: ["table", "grid", "datagrid", "spreadsheet"] },
      { text: "Data View", slug: "data-view", aliases: ["gallery", "cards", "feed", "tiles"] },
      { text: "List", slug: "list", aliases: ["listbox", "list box", "list item", "row", "settings row"] },
      { text: "Meter Group", slug: "meter-group", aliases: ["segmented bar", "usage bar", "stacked bar", "storage"] },
      { text: "Sectioned List", slug: "sectioned-list", aliases: ["grouped list", "settings", "section list"] },
      { text: "Timeline", slug: "timeline", aliases: ["activity", "history", "feed", "stepper"] },
      { text: "Tree", slug: "tree", aliases: ["treeview", "tree view", "hierarchy"] },
      { text: "Tree Grid", slug: "tree-grid", aliases: ["tree table", "treetable", "hierarchy table"] },
    ],
  },
  {
    text: "Feedback",
    items: [
      { text: "Alert", slug: "alert", aliases: ["banner", "message", "notice", "callout"] },
      { text: "Empty State", slug: "empty-state", aliases: ["no data", "zero state", "nothing here", "blank slate"] },
      { text: "Progress", slug: "progress", aliases: ["spinner", "loading", "gauge", "progress bar", "busy"] },
      { text: "Skeleton", slug: "skeleton", aliases: ["placeholder", "loading", "shimmer"] },
      { text: "Toast and Snackbar", slug: "toast-host", aliases: ["toast", "snackbar", "notification", "snack bar"] },
      { text: "Tooltip", slug: "tooltip", aliases: ["hint", "hover"] },
    ],
  },
  {
    text: "Forms",
    items: [
      { text: "Autocomplete", slug: "autocomplete", aliases: ["combobox", "combo box", "typeahead", "type ahead", "search select", "suggest"] },
      { text: "Button", slug: "button" },
      { text: "Checkbox", slug: "checkbox", aliases: ["check box", "tick"] },
      { text: "Date and Time Field", slug: "date-time-field", aliases: ["date picker", "datepicker", "time picker", "date field", "calendar picker"] },
      { text: "Dropdown", slug: "dropdown", aliases: ["select", "combobox", "combo box", "picker"] },
      { text: "File Upload", slug: "file-upload", aliases: ["upload", "file picker", "drag and drop", "attach"] },
      { text: "Numeric Field", slug: "numeric-field", aliases: ["number", "stepper", "spinner", "number input"] },
      { text: "OTP Field", slug: "otp-field", aliases: ["pin", "pin field", "verification code", "one time code", "passcode"] },
      { text: "Radio Button", slug: "radio-button", aliases: ["radio", "option"] },
      { text: "Rating", slug: "rating", aliases: ["stars", "star rating", "review"] },
      { text: "Search Bar", slug: "search-bar", aliases: ["search", "find", "filter box"] },
      { text: "Segmented Control", slug: "segmented-control", aliases: ["toggle group", "button group", "switcher"] },
      { text: "Slider", slug: "slider", aliases: ["range", "track bar", "trackbar"] },
      { text: "Split Button", slug: "split-button", aliases: ["dropdown button", "menu button"] },
      { text: "Switch", slug: "switch", aliases: ["toggle", "on off"] },
      { text: "Text Area", slug: "text-area" },
      { text: "Text Field", slug: "text-field", aliases: ["password", "password field", "input", "text box", "textbox", "email field"] },
      { text: "Time Field", slug: "time-field", aliases: ["time picker", "timepicker", "clock"] },
      { text: "Tree Selection and Hierarchy", slug: "tree-select", aliases: ["tree picker", "hierarchy picker", "nested select"] },
    ],
  },
  {
    text: "Layout and overlays",
    items: [
      { text: "Accordion", slug: "accordion", aliases: ["expander", "collapse", "collapsible", "expansion panel"] },
      { text: "Card", slug: "card", aliases: ["panel", "tile"] },
      { text: "Command Palette", slug: "command-palette", aliases: ["command bar", "spotlight", "kbar", "quick actions", "shortcut"] },
      { text: "Context Menu", slug: "context-menu", aliases: ["right click", "menu"] },
      { text: "Dialog", slug: "dialog", aliases: ["modal", "popup", "confirm"] },
      { text: "Divider", slug: "divider" },
      { text: "Popover", slug: "popover", aliases: ["popup", "flyout", "callout"] },
      { text: "Sheet", slug: "sheet", aliases: ["bottom sheet", "drawer"] },
      { text: "Splitter", slug: "splitter", aliases: ["split pane", "resizable panes", "divider", "gridsplitter", "dock"] },
    ],
  },
  {
    text: "Mobile",
    items: [
      { text: "Action Sheet", slug: "action-sheet", aliases: ["bottom menu", "options sheet"] },
      { text: "Bottom Navigation", slug: "bottom-navigation", aliases: ["tab bar", "bottom bar"] },
      { text: "Floating Action Button", slug: "floating-action-button", aliases: ["fab"] },
      { text: "Pull to Refresh", slug: "pull-to-refresh", aliases: ["refresh", "swipe down"] },
      { text: "Slide to Confirm", slug: "slide-to-confirm", aliases: ["swipe to confirm", "hold to confirm", "slide to pay"] },
      { text: "Speed Dial", slug: "speed-dial", aliases: ["fab menu", "floating menu"] },
      { text: "Swipe Action Row", slug: "swipe-action-row", aliases: ["swipe to delete", "swipe actions"] },
    ],
  },
  {
    text: "Navigation",
    items: [
      { text: "Breadcrumb", slug: "breadcrumb", aliases: ["path", "trail"] },
      { text: "Carousel", slug: "carousel", aliases: ["slideshow", "slider", "gallery", "pager"] },
      { text: "Navigation Drawer", slug: "navigation-drawer", aliases: ["sidebar", "side menu", "hamburger"] },
      { text: "Navigation Stack", slug: "navigation-stack", aliases: ["push", "pop", "back stack"] },
      { text: "Page Indicator", slug: "page-indicator", aliases: ["dots", "pagination dots"] },
      { text: "Steps", slug: "steps", aliases: ["wizard", "stepper", "multi step"] },
      { text: "Tabs", slug: "tabs", aliases: ["tab bar", "tab strip"] },
      { text: "Top App Bar", slug: "top-app-bar", aliases: ["app bar", "header", "toolbar"] },
    ],
  },
  {
    text: "Pickers",
    items: [
      { text: "Calendar", slug: "calendar", aliases: ["month view", "date picker", "scheduler", "planner"] },
      { text: "Color Picker", slug: "color-picker", aliases: ["colour picker", "color chooser", "swatch"] },
      { text: "Dial", slug: "dial", aliases: ["knob", "rotary", "gauge"] },
      { text: "Knob", slug: "knob", aliases: ["dial", "rotary"] },
      { text: "Pick List", slug: "pick-list", aliases: ["transfer list", "dual list", "shuttle"] },
    ],
  },
]

// Extension controls retain their URLs while package boundaries are being prepared.
export const extensionCategories: ComponentCategory[] = [
  {
    text: "Graphs",
    items: [
      { text: "Area Chart", slug: "area-chart", aliases: ["graph", "filled line"] },
      { text: "Bar Chart", slug: "bar-chart", aliases: ["column chart", "graph"] },
      { text: "Box Plot", slug: "box-plot", aliases: ["box and whisker"] },
      { text: "Bubble Map", slug: "bubble-map", aliases: ["bubble chart"] },
      { text: "Composed Chart", slug: "composed-chart", aliases: ["mixed chart", "combination chart"] },
      { text: "Heat Map", slug: "heat-map", aliases: ["heatmap", "matrix"] },
      { text: "Histogram", slug: "histogram", aliases: ["distribution"] },
      { text: "Line Chart", slug: "line-chart", aliases: ["graph", "trend", "plot"] },
      { text: "Pie Chart", slug: "pie-chart", aliases: ["donut", "doughnut", "graph"] },
      { text: "Radar Chart", slug: "radar-chart", aliases: ["spider chart", "web chart"] },
      { text: "Scatter Plot", slug: "scatter-plot", aliases: ["xy chart", "graph"] },
      { text: "Sparkline", slug: "sparkline", aliases: ["inline chart", "trend line"] },
    ],
  },
  {
    text: "RichTextEditor",
    items: [
      { text: "Rich Text Editor", slug: "rich-text-editor", aliases: ["markdown", "wysiwyg", "editor"] },
    ],
  },
]

export const allCategories = [...categories, ...extensionCategories]

export const ordered = categories.flatMap(category => category.items.map(item => ({ ...item, category: category.text })))
