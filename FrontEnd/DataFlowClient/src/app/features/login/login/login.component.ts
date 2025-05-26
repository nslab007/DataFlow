import { Component } from '@angular/core';
import { AuthenticationService } from '../../../services/authentication.service';
import { switchMap, tap } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  protected user: string | undefined;
  protected pwd: string | undefined;
  constructor(
    private authService: AuthenticationService,
    private router: Router
  ) {}

  protected login(): void {
    if (this.user && this.pwd)
      this.authService
        .login(this.user, this.pwd)
        .pipe(tap((x) => console.log(x)))
        .subscribe((response) => {
          this.authService.saveToken(response.token);
          this.router.navigate(['/feeds']);
        });
  }
}
