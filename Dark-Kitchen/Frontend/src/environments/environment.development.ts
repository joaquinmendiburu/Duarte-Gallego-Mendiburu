export const environment = {
    production: false,
    // Same origin as ng serve: avoids browser TLS to the API and CORS. Proxied to https://localhost:7155 (see proxy.conf.json).
    apiUrl: '/api/v1',
  };