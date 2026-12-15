# 🎨 Royal Design System — Light Mode

> **File**: `DESIGN.md`  
> **Version**: 2.1 (Added Password, Multi-select, Segmented)  
> **Last Updated**: 2026-06-18

Tài liệu này định nghĩa **Design System chuẩn** cho toàn bộ giao diện **Admin (Light Mode)** của dự án Royal. Toàn bộ styles đã được tách thành:

- [`royal-theme.css`](./royal-theme.css) — file CSS biên dịch, dùng `<link>` trong HTML templates
- [`_royal-theme.scss`](./_royal-theme.scss) — nguồn SCSS, dùng `@import` trong Angular project

---

## 1. Tổng quan kiến trúc

```
_royal-theme.scss          ← SOURCE: SCSS với variables, components, utilities
       ↓ (compile)
royal-theme.css            ← OUTPUT: Single CSS for HTML templates
       ↓ (link)
13 HTML templates          ← CONSUMERS: Mỗi template chỉ link CSS, không inline style
```

### Nguyên tắc

1. **Single Source of Truth**: Tất cả style tập trung tại `_royal-theme.scss`
2. **Không duplicate**: Mỗi class chỉ định nghĩa 1 lần, không copy-paste giữa các template
3. **CSS Variables**: Dùng `--royal-*` tokens, dễ override theme
4. **Không hardcode giá trị**: Luôn dùng variable, trừ khi là unique one-off (cần review)

---

## 2. Design Tokens (CSS Variables)

### Brand Colors

| Token | Value | Usage |
|---|---|---|
| `--royal-crimson` | `#C41E3A` | Primary action, button gradient, icon nhấn, focus border |
| `--royal-crimson-hover` | `#d4213c` | Button hover gradient |
| `--royal-gold` | `#F5D142` | Accent/highlight nhỏ (Light mode ít dùng) |

### Background Colors

| Token | Value | Usage |
|---|---|---|
| `--royal-bg-body` | `#f4f6f9` | Body background chính |
| `--royal-bg-card` | `#ffffff` | Card, modal, table, dropdown background |
| `--royal-bg-input` | `#ffffff` | Input/select background |
| `--royal-bg-header` | `#f8f9fa` | Card header, modal header, toast header, pagination wrapper |
| `--royal-bg-footer` | `#f8f9fa` | Card footer, modal footer |
| `--royal-bg-stripe` | `#f8f9fa` | Table row striping (even rows) |
| `--royal-bg-row-hover` | `rgba(196,30,58,0.04)` | Table row hover |
| `--royal-bg-table-header` | `#f1f3f5` | Table header background |
| `--royal-bg-tag` | `#fef2f2` | Tag/chip background |
| `--royal-bg-upload` | `#fafafa` | File upload zone |
| `--royal-bg-tooltip` | `#0d1117` | Code block background |

### Border Colors

| Token | Value | Usage |
|---|---|---|
| `--royal-border` | `#dee2e6` | Card, modal, table, accordion border |
| `--royal-border-input` | `#ced4da` | Input, select, textarea border |
| `--royal-border-focus` | `rgba(196,30,58,0.3)` | Input focus ring (3px) |

### Text Colors

| Token | Value | Usage |
|---|---|---|
| `--royal-text` | `#212529` | Body text, headings |
| `--royal-text-muted` | `#6c757d` | Secondary text, placeholder |
| `--royal-text-heading` | `#212529` | Heading text |
| `--royal-text-label` | `#343a40` | Form label |
| `--royal-text-white` | `#ffffff` | Text trên button/background tối |

### Status Colors

| Token | Value | Usage |
|---|---|---|
| `--royal-success` | `#28a745` | Success badge, toast border, stepper completed |
| `--royal-danger` | `#dc3545` | Danger button, delete hover |
| `--royal-warning` | `#ffc107` | Warning toast border |
| `--royal-warning-dark` | `#d39e00` | Warning text/badge |
| `--royal-info` | `#17a2b8` | Info toast border |

### Shadows

