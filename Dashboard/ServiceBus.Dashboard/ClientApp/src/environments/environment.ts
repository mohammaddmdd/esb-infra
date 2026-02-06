// The file contents for the current environment will overwrite these during build.
// The build system defaults to the dev environment which uses `environment.ts`, but if you do
// `ng build --env=prod` then `environment.prod.ts` will be used instead.
// The list of which env maps to which file can be found in `.angular-cli.json`.

export const environment = {
  production: false,
  bypassDirtyFormConfirmation: false,
  applicationServiceUrl: 'http://localhost:35748',
  oAuthRedirectUrl: 'https://10.100.8.47:8444/clients/delegate-registration/',
  applicationBankName: 'sepah', //'sepah'
  updated: false
};
