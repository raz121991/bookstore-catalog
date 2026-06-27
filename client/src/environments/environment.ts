// Production defaults. The build swaps in environment.development.ts for `ng serve`.
// An empty base URL means the API is served from the same origin as the client;
// set it to the deployed API's URL when they live apart.
export const environment = {
  production: true,
  apiBaseUrl: '',
};
