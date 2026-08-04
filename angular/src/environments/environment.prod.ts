import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

const oAuthConfig = {
  issuer: 'https://localhost:44320/',
  redirectUri: baseUrl,
  clientId: 'simple_cms_App',
  responseType: 'code',
  scope: 'offline_access simple_cms',
  requireHttps: true,
};

export const environment = {
  production: true,
  application: {
    baseUrl,
    name: 'simple_cms',
  },
  oAuthConfig,
  apis: {
    default: {
      url: 'https://localhost:44320',
      rootNamespace: 'simple_cms',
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
