import { Component, ChangeDetectionStrategy, input, computed } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { getPositionColor } from './position-badge.component';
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
                        [class.filled]="cell.pick !== null">
                      @if (cell.pick; as pick) {
                        <div class="pick-content">
                          <span class="pick-name" [style.border-left-color]="getPickColor(pick)">
                            {{ getPickName(pick) }}
                          </span>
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
      font-size: 0.875rem;
    }

    .draft-board th,
    .draft-board td {
      border: 1px solid #e0e0e0;
      padding: 0.5rem;
      text-align: center;
    }

    .round-header {
      width: 60px;
      background-color: #f5f5f5;
    }

    .team-header {
      min-width: 100px;
      background-color: #f5f5f5;
      font-weight: 500;
    }

    .team-header.current-picker {
      background-color: #c8e6c9;
    }

    .round-cell {
      font-weight: 600;
      background-color: #fafafa;
    }

    .pick-cell {
      min-width: 100px;
      height: 50px;
      vertical-align: middle;
    }

    .pick-cell.current-pick {
      background-color: #fff3e0;
      animation: pulse 1.5s infinite;
    }

    .pick-cell.filled {
      background-color: #fafafa;
    }

    .pick-number {
      color: #9e9e9e;
      font-size: 0.75rem;
    }

    .pick-content {
      display: flex;
      justify-content: center;
    }

    .pick-name {
      font-size: 0.75rem;
      padding-left: 0.5rem;
      border-left: 3px solid #ccc;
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

  getPickColor(pick: DraftPick): string {
    if (pick.defenseTeam) return getPositionColor('DST');
    if (pick.playerPosition) return getPositionColor(pick.playerPosition);
    return '#ccc';
  }

  getPickName(pick: DraftPick): string {
    if (pick.defenseTeam) return `${pick.defenseTeam} DEF`;
    return pick.playerName ?? '';
  }
}
