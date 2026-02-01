import { Component, ChangeDetectionStrategy, input, output, signal, computed } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatTableModule } from '@angular/material/table';
import { MatDividerModule } from '@angular/material/divider';
import { PositionBadgeComponent } from './position-badge.component';
import type { Player, Defense } from '../services/draft.service';

const POSITIONS = ['ALL', 'QB', 'RB', 'WR', 'TE', 'FLEX', 'K', 'DST'] as const;

@Component({
  selector: 'app-player-list',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    MatCardModule,
    MatButtonModule,
    MatButtonToggleModule,
    MatTableModule,
    MatDividerModule,
    PositionBadgeComponent
  ],
  template: `
    <mat-card class="player-list-card">
      <mat-card-header>
        <mat-card-title>Available Players</mat-card-title>
      </mat-card-header>
      <mat-card-content>
        <mat-button-toggle-group
          [value]="selectedPosition()"
          (change)="selectedPosition.set($event.value)"
          class="position-filter">
          @for (pos of positions; track pos) {
            <mat-button-toggle [value]="pos">{{ pos }}</mat-button-toggle>
          }
        </mat-button-toggle-group>

        <div class="table-container">
          @if (selectedPosition() !== 'DST') {
            <table mat-table [dataSource]="filteredPlayers()" class="players-table">
              <ng-container matColumnDef="name">
                <th mat-header-cell *matHeaderCellDef>Name</th>
                <td mat-cell *matCellDef="let player">{{ player.name }}</td>
              </ng-container>

              <ng-container matColumnDef="position">
                <th mat-header-cell *matHeaderCellDef>Pos</th>
                <td mat-cell *matCellDef="let player">
                  <app-position-badge [position]="player.position" />
                </td>
              </ng-container>

              <ng-container matColumnDef="team">
                <th mat-header-cell *matHeaderCellDef>Team</th>
                <td mat-cell *matCellDef="let player">{{ player.nflTeam }}</td>
              </ng-container>

              <ng-container matColumnDef="projected">
                <th mat-header-cell *matHeaderCellDef>Proj</th>
                <td mat-cell *matCellDef="let player">{{ player.projectedPoints | number:'1.1-1' }}</td>
              </ng-container>

              <ng-container matColumnDef="action">
                <th mat-header-cell *matHeaderCellDef></th>
                <td mat-cell *matCellDef="let player">
                  <button mat-stroked-button class="draft-btn"
                          [disabled]="!canPick()"
                          (click)="onDraftPlayer(player)">
                    Draft
                  </button>
                </td>
              </ng-container>

              <tr mat-header-row *matHeaderRowDef="playerColumns"></tr>
              <tr mat-row *matRowDef="let row; columns: playerColumns;"></tr>
            </table>
          }

          @if (selectedPosition() === 'ALL' || selectedPosition() === 'DST') {
            @if (selectedPosition() === 'ALL') {
              <mat-divider class="divider"></mat-divider>
              <h3 class="section-title">Defenses</h3>
            }

            <table mat-table [dataSource]="defenses()" class="defenses-table">
              <ng-container matColumnDef="team">
                <th mat-header-cell *matHeaderCellDef>Team</th>
                <td mat-cell *matCellDef="let defense">{{ defense.nflTeam }} Defense</td>
              </ng-container>

              <ng-container matColumnDef="projected">
                <th mat-header-cell *matHeaderCellDef>Proj</th>
                <td mat-cell *matCellDef="let defense">{{ defense.projectedPoints | number:'1.1-1' }}</td>
              </ng-container>

              <ng-container matColumnDef="action">
                <th mat-header-cell *matHeaderCellDef></th>
                <td mat-cell *matCellDef="let defense">
                  <button mat-stroked-button class="draft-btn"
                          [disabled]="!canPick()"
                          (click)="onDraftDefense(defense)">
                    Draft
                  </button>
                </td>
              </ng-container>

              <tr mat-header-row *matHeaderRowDef="defenseColumns"></tr>
              <tr mat-row *matRowDef="let row; columns: defenseColumns;"></tr>
            </table>
          }
        </div>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .player-list-card {
      height: 100%;
    }

    /* Mobile-first: compact styles */
    .position-filter {
      margin-bottom: 0.75rem;
    }

    :host ::ng-deep .position-filter .mat-button-toggle-label-content {
      padding: 0 8px;
      line-height: 28px;
      font-size: 0.75rem;
    }

    .table-container {
      max-height: 500px;
      overflow-y: auto;
      overflow-x: hidden;
    }

    .players-table, .defenses-table {
      width: 100%;
    }

    .players-table th, .players-table td,
    .defenses-table th, .defenses-table td {
      padding: 0.35rem 0.25rem;
      font-size: 0.8rem;
      white-space: nowrap;
    }

    .draft-btn {
      font-size: 0.7rem;
      line-height: 1.5;
      padding: 2px 10px;
      min-width: unset;
    }

    .divider {
      margin: 1rem 0;
    }

    .section-title {
      margin: 0.5rem 0;
      font-size: 1rem;
    }

    /* Desktop: larger styles */
    @media (min-width: 768px) {
      .position-filter {
        margin-bottom: 1rem;
      }

      :host ::ng-deep .position-filter .mat-button-toggle-label-content {
        padding: 0 12px;
        line-height: 36px;
        font-size: 0.875rem;
      }

      .players-table th, .players-table td,
      .defenses-table th, .defenses-table td {
        padding: 0.5rem;
        font-size: 0.875rem;
      }

      .draft-btn {
        font-size: 0.875rem;
        line-height: 2;
        padding: 0 16px;
      }
    }
  `]
})
export class PlayerListComponent {
  readonly players = input.required<Player[]>();
  readonly defenses = input.required<Defense[]>();
  readonly canPick = input.required<boolean>();

  readonly draftPlayer = output<Player>();
  readonly draftDefense = output<Defense>();

  readonly positions = POSITIONS;
  readonly playerColumns = ['name', 'position', 'team', 'projected', 'action'];
  readonly defenseColumns = ['team', 'projected', 'action'];

  readonly selectedPosition = signal<string>('ALL');

  readonly filteredPlayers = computed(() => {
    const pos = this.selectedPosition();
    const players = this.players();

    if (pos === 'ALL') return players;
    if (pos === 'DST') return [];
    if (pos === 'FLEX') {
      return players.filter(p => ['RB', 'WR', 'TE'].includes(p.position));
    }
    return players.filter(p => p.position === pos);
  });

  onDraftPlayer(player: Player): void {
    this.draftPlayer.emit(player);
  }

  onDraftDefense(defense: Defense): void {
    this.draftDefense.emit(defense);
  }
}
