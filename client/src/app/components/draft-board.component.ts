import { Component, ChangeDetectionStrategy, input, computed } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { getPositionTint } from './position-badge.component';
import type { TeamInfo, DraftPick } from '../services/draft.service';

interface BoardCell {
  pickNumber: number;
  teamId: string;
  pick: DraftPick | null;
}

interface BoardRow {
  round: number;
  cells: BoardCell[];
}

@Component({
  selector: 'app-draft-board',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [MatCardModule, MatTableModule],
  template: `
    <mat-card>
      <mat-card-header>
        <mat-card-title>Draft Board</mat-card-title>
      </mat-card-header>
      <mat-card-content>
        <div class="board-container">
          <table class="draft-board">
            <thead>
              <tr>
                <th class="round-header">Round</th>
                @for (team of sortedTeams(); track team.id) {
                  <th class="team-header" [class.current-picker]="team.id === currentPickerTeamId()">
                    {{ team.userName }}
                  </th>
                }
              </tr>
            </thead>
            <tbody>
              @for (row of boardRows(); track row.round) {
                <tr>
                  <td class="round-cell">{{ row.round }}</td>
                  @for (cell of row.cells; track cell.pickNumber) {
                    <td class="pick-cell"
                        [class.current-pick]="isCurrentPick(cell.pickNumber)"
                        [class.filled]="cell.pick !== null"
                        [style.background-color]="cell.pick ? getPickTint(cell.pick) : null">
                      @if (cell.pick; as pick) {
                        <div class="pick-content">
                          <span class="pick-position">{{ getPickPosition(pick) }}</span>
                          <span class="pick-name">{{ getPickName(pick) }}</span>
                        </div>
                      } @else {
                        <span class="pick-number">#{{ cell.pickNumber }}</span>
                      }
                    </td>
                  }
                </tr>
              }
            </tbody>
          </table>
        </div>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .board-container {
      overflow-x: auto;
    }

    .draft-board {
      width: 100%;
      border-collapse: collapse;
    }

    .draft-board th,
    .draft-board td {
      border: 1px solid #e0e0e0;
      padding: 0.25rem 0.375rem;
      text-align: center;
    }

    .round-header {
      width: 40px;
      background-color: #f5f5f5;
      font-size: 0.75rem;
    }

    .team-header {
      min-width: 110px;
      background-color: #f5f5f5;
      font-weight: 500;
      font-size: 0.8rem;
    }

    .team-header.current-picker {
      background-color: #c8e6c9;
    }

    .round-cell {
      font-weight: 600;
      font-size: 0.75rem;
      background-color: #fafafa;
    }

    .pick-cell {
      min-width: 110px;
      vertical-align: middle;
    }

    .pick-cell.current-pick {
      background-color: #fff3e0 !important;
      animation: pulse 1.5s infinite;
    }

    .pick-number {
      color: #bdbdbd;
      font-size: 0.7rem;
    }

    .pick-content {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 1px;
    }

    .pick-position {
      font-size: 0.65rem;
      font-weight: 600;
      text-transform: uppercase;
      opacity: 0.7;
    }

    .pick-name {
      font-size: 0.85rem;
      font-weight: 500;
      line-height: 1.1;
    }

    @keyframes pulse {
      0%, 100% { opacity: 1; }
      50% { opacity: 0.7; }
    }
  `]
})
export class DraftBoardComponent {
  readonly teams = input.required<TeamInfo[]>();
  readonly picks = input.required<DraftPick[]>();
  readonly currentPick = input.required<number>();
  readonly currentPickerTeamId = input<string | null>(null);

  readonly sortedTeams = computed(() => {
    return [...this.teams()].sort((a, b) => a.draftPosition - b.draftPosition);
  });

  readonly picksMap = computed(() => {
    const map = new Map<number, DraftPick>();
    for (const pick of this.picks()) {
      map.set(pick.pickNumber, pick);
    }
    return map;
  });

  readonly boardRows = computed((): BoardRow[] => {
    const teams = this.sortedTeams();
    const teamCount = teams.length || 4;
    const rounds = 7;
    const rows: BoardRow[] = [];

    for (let round = 1; round <= rounds; round++) {
      const isReverseRound = round % 2 === 0;
      const cells: BoardCell[] = [];

      for (const team of teams) {
        const basePickInRound = isReverseRound
          ? (teamCount - team.draftPosition + 1)
          : team.draftPosition;
        const pickNumber = (round - 1) * teamCount + basePickInRound;

        cells.push({
          pickNumber,
          teamId: team.id,
          pick: this.picksMap().get(pickNumber) ?? null
        });
      }

      rows.push({ round, cells });
    }

    return rows;
  });

  isCurrentPick(pickNumber: number): boolean {
    return pickNumber === this.currentPick();
  }

  getPickTint(pick: DraftPick): string {
    if (pick.defenseTeam) return getPositionTint('DST', 0.2);
    if (pick.playerPosition) return getPositionTint(pick.playerPosition, 0.2);
    return 'transparent';
  }

  getPickPosition(pick: DraftPick): string {
    if (pick.defenseTeam) return 'DST';
    return pick.playerPosition ?? '';
  }

  getPickName(pick: DraftPick): string {
    if (pick.defenseTeam) return pick.defenseTeam;
    return pick.playerName ?? '';
  }
}
