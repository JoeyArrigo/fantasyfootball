import { Component, ChangeDetectionStrategy, inject, OnDestroy, effect, computed } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { ScoreboardService, TeamStanding } from '../services/scoreboard.service';
import { PositionBadgeComponent } from '../components/position-badge.component';

@Component({
  selector: 'app-scoreboard-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    DecimalPipe,
    MatCardModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatTableModule,
    MatChipsModule,
    PositionBadgeComponent
  ],
  template: `
    <div class="page-container">
      <h1>Fantasy Football Scoreboard</h1>

      @if (scoreboardService.isLoading()) {
        <div class="loading-container">
          <mat-spinner diameter="48"></mat-spinner>
          <p>Loading scoreboard...</p>
        </div>
      } @else if (scoreboardService.error(); as error) {
        <mat-card class="error-card">
          <mat-card-header>
            <mat-card-title>Error</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <p>{{ error }}</p>
            <a mat-raised-button color="primary" routerLink="/">Go to Home</a>
          </mat-card-content>
        </mat-card>
      } @else if (scoreboardService.standings().length === 0) {
        <mat-card class="info-card">
          <mat-card-header>
            <mat-card-title>No Data</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <p>No scoreboard data available. Make sure the draft is complete.</p>
            <a mat-raised-button color="primary" routerLink="/">Go to Home</a>
          </mat-card-content>
        </mat-card>
      } @else {
        <!-- Standings Table -->
        <mat-card class="standings-card">
          <mat-card-header>
            <mat-card-title>Standings</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <table mat-table [dataSource]="scoreboardService.standings()" class="standings-table">
              <ng-container matColumnDef="rank">
                <th mat-header-cell *matHeaderCellDef>Rank</th>
                <td mat-cell *matCellDef="let team; let i = index">
                  @switch (i) {
                    @case (0) {
                      <span class="rank-badge first">1st</span>
                    }
                    @case (1) {
                      <span class="rank-badge second">2nd</span>
                    }
                    @case (2) {
                      <span class="rank-badge third">3rd</span>
                    }
                    @default {
                      <span class="rank-badge">{{ i + 1 }}</span>
                    }
                  }
                </td>
              </ng-container>

              <ng-container matColumnDef="team">
                <th mat-header-cell *matHeaderCellDef>Team</th>
                <td mat-cell *matCellDef="let team">
                  <strong>{{ team.teamName }}</strong>
                </td>
              </ng-container>

              <ng-container matColumnDef="score">
                <th mat-header-cell *matHeaderCellDef class="text-right">Total Points</th>
                <td mat-cell *matCellDef="let team" class="text-right">
                  <strong>{{ team.totalScore | number:'1.1-1' }}</strong>
                </td>
              </ng-container>

              <tr mat-header-row *matHeaderRowDef="standingsColumns"></tr>
              <tr mat-row *matRowDef="let row; columns: standingsColumns;"></tr>
            </table>
          </mat-card-content>
        </mat-card>

        <!-- Team Rosters -->
        <h2>Team Rosters</h2>
        <div class="rosters-grid">
          @for (team of scoreboardService.standings(); track team.teamId) {
            <mat-card class="roster-card">
              <mat-card-header>
                <mat-card-title>{{ team.teamName }}</mat-card-title>
                <mat-card-subtitle>
                  <span class="total-score">{{ team.totalScore | number:'1.1-1' }} pts</span>
                  <span class="total-projected">({{ team.totalProjectedPoints | number:'1.1-1' }} proj)</span>
                </mat-card-subtitle>
              </mat-card-header>
              <mat-card-content>
                <table mat-table [dataSource]="team.roster" class="roster-table">
                  <ng-container matColumnDef="position">
                    <th mat-header-cell *matHeaderCellDef>Pos</th>
                    <td mat-cell *matCellDef="let slot">
                      <app-position-badge [position]="slot.position" />
                    </td>
                  </ng-container>

                  <ng-container matColumnDef="player">
                    <th mat-header-cell *matHeaderCellDef>Player</th>
                    <td mat-cell *matCellDef="let slot">{{ slot.playerName }}</td>
                  </ng-container>

                  <ng-container matColumnDef="team">
                    <th mat-header-cell *matHeaderCellDef>Team</th>
                    <td mat-cell *matCellDef="let slot">{{ slot.nflTeam }}</td>
                  </ng-container>

                  <ng-container matColumnDef="projected">
                    <th mat-header-cell *matHeaderCellDef class="text-right">Proj</th>
                    <td mat-cell *matCellDef="let slot" class="text-right">
                      {{ slot.projectedPoints | number:'1.1-1' }}
                    </td>
                  </ng-container>

                  <ng-container matColumnDef="score">
                    <th mat-header-cell *matHeaderCellDef class="text-right">Pts</th>
                    <td mat-cell *matCellDef="let slot" class="text-right">
                      {{ slot.score | number:'1.1-1' }}
                    </td>
                  </ng-container>

                  <tr mat-header-row *matHeaderRowDef="rosterColumns"></tr>
                  <tr mat-row *matRowDef="let row; columns: rosterColumns;"></tr>
                </table>
              </mat-card-content>
            </mat-card>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .page-container {
      padding: 1rem;
      max-width: 1200px;
      margin: 0 auto;
    }

    h1 {
      margin-bottom: 1.5rem;
    }

    h2 {
      margin: 2rem 0 1rem;
    }

    .loading-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 3rem;
      gap: 1rem;
    }

    .error-card, .info-card {
      max-width: 500px;
    }

    .standings-card {
      margin-bottom: 1rem;
    }

    .standings-table {
      width: 100%;
    }

    .rank-badge {
      display: inline-block;
      padding: 0.25rem 0.5rem;
      border-radius: 4px;
      font-size: 0.875rem;
      background-color: #e0e0e0;
    }

    .rank-badge.first {
      background-color: #ffd700;
      color: #333;
    }

    .rank-badge.second {
      background-color: #c0c0c0;
      color: #333;
    }

    .rank-badge.third {
      background-color: #cd7f32;
      color: white;
    }

    .text-right {
      text-align: right;
    }

    .rosters-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(350px, 1fr));
      gap: 1rem;
    }

    .roster-card {
      height: fit-content;
    }

    .total-score {
      font-size: 1.1rem;
      font-weight: 500;
      color: #1976d2;
    }

    .total-projected {
      font-size: 0.9rem;
      color: #666;
      margin-left: 0.5rem;
    }

    .roster-table {
      width: 100%;
    }

    mat-card-content {
      padding-top: 1rem;
    }
  `]
})
export class ScoreboardPage implements OnDestroy {
  readonly scoreboardService = inject(ScoreboardService);
  private readonly route = inject(ActivatedRoute);

  readonly standingsColumns = ['rank', 'team', 'score'];
  readonly rosterColumns = ['position', 'player', 'team', 'projected', 'score'];

  private readonly queryParams = toSignal(this.route.queryParams);
  private readonly leagueId = computed(() => {
    const params = this.queryParams();
    const id = params?.['leagueId'];
    return id ? parseInt(id, 10) : null;
  });

  constructor() {
    effect(() => {
      const leagueId = this.leagueId();
      if (leagueId) {
        this.scoreboardService.connect(leagueId);
      }
    });
  }

  ngOnDestroy(): void {
    this.scoreboardService.disconnect();
  }
}
