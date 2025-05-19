import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { AppConfiguration } from './app-configuration';
import { firstValueFrom } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ConfigurationService {
  private appConfiguration!: AppConfiguration;
  constructor(private httpClient: HttpClient) { }

  public loadConfiguration(): Promise<void> {
     return firstValueFrom(this.httpClient.get<AppConfiguration>("./assets/config.json"))
     .then(x => {this.appConfiguration = x});
  }


  
  public getConfiguration(): AppConfiguration {
    return this.appConfiguration;
  }

  public getKey<T extends keyof AppConfiguration>(key: T): AppConfiguration[T] {
    return this.appConfiguration[key];
  }
}
