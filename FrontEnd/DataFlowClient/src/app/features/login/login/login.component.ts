import { Component } from '@angular/core';
import { AuthenticationService } from '../../../services/authentication.service';
import { switchMap, tap } from 'rxjs';
import {
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { CommonModule } from '@angular/common';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    ReactiveFormsModule,
    MatInputModule,
    MatButtonModule,
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  protected loginForm: FormGroup;

  constructor(
    private authService: AuthenticationService,
    private router: Router,
    private formBuilder: FormBuilder
  ) {
    this.loginForm = this.formBuilder.group({
      user: ['', [Validators.required, Validators.minLength(3)]],
      pwd: ['', [Validators.required]],
    });
  }

  protected onSubmit(): void {
    if (this.loginForm.valid) {
      const formValue = this.loginForm.value;
      const user = formValue.user;
      const pwd = formValue.pwd;
      if (user && pwd)
        this.authService
          .login(user, pwd)
          .pipe(tap((x) => console.log(x)))
          .subscribe((response) => {
            this.authService.saveToken(response.token);
            this.router.navigate(['/dashboard']);
          });
    }
  }
}
