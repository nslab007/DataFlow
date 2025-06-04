import { HttpBackend, HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { AppConfiguration } from './app-configuration';
import { firstValueFrom } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ConfigurationService {
  private appConfiguration!: AppConfiguration;
  constructor(private handler: HttpBackend) {}

  public async loadConfiguration(): Promise<void> {
    /*
        If we use here an normally injected HttpClient, 
          the Http interceptor will catch the request and try to inject the ConfigurationService
          before it's initialization => It will throw a null exception

        The solution => Using this HttpBackend, the interceptor will not catch the request.
     */
    const httpClient = new HttpClient(this.handler);
    const xConfig = await firstValueFrom(
      httpClient.get<AppConfiguration>('./assets/config.json')
    );
    this.appConfiguration = xConfig;
  }

  public getConfiguration(): AppConfiguration {
    return this.appConfiguration;
  }

  public getKey<T extends keyof AppConfiguration>(key: T): AppConfiguration[T] {
    return this.appConfiguration[key];
  }

  public get useAsServerless(): boolean {
    return this.getConfiguration().useAsServeless;
  }

  public get disableAuthentication(): boolean {
    return this.getConfiguration().disableAuthentication;
  }
}