| Token | Value | Usage |
|---|---|---|
| `--royal-shadow-sm` | `0 2px 4px rgba(0,0,0,0.02)` | Breadcrumb, upload container, stepper circle |
| `--royal-shadow-md` | `0 4px 12px rgba(0,0,0,0.05)` | Demo card |
| `--royal-shadow-lg` | `0 15px 35px rgba(0,0,0,0.15)` | Modal dialog |
| `--royal-shadow-xl` | `0 12px 30px rgba(0,0,0,0.10)` | Searchable dropdown |
| `--royal-shadow-card` | `0 4px 6px -1px rgba(0,0,0,0.05), 0 2px 4px -1px rgba(0,0,0,0.02)` | Card default |
| `--royal-shadow-card-hover` | `0 10px 15px -3px rgba(0,0,0,0.08), 0 4px 6px -2px rgba(0,0,0,0.03)` | Card hover |

### Spacing & Sizing

| Token | Value | Usage |
|---|---|---|
| `--royal-space-xs` | `0.25rem` | 4px |
| `--royal-space-sm` | `0.5rem` | 8px |
| `--royal-space-md` | `1rem` | 16px |
| `--royal-space-lg` | `1.5rem` | 24px |
| `--royal-space-xl` | `2rem` | 32px |
| `--royal-radius` | `8px` | Card, modal, accordion, tabs, pagination, date picker |
| `--royal-radius-sm` | `6px` | Button, input, select, tag, pagination button |
| `--royal-radius-lg` | `12px` | Demo card |
| `--royal-radius-pill` | `20px` | Badge, selected badge |

### Typography

| Property | Value |
|---|---|
| Font family | `'Inter', sans-serif` |
| Font weight regular | `400` |
| Font weight medium | `500` |
| Font weight semibold | `600` |
| Font weight bold | `700` |
| Transition | `all 0.2s cubic-bezier(0.4, 0, 0.2, 1)` |

---

## 3. Component Catalog

### 3.1 Card (`card-royal`)

```
.card-royal ──────────────────────────────┐
├── .card-header (bg: #f8f9fa, p: 1rem 1.5rem) │
├── .card-body   (p: 1.5rem)                  │
└── .card-footer (bg: #f8f9fa, p: 0.75rem 1.5rem) │
                                            ┘
```

- **Border**: `1px solid var(--royal-border)`, radius `8px`
- **Hover**: `translateY(-2px)` + shadow tăng
- **Variant**: `.card-outline-crimson` — top border `3px solid crimson`
- **Shadow**: `--royal-shadow-card` / `--royal-shadow-card-hover`

### 3.2 Modal (`modal-royal`)

```
.modal-royal ──────────────────────────────┐
├── .modal-header (bg: #f8f9fa, p: 1rem 1.5rem)
├── .modal-body   (p: 1.5rem)
└── .modal-footer (bg: #f8f9fa, p: 1rem 1.5rem)
                                            ┘
```

- **Shadow**: `--royal-shadow-lg`
- **Close button**: `filter: none` để giữ màu đen trên nền sáng
- **Header/Footer**: `border-radius: 8px` matching corner

### 3.3 Buttons

| Variant | Style |
|---|---|
| `btn-primary` / `btn-crimson` | Gradient crimson → hover, shadow |
| `btn-secondary` | `#e2e8f0` bg, `#cbd5e1` border |
| `btn-royal.primary` | Gradient + translateY(-1px) on hover |
| `btn-royal.secondary` | White bg, crimson border on hover |
| `btn-action` | Icon-only, 32×32, crimson on hover |
| `btn-trigger` | Open modal trigger, gradient + shadow |
| `btn-demo` | Demo trigger buttons |
| `btn-success-demo` | Green background |
| `btn-danger-demo` | Crimson gradient |

### 3.4 Forms

- **Label**: `font-weight: 500`, `font-size: 0.9rem`, `color: #343a40`
- **Compact label** (`.form-label-compact`): uppercase, `12px`, `letter-spacing: 0.06em`
- **Input/Select**: `border-radius: 6px`, `border: 1px solid #ced4da`, `padding: 10px 12px`
- **Focus**: `border-color: crimson` + `3px rgba(196,30,58,0.3)` ring
- **Icon input** (`.input-group-icon`): icon left, `padding-left: 38px`

### 3.5 Toggle Switch

