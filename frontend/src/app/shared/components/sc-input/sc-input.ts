import {
  Component,
  forwardRef,
  Input,
  signal,
} from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

export type ScInputLeftIcon = 'email' | 'lock' | '';

@Component({
  selector: 'app-sc-input',
  imports: [],
  templateUrl: './sc-input.html',
  styleUrl: './sc-input.css',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => ScInput),
      multi: true,
    },
  ],
})
export class ScInput implements ControlValueAccessor {
  @Input() label = '';
  @Input() placeholder = '';
  @Input() type: 'text' | 'email' | 'password' = 'text';
  @Input() leftIcon: ScInputLeftIcon = '';
  @Input() showPasswordToggle = false;
  @Input() autocomplete: string | null = null;
  @Input() disabled = false;

  protected readonly passwordVisible = signal(false);
  protected value = '';
  protected onChange: (value: string) => void = () => {};
  protected onTouched: () => void = () => {};

  get effectiveType(): 'text' | 'email' | 'password' {
    if (this.type !== 'password') return this.type;
    return this.showPasswordToggle && this.passwordVisible() ? 'text' : 'password';
  }

  togglePasswordVisibility(): void {
    this.passwordVisible.update((v) => !v);
  }

  onInput(event: Event): void {
    const target = event.target as HTMLInputElement;
    this.value = target.value;
    this.onChange(this.value);
  }

  onBlur(): void {
    this.onTouched();
  }

  writeValue(value: string): void {
    this.value = value ?? '';
  }

  registerOnChange(fn: (value: string) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }
}
