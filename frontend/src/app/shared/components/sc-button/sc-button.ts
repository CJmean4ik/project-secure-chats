import {Component, EventEmitter, Input, Output} from '@angular/core';

export type ScButtonVariant = 'primary' | 'secondary';

@Component({
  selector: 'app-sc-button',
  imports: [],
  templateUrl: './sc-button.html',
  styleUrl: './sc-button.css',
})
export class ScButton {
  @Input() label: string = 'Button';
  @Input() variant: ScButtonVariant = 'primary';
  @Input() type: 'button' | 'submit' | 'reset' = 'button';
  @Input() disabled = false;

  @Output() onClick: EventEmitter<PointerEvent> = new EventEmitter();

  protected onClicked($event: PointerEvent): void { this.onClick.emit($event); }
}