```
.toggle-switch
├── input[type="checkbox"] (hidden, opacity:0)
├── .toggle-slider (44×24, border-radius: 12px)
│   └── ::after circle (18×18, white)
└── label text
```

- **Off**: gray `#ccc`
- **On**: crimson `--royal-crimson`, slider `translateX(20px)`

### 3.6 Radio Button (`radio-royal`)

- Custom `18×18` circle, `border: 2px solid #ced4da`
- Checked: `border-color: crimson`, inner dot `10×10` crimson
- Focus: `3px` crimson ring

### 3.7 Checkbox (`checkbox-royal`)

- Custom `18×18` square, `border-radius: 4px`
- Checked: crimson bg + white checkmark icon (`\f00c` FontAwesome)
- Focus: `3px` crimson ring

### 3.8 Searchable Select (`custom-search-select` / `searchable-select`)

```
.custom-search-select
├── .select-trigger (button, ::after chevron)
└── .select-dropdown
    ├── .search-input-wrapper (sticky search)
    └── .dropdown-item (hover: crimson, active: left border)
```

- **Trigger**: chevron-down icon, xoay 180° khi active
- **Dropdown**: `max-height: 0 → 320px` animation
- **Search**: sticky top, icon

### 3.9 File Upload (`file-upload-zone` / `upload-area`)

- **Dashed border**: `2px dashed #ced4da`
- **Hover**: `border-color: crimson`, `background: #fef2f2`
- **Dragover**: thêm class `.dragover`
- **File list** (`.file-item`): icon/thumbnail + name + remove button

### 3.10 Tag Input (`tag-input-wrap`)

- Wrap border, `min-height: 42px`
- Tags (`.tag-item`): `background: #fef2f2`, `color: crimson`, removable ×
- Input inline: `border: none`, `flex: 1`

### 3.11 Password Input (`password-input-wrapper`)

```
.password-input-wrapper
├── .form-control (padding-right: 44px)
└── .password-toggle (absolute right, eye/eye-slash icon)
```

- **Toggle button**: absolute `right: 10px`, `top: 50%`
- **Hover**: crimson text + light bg
- **JS**: `togglePassword(btn)` — toggles `type="password"` ↔ `type="text"` và icon `fa-eye` ↔ `fa-eye-slash`

### 3.12 Multi-select Chips (`multi-select-dropdown`)

```
.multi-select-dropdown
├── .select-trigger (click to open, ::after chevron)
│   └── .chip (selected items, removable ×)
└── .dropdown-panel
    ├── .search-input (sticky filter)
    └── .option-item (with checkbox + label + count badge)
```

- **Trigger**: flex wrap, hiển thị chips selected, chevron-down
- **Chip**: `background: #fef2f2`, `color: crimson`, removable
- **Dropdown**: `max-height: 0 → 280px` animation
- **Option item**: checkbox + label + count badge (`.count-badge`)
- **Click outside**: tự đóng dropdown
- **JS functions**: `toggleMultiSelect()`, `toggleMultiOption()`, `filterMultiOptions()`

### 3.13 Segmented Control (`segmented-control`)

```
.segmented-control (inline-flex, bg: #e9ecef, p: 3px)
├── .seg-option (button, hover → dark text)
│   └── .active (white bg, crimson text, shadow)
```

- **Background**: `#e9ecef`, `border-radius: 6px`, `padding: 3px`
- **Option**: `padding: 7px 16px`, `font-weight: 500`, `border-radius: 4px`
- **Active**: white bg, crimson text, `box-shadow: 0 1px 3px rgba(0,0,0,0.08)`
- **Size variants**: `.segmented-control-sm` (compact), `.segmented-control-lg` (large)
- **Orientation**: vertical via `.segmented-control.vertical`
- **JS**: Click handler toggle `.active` giữa các options

### 3.14 Range Slider

- Track: `height: 6px`, `background: #e2e8f0`
- Thumb: `20×20` circle, crimson, shadow

### 3.15 Breadcrumb

- Container: card-style white bg, inline-block
- Items: muted links, hover → crimson, active → black bold
- Separator: `\f105` (chevron-right)

### 3.16 Accordion (`accordion-royal`)

- Item: white bg, `8px` radius, `0.75rem` gap
- Button: `font-weight: 600`, not-collapsed → crimson light bg + text
- Body: `color: #6c757d`, `border-top`

