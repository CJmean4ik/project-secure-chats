import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ScButton } from '../../../shared/components/sc-button/sc-button';
import { ScInput } from '../../../shared/components/sc-input/sc-input';
import { AuthService } from '../../../core';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, ScButton, ScInput],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  protected readonly loginForm: FormGroup;
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  constructor(private fb: FormBuilder) {
    this.loginForm = this.fb.group({
      email: [''],
      password: [''],
    });
  }

  protected onSubmit(): void {
    if (this.loginForm.invalid) return;
    const { email, password } = this.loginForm.getRawValue();
    this.auth
      .login({ Username: email ?? '', Password: password ?? '' })
      .subscribe((res) => {
        if (res.isSuccess) {
          this.router.navigate(['/chat']);
        }
      });
  }
}
