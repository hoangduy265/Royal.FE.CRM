# Royal Admin Light UI Template Index

Agents must read this index before designing or modifying any Royal Admin Angular UI.

## Mandatory Gate

Before writing or changing any Admin component HTML/SCSS/TS that affects UI:

1. Read this file.
2. Pick the closest matching template below.
3. Read the selected template file.
4. Adapt its markup/classes to the feature.
5. Prefer `Admin/src/styles.scss` global classes and Royal CSS variables before component SCSS.

If no exact template exists, read `DESIGN.md`, `royal-theme.css`, and the closest component template before creating a new pattern.

## Template Map

| Need | Read First |
|------|------------|
| List page, CRUD table, page shell | `list-page.html` |
| Sortable data list with pagination | `sortable-datalist-pagination.html` |
| Modal form, create/edit detail | `form-modal.html` |
| Generic modal/dialog/confirm | `modal-dialog.html` |
| Searchable dropdown/select | `searchable-dropdown-select.html` |
| Simple searchable select | `select-searchable.html` |
| Multi-select chips | `multi-select-chips.html` |
| Text input or textarea | `text-textarea.html` |
| Password input | `password-input.html` |
| Date picker | `date-picker.html` |
| Date/number range | `date-number-range.html` |
| Checkbox, radio, toggle | `toggle-radio-checkbox.html` |
| Tabs | `tabs-navigation.html` |
| Segmented control | `segmented-control.html` |
| Accordion/collapse | `accordion-collapse.html` |
| Breadcrumb | `breadcrumb-navigation.html` |
| Action button group | `action-buttons.html` |
| Card/stat panel | `card-component.html` |
| File upload | `file-upload.html` |
| File upload with tags | `file-upload-tags.html` |
| Tags/chips display | `tags-cloud.html` |
| Progress stepper/wizard | `progress-stepper.html` |
| Toast notification | `toast-notification.html` |
| Theme variables and design system | `DESIGN.md`, `royal-theme.css`, `_royal-theme.scss` |

## Non-Negotiables

- Do not start from raw Bootstrap/AdminLTE snippets when a Royal template exists.
- **Zero Raw `<select>` Policy (MANDATORY)**: NEVER use native `<select>`, `<select class="form-select">`, `<select class="form-control">`, or hand-rolled `<div class="dropdown-menu">` lists in Admin forms, modals, or filter bars. ALWAYS use `<app-royal-search-select>` (`@shared/components`, matching `.custom-search-select` in `searchable-dropdown-select.html`): pass `[searchable]="false"` for short static lists (2–5 options, Demo 1) and `[searchable]="true"` for long/dynamic lists (Demo 2). The ONLY allowed exception is an inline `pageSize` selector inside a compact pagination footer (`<= 1` per table footer).
- Never attach `.royal-form-container` (`1280px` max-width) onto Bootstrap `.modal-dialog` elements.
- Do not duplicate global Royal styles inside component SCSS.
- Do not invent a new visual pattern until the closest existing template has been checked.
- Keep Admin UI operational, dense, predictable, and consistent with Light mode templates.
