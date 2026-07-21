# Chubb APAC · Policy Dashboard (Frontend)

React + TypeScript + Vite dashboard consuming the CHUBBbackend Policy API.

## Run locally

1. Start the backend (`CHUBBbackend` in VS2022, or `dotnet run` — listens on `http://localhost:5275`).
2. Start the frontend:

```bash
npm install
npm run dev        # http://localhost:5173 — /api requests proxy to :5275
```

Other scripts: `npm test` (Vitest + Testing Library), `npm run build` (type-check + production build), `npm run lint` (oxlint).

## Features

- **Policy table** — server-side pagination, sorting (click column headers), filtering (status, line of business, region, effective-date range) and debounced free-text search.
- **Bulk flag-for-review** — multi-select with select-all/indeterminate header checkbox; flag or unflag via `PATCH /api/v1/policies/flag`.
- **Summary panel** — counts by status, premium by line of business, expiring-soon count; recalculated server-side whenever filters change.
- **Loading / empty / error states** throughout, with retry actions and skeleton placeholders.

## Architecture notes

- `src/api` — typed fetch client and endpoint functions; the only place that knows about HTTP.
- `src/hooks` — state management:
  - *Server state*: `useAsyncData` (abort-on-stale, keep-previous-data, reload) wrapped by `usePolicies` / `usePolicySummary`.
  - *URL state*: `usePolicyQueryState` — the entire list query lives in the URL, so any view is shareable and bookmarkable (`replaceState` to avoid history spam).
  - *Client state*: selection, theme preference.
- `src/components` — presentational, single-responsibility components; data flows in via props from `App`.
- `src/lib` — pure logic (query serialization, formatting, storage abstraction) covered by unit tests.
- **Theming** — design tokens as CSS custom properties in `src/styles/tokens.css`; light/dark via `data-theme` on `<html>`, system preference respected, explicit choice persisted through the namespaced localStorage abstraction; a boot script in `index.html` prevents theme flash.
- **Accessibility** — labelled controls, `aria-sort` on sortable headers, `aria-live` status regions, visible focus rings, `prefers-reduced-motion` respected, WCAG-AA-checked token contrast.
