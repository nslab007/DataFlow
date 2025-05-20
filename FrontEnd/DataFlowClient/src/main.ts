import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { AppComponent } from './app/app.component';
import { ConfigurationService } from './app/configuration/configuration.service';
import { provideHttpClient } from '@angular/common/http';
import { APP_INITIALIZER } from '@angular/core';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';


export function loadAppConfig(configService: ConfigurationService) {
  return () => configService.loadConfiguration();
}

bootstrapApplication(AppComponent, {
  providers: [
    ConfigurationService,
    provideHttpClient(),
    {
      provide: APP_INITIALIZER,
      useFactory: loadAppConfig,
      deps: [ConfigurationService],
      multi: true
    }, provideAnimationsAsync('noop')
  ]
}).catch(err => console.error(err));