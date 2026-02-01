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
                  <button mat-flat-button color="primary" size="small"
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
                  <button mat-flat-button color="primary" size="small"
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

    .position-filter {
      margin-bottom: 1rem;
      flex-wrap: wrap;
    }

    .table-container {
      max-height: 500px;
      overflow-y: auto;
    }

    .players-table, .defenses-table {
      width: 100%;
    }

    .divider {
      margin: 1rem 0;
    }

    .section-title {
      margin: 0.5rem 0;
      font-size: 1rem;
    }

    button[size="small"] {
      transform: scale(0.85);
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
