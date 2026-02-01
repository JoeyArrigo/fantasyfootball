import { Component, ChangeDetectionStrategy, inject, OnInit, OnDestroy, computed } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../services/auth.service';
import { DraftService } from '../services/draft.service';

@Component({
  selector: 'app-draft-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatChipsModule,
    MatListModule,
    MatIconModule
  ],
  template: `
    <div class="page-container">
      <!-- Header -->
      <div class="header">
        <div class="header-left">
          <h1>Draft Room</h1>
          @if (draftService.currentTeam(); as team) {
            <span class="team-name">{{ team.userName }}</span>
          }
          <span class="status-chip" [class]="statusClass()">
            {{ statusText() }}
          </span>
        </div>
        <div class="header-right">
          <button mat-stroked-button (click)="logout()">Logout</button>
        </div>
      </div>

      @if (draftService.isLoading()) {
        <div class="loading-container">
          <mat-spinner diameter="48"></mat-spinner>
          <p>Loading draft...</p>
        </div>
      } @else if (draftService.error(); as error) {
        <div class="error-message">{{ error }}</div>
      } @else {
        <!-- Waiting State -->
        @if (!draftService.draftStarted()) {
          <mat-card class="waiting-card">
            <mat-card-header>
              <mat-card-title>Waiting for players...</mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <p class="team-count">
                <strong>{{ draftService.teamCount() }}</strong> / 4 teams have joined.
              </p>
              <p>The draft will begin automatically when all 4 teams are ready.</p>

              <h3>Teams in League:</h3>
              <mat-list>
                @for (team of draftService.league()?.teams; track team.id) {
                  <mat-list-item>
                    <mat-icon matListItemIcon>person</mat-icon>
                    <span matListItemTitle>{{ team.userName }}</span>
                    <span matListItemLine>Draft Position: {{ team.draftPosition }}</span>
                  </mat-list-item>
                }
              </mat-list>
            </mat-card-content>
          </mat-card>
        }

        <!-- Draft State (in progress or complete) -->
        @if (draftService.draftStarted()) {
          <!-- Draft Complete Alert -->
          @if (draftService.draftComplete()) {
            <mat-card class="complete-card">
              <mat-card-header>
                <mat-card-title>Draft Complete!</mat-card-title>
              </mat-card-header>
              <mat-card-content>
                <p>All picks have been made. Head to the scoreboard to see standings.</p>
                <a mat-raised-button color="primary"
                   [routerLink]="['/scoreboard']"
                   [queryParams]="{ leagueId: draftService.league()?.id }">
                  View Scoreboard
                </a>
              </mat-card-content>
            </mat-card>
          }

          <div class="draft-content">
            <!-- Player list, roster, draft board will be added in next steps -->
            <p>Draft UI coming in next steps...</p>
          </div>
        }
      }
    </div>
  `,
  styles: [`
    .page-container {
      padding: 1rem;
      max-width: 1400px;
      margin: 0 auto;
    }

    .header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1.5rem;
      flex-wrap: wrap;
      gap: 1rem;
    }

    .header-left {
      display: flex;
      align-items: center;
      gap: 1rem;
      flex-wrap: wrap;
    }

    .header h1 {
      margin: 0;
      font-size: 1.5rem;
    }

    .team-name {
      color: #666;
    }

    .status-chip {
      padding: 0.25rem 0.75rem;
      border-radius: 16px;
      font-size: 0.875rem;
      font-weight: 500;
    }

    .status-chip.waiting {
      background-color: #e0e0e0;
      color: #616161;
    }

    .status-chip.in-progress {
      background-color: #c8e6c9;
      color: #2e7d32;
    }

    .status-chip.complete {
      background-color: #bbdefb;
      color: #1565c0;
    }

    .loading-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 3rem;
      gap: 1rem;
    }

    .error-message {
      background-color: #ffebee;
      color: #c62828;
      padding: 1rem;
      border-radius: 4px;
      margin-bottom: 1rem;
    }

    .waiting-card {
      max-width: 500px;
    }

    .team-count {
      font-size: 1.25rem;
      margin-bottom: 0.5rem;
    }

    .complete-card {
      margin-bottom: 1.5rem;
      background-color: #e8f5e9;
    }

    .draft-content {
      display: flex;
      gap: 1rem;
      flex-wrap: wrap;
    }
  `]
})
export class DraftPage implements OnInit, OnDestroy {
  readonly authService = inject(AuthService);
  readonly draftService = inject(DraftService);
  private readonly router = inject(Router);

  readonly statusText = computed(() => {
    if (this.draftService.draftComplete()) return 'Draft Complete';
    if (this.draftService.draftStarted()) return 'Draft In Progress';
    return 'Waiting...';
  });

  readonly statusClass = computed(() => {
    if (this.draftService.draftComplete()) return 'complete';
    if (this.draftService.draftStarted()) return 'in-progress';
    return 'waiting';
  });

  async ngOnInit(): Promise<void> {
    try {
      await this.draftService.loadInitialState();
      const league = this.draftService.league();
      if (league) {
        await this.draftService.connect(league.id);
      }
    } catch {
      // Error is already set in service
    }
  }

  ngOnDestroy(): void {
    this.draftService.disconnect();
  }

  async logout(): Promise<void> {
    await this.authService.logout();
    this.router.navigate(['/']);
  }
}
