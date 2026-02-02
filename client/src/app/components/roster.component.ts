import { Component, ChangeDetectionStrategy, input, computed } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { getPositionColor } from './position-badge.component';
import type { RosterSlot } from '../services/draft.service';

const ROSTER_POSITIONS = ['QB', 'RB', 'WR', 'TE', 'FLEX', 'K', 'DST'] as const;

@Component({
  selector: 'app-roster',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [MatCardModule],
  template: `
    <mat-card>
      <mat-card-header>
        <mat-card-title>Your Roster</mat-card-title>
      </mat-card-header>
      <mat-card-content>
        <div class="roster-slots">
          @for (position of rosterPositions; track position) {
            <div class="roster-slot" [style.border-color]="getColor(position)">
              <div class="slot-label" [style.background-color]="getColor(position)">
                {{ position }}
              </div>
              <div class="slot-player">
                {{ getPlayerForSlot(position) ?? '-' }}
              </div>
            </div>
          }
        </div>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .roster-slots {
      display: flex;
      flex-wrap: wrap;
      gap: 0.5rem;
    }

    .roster-slot {
      display: flex;
      flex-direction: column;
      min-height: 70px;
      width: 100px;
      border: 2px solid #ccc;
      border-radius: 4px;
      overflow: hidden;
    }

    .slot-label {
      padding: 0.25rem;
      text-align: center;
      font-size: 0.75rem;
      font-weight: 600;
      color: white;
    }

    .slot-player {
      flex: 1;
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 0.25rem;
      font-size: 0.8rem;
      text-align: center;
      word-break: break-word;
      line-height: 1.2;
    }
  `]
})
export class RosterComponent {
  readonly roster = input.required<RosterSlot[]>();

  readonly rosterPositions = ROSTER_POSITIONS;

  readonly rosterMap = computed(() => {
    const map = new Map<string, string | null>();
    for (const slot of this.roster()) {
      map.set(slot.position, slot.playerName);
    }
    return map;
  });

  getColor(position: string): string {
    return getPositionColor(position);
  }

  getPlayerForSlot(position: string): string | null {
    return this.rosterMap().get(position) ?? null;
  }
}