### 3.17 Tabs (`nav-tabs`)

- Bottom border: `2px solid #dee2e6`
- Link: muted, hover → crimson
- Active: crimson text + 3px crimson top bar (via `::before`)
- Content: white bg, `8px` bottom radius

### 3.18 Progress Bar & Stepper

- **Progress bar**: `12px` height, crimson gradient
- **Stepper**: horizontal, 4 steps
  - Circle: `40×40`, border `2px`
  - Active: crimson border + glow
  - Completed: green bg + check icon
  - Connector: gray line `→`, completed → green

### 3.19 Toast Notification

- Container: fixed `bottom: 1.5rem`, `right: 1.5rem`
- Toast: white bg, `8px` radius, `border-left: 5px` (colored by type)
  - Success: `#28a745`
  - Error: `#C41E3A`
  - Warning: `#ffc107`
  - Info: `#17a2b8`

### 3.20 Data Table (`table-royal`)

- **Header**: `#f1f3f5` bg, `12px` uppercase, `letter-spacing: 0.08em`
- **Sort icon**: caret-up/down, opacity 0.35, crimson when active
- **Row**: `border-bottom`, even row stripe `#f8f9fa`, hover crimson-light
- **Scroll**: `.table-responsive-royal` — horizontal scroll

### 3.21 Pagination

- **Wrapper**: flex, `border-top`, `#f8f9fa` bg
- **Page button**: `36×36`, `border-radius: 6px`
  - Hover: crimson border + text
  - Active: crimson gradient + shadow
  - Disabled: opacity 0.4

### 3.22 Badges (Status)

| Class | Style |
|---|---|
| `.badge-status.active` | Green bg 10%, green text |
| `.badge-status.inactive` | Red bg 10%, crimson text |
| `.badge-status.pending` | Yellow bg 15%, dark yellow text |
| `.badge-active` | Green pill, border |
| `.badge-locked` | Red pill, border |

---

## 4. Code Organization

### File Structure

```
Light mode/
├── DESIGN.md                    ← System design doc (this file)
├── _royal-theme.scss           ← SCSS source (DO NOT EDIT CSS directly)
├── royal-theme.css             ← Compiled CSS (link in HTML)
├── accordion-collapse.html     ← Accordion template
├── breadcrumb-navigation.html  ← Breadcrumb template
├── card-component.html         ← Card template
├── date-picker.html            ← Date picker template
├── file-upload.html            ← File upload template
├── form-modal.html             ← Form modal template (all input types demo)
├── list-page.html              ← List page template
├── modal-dialog.html           ← Modal dialog template
├── progress-stepper.html       ← Progress & stepper template
├── searchable-dropdown-select.html ← Searchable select template
├── sortable-datalist-pagination.html ← Sortable table + pagination
├── tabs-navigation.html        ← Tabs template
└── toast-notification.html     ← Toast template
```

### Cách dùng trong HTML

```html
<head>
  <!-- Bootstrap + FontAwesome + Inter font -->
  <link href="..." rel="stylesheet" />
  <!-- Royal theme (thay thế inline <style>) -->
  <link rel="stylesheet" href="royal-theme.css" />
  <!-- Template-specific extras (nếu có) -->
  <link rel="stylesheet" href="date-picker.css" />        <!-- date-picker chỉ cần flatpickr -->
</head>
```

### Cách dùng trong Angular (Admin)

```scss
// Angular component SCSS
@import '../../../path/to/_royal-theme.scss';

:host {
  // Extend với component-specific styles
}
```

Hoặc import global:

```scss
// styles.scss (global)
@import 'path/to/_royal-theme.scss';
```

---

## 5. Responsive Breakpoints

Templates dùng Bootstrap 5 grid:

| Breakpoint | Width | Notes |
|---|---|---|
| xs | <576px | Stack layout |
| sm | ≥576px | — |
| md | ≥768px | Default 2-column forms |
| lg | ≥992px | 3+ column forms |
| xl | ≥1200px | Full width tables |
| xxl | ≥1400px | Wide screens |

---

## 6. Accessibility

