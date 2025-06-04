import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthenticationService } from '../services/authentication.service';
import { ConfigurationService } from '../configuration/configuration.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthenticationService);
  const configService = inject(ConfigurationService);
  const router = inject(Router);
  
  /* If authentication isn't required, then allow the user to passs the request */
  if (configService.disableAuthentication) {
    return true;
  }

  if (authService.isLoggedIn()) {
    return true;
  }

  router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
  return false;
};
