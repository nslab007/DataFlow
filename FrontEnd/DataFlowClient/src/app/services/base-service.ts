import { HttpHeaders } from "@angular/common/http";

export class BaseService {
  public getGenericHeader(): HttpHeaders {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      Accept: 'application/json',
    });
    return headers;
  }
}
