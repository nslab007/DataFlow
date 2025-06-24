import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BaseService } from '../../base-service';
import { ConfigurationService } from '../../../configuration/configuration.service';
import { catchError, Observable, of } from 'rxjs';
import { IngestionConfigurationResource } from '../../../models/ingestion-configuration.resource';

@Injectable({
  providedIn: 'root',
})
export class IngestionConfigurationService extends BaseService {
  private readonly ingestionConfigurationApi: string =
    'api/ingestionConfiguration/';

  constructor(
    private httpClient: HttpClient,
    private configurationService: ConfigurationService
  ) {
    super();
  }

  public getAllActiveIngestionConfigurations$(): Observable<
    IngestionConfigurationResource[]
  > {
    var headers = this.getGenericHeader();
    const ingestConfigUrl = new URL(
      this.ingestionConfigurationApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getActiveConfigurationUrl = new URL(
      'all/active',
      ingestConfigUrl.href
    );
    return this.httpClient.get<IngestionConfigurationResource[]>(
      getActiveConfigurationUrl.href,
      { headers: headers }
    );
  }

  public getAllIngestionConfigurations$(): Observable<
    IngestionConfigurationResource[]
  > {
    var headers = this.getGenericHeader();
    const ingestConfigUrl = new URL(
      this.ingestionConfigurationApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getActiveConfigurationUrl = new URL('all', ingestConfigUrl.href);
    return this.httpClient
      .get<IngestionConfigurationResource[]>(getActiveConfigurationUrl.href, {
        headers: headers,
      })
      .pipe(
        catchError((err) => {
          if (err.status === 404) {
            return of([]);
          }
          throw err;
        })
      );
  }

  public createConfiguration$(
    ingestionConfig: IngestionConfigurationResource
  ): Observable<IngestionConfigurationResource> {
    var headers = this.getGenericHeader();
    const ingestConfigUrl = new URL(
      this.ingestionConfigurationApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getActiveConfigurationUrl = new URL('', ingestConfigUrl.href);
    return this.httpClient.post<IngestionConfigurationResource>(
      getActiveConfigurationUrl.href,
      ingestionConfig,
      { headers: headers }
    );
  }

  public updateConfiguration$(
    ingestionConfig: IngestionConfigurationResource
  ): Observable<IngestionConfigurationResource> {
    var headers = this.getGenericHeader();
    const ingestConfigUrl = new URL(
      this.ingestionConfigurationApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getActiveConfigurationUrl = new URL('', ingestConfigUrl.href);
    return this.httpClient.put<IngestionConfigurationResource>(
      getActiveConfigurationUrl.href,
      ingestionConfig,
      { headers: headers }
    );
  }

  public deleteConfiguration$(idConfig: number): Observable<object> {
    var headers = this.getGenericHeader();
    const ingestConfigUrl = new URL(
      this.ingestionConfigurationApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getActiveConfigurationUrl = new URL(
      `${idConfig}`,
      ingestConfigUrl.href
    );
    return this.httpClient.delete(getActiveConfigurationUrl.href, {
      headers: headers,
    });
  }
}
