import type { ScSegmentOption } from '../components/sc-segment/sc-segment';

export enum AuthMode {
  login = 'login',
  register = 'register',
}

export const AUTH_OPTIONS: ScSegmentOption<AuthMode>[] = [
  { value: AuthMode.login, label: 'Вхід' },
  { value: AuthMode.register, label: 'Реєстрація' },
];
