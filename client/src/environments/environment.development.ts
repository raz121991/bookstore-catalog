// The API runs on its own Kestrel port during development; CORS allows this origin.
export const environment = {
  production: false,
  apiBaseUrl: 'http://localhost:5033',
};
