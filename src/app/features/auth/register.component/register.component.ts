import { Component } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ScButton } from '../../../shared/components/sc-button/sc-button';
import { ScInput } from '../../../shared/components/sc-input/sc-input';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, ScButton, ScInput],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  protected registerForm: FormGroup;

  constructor(private fb: FormBuilder) {
    this.registerForm = this.fb.group({
      email: [''],
      password: [''],
      confirmPassword: [''],
    });
  }

  protected onSubmit(): void {
    if (this.registerForm.invalid) return;
    // TODO: register API + validation (password match)
  }
}
