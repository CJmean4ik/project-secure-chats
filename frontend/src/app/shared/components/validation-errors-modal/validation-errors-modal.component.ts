import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ScButton } from '../sc-button/sc-button';

export interface ValidationErrorsModalData {
  title: string;
  detail: string;
  fields: Record<string, string[]>;
}

export const REGISTER_FIELD_LABELS: Record<string, string> = {
  username: "Ім'я користувача",
  email: 'Email',
  firstName: "Ім'я",
  middleName: 'По батькові',
  lastName: 'Прізвище',
  password: 'Пароль',
  confirmPassword: 'Підтвердження пароля',
};

@Component({
  selector: 'app-validation-errors-modal',
  standalone: true,
  imports: [ScButton],
  templateUrl: './validation-errors-modal.component.html',
  styleUrl: './validation-errors-modal.component.css',
})
export class ValidationErrorsModalComponent {
  @Input() data: ValidationErrorsModalData | null = null;
  @Input() fieldLabels: Record<string, string> = REGISTER_FIELD_LABELS;
  @Output() closed = new EventEmitter<void>();

  protected get fieldEntries(): [string, string[]][] {
    if (!this.data?.fields || typeof this.data.fields !== 'object') return [];
    return Object.entries(this.data.fields);
  }

  protected getFieldLabel(fieldKey: string): string {
    return this.fieldLabels[fieldKey] ?? fieldKey;
  }

  protected close(): void {
    this.closed.emit();
  }
}
