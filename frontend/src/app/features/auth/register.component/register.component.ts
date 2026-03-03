import { ChangeDetectorRef, Component, inject } from '@angular/core';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { ScButton } from '../../../shared/components/sc-button/sc-button';
import { ScInput } from '../../../shared/components/sc-input/sc-input';
import { AuthService, KeyPairService } from '../../../core';
import type { ApiError, RegisterRequest } from '../../../core/auth/models/auth.types';
import {
  ValidationErrorsModalComponent,
  type ValidationErrorsModalData,
} from '../../../shared/components/validation-errors-modal/validation-errors-modal.component';

function passwordMatchValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const group = control.parent;
    if (!group) return null;
    const password = group.get('password')?.value;
    const confirm = control.value;
    return password === confirm ? null : { passwordMismatch: true };
  };
}

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    ScButton,
    ScInput,
    ValidationErrorsModalComponent,
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  private readonly authService = inject(AuthService);
  private readonly keyPairService = inject(KeyPairService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  protected registerForm: FormGroup;
  protected submitError: string | null = null;
  protected validationModalData: ValidationErrorsModalData | null = null;
  protected isSubmitting = false;

  constructor(private fb: FormBuilder) {
    this.registerForm = this.fb.group({
      username: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      firstName: ['', [Validators.required]],
      middleName: [''],
      lastName: ['', [Validators.required]],
      password: ['', [Validators.required]],
      confirmPassword: ['', [Validators.required, passwordMatchValidator()]],
    });
  }

  protected async onSubmit(): Promise<void> {
    this.submitError = null;
    this.validationModalData = null;

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      this.submitError = 'Заповніть усі обов\'язкові поля та перевірте правильність даних (зокрема збіг паролів).';
      return;
    }

    const value = this.registerForm.getRawValue();
    const username = value.username as string;

    this.isSubmitting = true;
    try {
      const keys = await this.keyPairService.generateRegistrationKeyPairs();
      this.keyPairService.storePrivateKeys(
        username,
        keys.privateKeyEncryption,
        keys.privateKeySigning,
      );

      const payload: RegisterRequest = {
        Username: username,
        Password: value.password,
        Email: value.email,
        PublicKeyEncryption: keys.publicKeyEncryption,
        PublicKeySigning: keys.publicKeySigning,
        FirstName: value.firstName,
        MiddleName: value.middleName ?? '',
        LastName: value.lastName,
      };

      this.authService
        .register(payload)
        .pipe(finalize(() => (this.isSubmitting = false)))
        .subscribe((res) => {
          if (res.isSuccess) {
            this.router.navigate(['/chat'], { replaceUrl: true });
            return;
          }
          if (res.error?.fields && Object.keys(res.error.fields).length > 0) {
            this.validationModalData = this.toValidationModalData(res.message, res.error);
            this.submitError = null;
            this.cdr.detectChanges();
          } else {
            this.validationModalData = null;
            this.submitError = this.authService.registerError() ?? res.message;
          }
        });
    } catch (err) {
      this.isSubmitting = false;
      this.submitError =
        err instanceof Error ? err.message : 'Помилка генерації ключів';
    }
  }

  private toValidationModalData(
    fallbackTitle: string,
    error: ApiError,
  ): ValidationErrorsModalData {
    const fields: Record<string, string[]> = {};
    if (error.fields && typeof error.fields === 'object') {
      for (const [key, value] of Object.entries(error.fields)) {
        fields[key] = Array.isArray(value) ? value : [String(value)];
      }
    }
    return {
      title: error.message || fallbackTitle,
      detail: error.detail || '',
      fields,
    };
  }

  protected onValidationModalClosed(): void {
    this.validationModalData = null;
  }
}
