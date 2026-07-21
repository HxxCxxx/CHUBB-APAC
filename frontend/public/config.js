// Runtime config — plain static file, NOT compiled into the JS bundle.
// You can edit this directly on the deployed server (no rebuild needed) to
// point the already-built app at a different backend.
//
// Leave API_BASE_URL empty ("") when the frontend and API are served from the
// same origin (requests stay relative, e.g. /api/v1/policies) - this is the
// default and works for both local dev and a same-domain production deploy.
//
// Set it to the backend's origin (no trailing slash) only if the API is on a
// different domain, e.g. "https://api.yourdomain.com" or
// "https://yourdomain.com/CHUBBapi" for an IIS sub-application.
window.__RUNTIME_CONFIG__ = {
  API_BASE_URL: 'http://localhost/CHUBBapi',
}
