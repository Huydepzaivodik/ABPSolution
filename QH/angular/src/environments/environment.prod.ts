import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

const oAuthConfig = {
  issuer: 'https://localhost:44306/',
  redirectUri: baseUrl,
  clientId: 'QH_App',
  responseType: 'code',
  scope: 'offline_access QH',
  requireHttps: true,
};

export const environment = {
  production: true,
  application: {
    baseUrl,
    name: 'QH',
  },
  oAuthConfig,
  apis: {
    default: {
      url: 'https://localhost:44306',
      rootNamespace: 'QH',
    },
    AbpAccountPublic: {
      url: oAuthConfig.issuer,
      rootNamespace: 'AbpAccountPublic',
    },
  },
  remoteEnv: {
    url: '/getEnvConfig',
    mergeStrategy: 'deepmerge'
  }
} as Environment;
