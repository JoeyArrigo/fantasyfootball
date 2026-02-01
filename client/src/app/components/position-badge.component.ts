import { Component, ChangeDetectionStrategy, input, computed } from '@angular/core';

const POSITION_COLORS: Record<string, string> = {
  QB: '#ff6b6b',
  RB: '#4ecdc4',
  WR: '#45b7d1',
  TE: '#f9ca24',
  K: '#a29bfe',
  DST: '#fd79a8',
  FLEX: '#00b894'
};

@Component({
  selector: 'app-position-badge',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <span class="badge" [style.background-color]="color()">
      {{ position() }}
    </span>
  `,
  styles: [`
    .badge {
      display: inline-block;
      padding: 0.25rem 0.5rem;
      border-radius: 4px;
      font-size: 0.75rem;
      font-weight: 500;
      color: white;
    }
  `]
})
export class PositionBadgeComponent {
  readonly position = input.required<string>();

  readonly color = computed(() => POSITION_COLORS[this.position()] ?? '#6c757d');
}

export function getPositionColor(position: string): string {
  return POSITION_COLORS[position] ?? '#6c757d';
}
