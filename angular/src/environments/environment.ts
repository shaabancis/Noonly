import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

export const environment = {
  production: false,
  application: {
    baseUrl,
    name: 'Noonly',
    logoUrl: '',
  },
  oAuthConfig: {
    issuer: 'https://localhost:44316/',
    redirectUri: baseUrl,
    clientId: 'Noonly_App',
    responseType: 'code',
    scope: 'offline_access Noonly',
    requireHttps: true,
  },
  apis: {
    default: {
      url: 'https://localhost:44316',
      rootNamespace: 'Noonly',
    },
  },
} as Environment;