- **Focus indicators**: All interactive elements have `:focus` state with crimson ring
- **Color contrast**: Crimson `#C41E3A` on white passes WCAG AA for large text
- **Labels**: All form inputs have associated `<label>` elements
- **ARIA**: Modals use `aria-hidden`, toasts use `role="alert"`
- **Tab order**: Logical flow through form elements

---

## 7. Known Inconsistencies (To-Do)

| Issue | Status | Description |
|---|---|---|
| `.demo-card border-radius` | ⚠️ | `12px` vs standard `8px` — intentional for demo cards |
| Flatpickr dependency | ⚠️ | Date picker cần external library, not pure CSS |
| Searchable select JS | ⚠️ | `toggleDropdown`, `filterItems`, `selectItem` functions cần copy vào mỗi template |
| File upload JS | ⚠️ | `handleFiles`, drag/drop logic cần copy vào template |
| Sorting JS | ⚠️ | `sortColumn`, `resetSort` functions cần copy vào `sortable-datalist-pagination.html` |
| Toast JS | ⚠️ | `showToast` function cần copy vào `toast-notification.html` |
| Stepper hardcoded | ⚠️ | Stepper demo chỉ là static markup, không có JS |

---

## 8. Quick Reference — Class Name Map

| Component | Class Prefix | File |
|---|---|---|
| Card | `card-royal` | card-component.html |
| Modal (Angular + Template) | `<app-royal-modal>` / `modal-royal` | modal-dialog.html, form-modal.html |
| Button | `btn-primary`, `btn-secondary`, `btn-royal`, `btn-crimson` | (all) |
| Toggle | `toggle-switch` | form-modal.html |
| Radio | `radio-royal` | form-modal.html |
| Checkbox | `checkbox-royal` | form-modal.html |
| Searchable Select (Zero Raw `<select>`) | `<app-royal-search-select>` / `custom-search-select` | searchable-dropdown-select.html, form-modal.html |
| Password Input | `password-input-wrapper` | form-modal.html |
| Multi-select Chips | `<app-royal-multi-select>` / `multi-select-dropdown` | form-modal.html |
| Segmented Control | `segmented-control` / `.segmented-control-sm` / `.vertical` | form-modal.html |
| File Upload | `upload-area` / `file-upload-zone` | file-upload.html, form-modal.html |
| Tag Input | `tag-input-wrap` | form-modal.html |
| Range Slider | `range-slider` | form-modal.html |
| Section Divider | `section-divider` | form-modal.html |
| Breadcrumb | `breadcrumb-container` | breadcrumb-navigation.html |
| Accordion | `accordion-royal` | accordion-collapse.html |
| Tabs | `nav-tabs` (Bootstrap) | tabs-navigation.html |
| Progress | `progress-royal` | progress-stepper.html |
| Stepper | `stepper` / `step` | progress-stepper.html |
| Toast | `toast-royal`, `toast-success/error/warning/info` | toast-notification.html |
| Data Table | `table-royal` | sortable-datalist-pagination.html |
| Pagination | `pagination-wrapper` / `pagination-controls` | sortable-datalist-pagination.html |
| Table Toolbar | `toolbar-row` / `toolbar-search` | sortable-datalist-pagination.html |
| Badge | `badge-status`, `badge-active`, `badge-locked` | list-page.html, tables |
| Date Picker | `date-picker` | date-picker.html |
| Loading Overlay / Skeleton | `spinner-loading-overlay`, `.royal-skeleton` | list-page.html |
| Print Guard | `.royal-print-sheet` | Print modals & reports |

---

## 9. Changelog

| Date | Version | Changes |
|---|---|---|
| 2026-12-09 | 2.2 | Added Dual-Theme Light/Dark tokens (`:root[data-theme="dark"], body.dark-mode`), Print Guard (`.royal-print-sheet`), `<app-royal-modal>` + `<app-royal-search-select>` Angular standalone references (Zero PrimeNG & Zero Raw `<select>` Policy). |
| 2026-06-18 | 2.1 | Added 3 new input components: Password Input, Multi-select Chips, Segmented Control + SCSS + CSS + demo in form-modal.html |
| 2026-06-18 | 2.0 | Consolidated all inline styles into `_royal-theme.scss` + `royal-theme.css`. Full system design documentation. |
| — | 1.0 | Initial version — basic color tokens and rules. |
