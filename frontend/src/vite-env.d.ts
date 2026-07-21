/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** Base URL of the backend API, e.g. https://api.yourdomain.com. Leave empty
   * to use relative paths (dev server proxy, or same-origin deployment). */
  readonly VITE_API_BASE_URL?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}

/** Set by public/config.js at runtime, editable on the deployed server without
 * rebuilding. See src/api/client.ts for how it's used. */
interface Window {
  __RUNTIME_CONFIG__?: {
    API_BASE_URL?: string
  }
}
