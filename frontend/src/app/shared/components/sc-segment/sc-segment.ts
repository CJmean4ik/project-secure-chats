import { Component, EventEmitter, Input, Output } from '@angular/core';

export interface ScSegmentOption<T = string> {
  value: T;
  label: string;
}

@Component({
  selector: 'app-sc-segment',
  imports: [],
  templateUrl: './sc-segment.html',
  styleUrl: './sc-segment.css',
})
export class ScSegment<T = string> {
  @Input() options: ScSegmentOption<T>[] = [];
  @Input() value: T | null = null;

  @Output() valueChange = new EventEmitter<T>();

  select(option: ScSegmentOption<T>): void {
    this.value = option.value;
    this.valueChange.emit(option.value);
  }

  isSelected(option: ScSegmentOption<T>): boolean {
    return this.value === option.value;
  }
}
