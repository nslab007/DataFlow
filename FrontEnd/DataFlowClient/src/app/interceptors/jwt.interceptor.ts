import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthenticationService } from '../services/authentication.service';
import { Router } from '@angular/router';
import { ConfigurationService } from '../configuration/configuration.service';

export const jwtInterceptor: HttpInterceptorFn = (req, next) => {
  const authenticationService = inject(AuthenticationService);
  const configService = inject(ConfigurationService);
  const router = inject(Router);

  console.log(
    'Interceptor config : ',
    configService,
    (configService as any).instanceId
  );
  /* If authentication isn't required, then allow the user to passs the request */
  if (configService.disableAuthentication) {
    return next(req);
  }

  var token = authenticationService.getToken();
  if (token) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      },
    });
    return next(req);
  }
  router.navigate(['/login']);
  return next(req);
};
