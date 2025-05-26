import { APP_INITIALIZER, ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { jwtInterceptor } from './interceptors/jwt.interceptor';
import { ConfigurationService } from './configuration/configuration.service';

export function loadAppConfig(configService: ConfigurationService) {
  return () => configService.loadConfiguration();
}

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    ConfigurationService,
    {
      provide: APP_INITIALIZER, // says that configuration have to be loaded at startup
      useFactory: loadAppConfig,
      deps: [ConfigurationService],
      multi: true,
    },
    provideHttpClient(withInterceptors([jwtInterceptor])), // declare here the usage of jwtInterceptor

  ],
};
