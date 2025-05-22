import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ConfigurationService } from '../configuration/configuration.service';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {
  constructor(
    private httpClient: HttpClient,       
    private configurationService: ConfigurationService) { }
    public login(login: string, password: string): Observable<{ token: string }> {
      const loginEndpoint = `${this.configurationService.getConfiguration().authentificationApi}/login`;
      return this.httpClient.post<{ token: string }>(loginEndpoint, { email: login, password: password })
    }

    public saveToken(token: string): void {
      localStorage.setItem("token", token)
    }

    public getToken(): string | null {
      return localStorage.getItem("token");
    }

    public logout(): void {
      localStorage.removeItem("token");
    }
}
