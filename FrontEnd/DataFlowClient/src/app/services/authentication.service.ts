import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ConfigurationService } from '../configuration/configuration.service';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class AuthenticationService {
  constructor(
    private httpClient: HttpClient,
    private configurationService: ConfigurationService
  ) {}
  public login(login: string, password: string): Observable<{ token: string }> {
    const loginEndpoint = `${
      this.configurationService.getConfiguration().authentificationApi
    }/login`;
    return this.httpClient.post<{ token: string }>(loginEndpoint, {
      email: login,
      password: password,
    });
  }

  public saveToken(token: string): void {
    localStorage.setItem('token', token);
  }

  public getToken(): string | null {
    return localStorage.getItem('token');
  }

  public isLoggedIn(): boolean {
    var token = this.getToken();
    if (token) {
      const payload = this.decodeToken(token);
      if (!payload || !payload.exp) return false;

      const expiry = payload.exp;
      const now = Math.floor(Date.now() / 1000); // En secondes

      return expiry > now;
    }
    return false;
  }

  public logout(): void {
    localStorage.removeItem('token');
  }

  private decodeToken(token: string): any | null {
    try {
      const payloadBase64 = token.split('.')[1];
      const payloadJson = atob(payloadBase64); // decode base64
      return JSON.parse(payloadJson);
    } catch (error) {
      return null;
    }
  }
}
