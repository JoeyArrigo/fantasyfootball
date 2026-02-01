import { Component, ChangeDetectionStrategy, inject, OnInit, OnDestroy, computed } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { AuthService } from '../services/auth.service';
import { DraftService, Player, Defense, RosterSlot } from '../services/draft.service';
import { PlayerListComponent } from '../components/player-list.component';
import { RosterComponent } from '../components/roster.component';
import { DraftBoardComponent } from '../components/draft-board.component';
import { PositionSelectDialogComponent, PositionSelectDialogData } from '../components/position-select-dialog.component';

@Component({
  selector: 'app-draft-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatListModule,
    MatIconModule,
    MatSnackBarModule,
    MatDialogModule,
    PlayerListComponent,
    RosterComponent,
    DraftBoardComponent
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
          @if (pickInfo(); as info) {
            <span class="pick-info">{{ info }}</span>
          }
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

          <div class="draft-layout" [class.draft-complete]="draftService.draftComplete()">
            <!-- Left: Available Players (hidden when complete) -->
            @if (!draftService.draftComplete()) {
              <div class="players-panel">
                <app-player-list
                  [players]="draftService.availablePlayers()"
                  [defenses]="draftService.availableDefenses()"
                  [canPick]="draftService.isMyTurn()"
                  (draftPlayer)="onDraftPlayer($event)"
                  (draftDefense)="onDraftDefense($event)" />
              </div>
            }

            <!-- Right: Roster & Board -->
            <div class="roster-board-panel">
              <app-roster [roster]="draftService.myRoster()" />

              @if (draftService.league()?.teams; as teams) {
                <app-draft-board
                  [teams]="teams"
                  [picks]="draftService.allPicks()"
                  [currentPick]="draftService.league()?.currentPick ?? 1"
                  [currentPickerTeamId]="draftService.currentPickerTeamId()" />
              }
            </div>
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

    .pick-info {
      font-size: 0.875rem;
      color: #666;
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

    .draft-layout {
      display: grid;
      grid-template-columns: minmax(300px, 400px) 1fr;
      gap: 1rem;
    }

    .draft-layout.draft-complete {
      grid-template-columns: 1fr;
    }

    .players-panel {
      min-width: 0;
    }

    .roster-board-panel {
      display: flex;
      flex-direction: column;
      gap: 1rem;
      min-width: 0;
    }

    @media (max-width: 900px) {
      .draft-layout {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class DraftPage implements OnInit, OnDestroy {
  readonly authService = inject(AuthService);
  readonly draftService = inject(DraftService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);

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

  readonly pickInfo = computed(() => {
    if (!this.draftService.draftStarted() || this.draftService.draftComplete()) {
      return null;
    }

    if (this.draftService.isMyTurn()) {
      return "It's your turn!";
    }

    const currentPick = this.draftService.league()?.currentPick ?? 0;
    const myPicks = this.getMyPickNumbers();
    const nextPick = myPicks.find(p => p > currentPick);

    if (nextPick) {
      return `${nextPick - currentPick} picks until your turn`;
    }
    return null;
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

  async onDraftPlayer(player: Player): Promise<void> {
    const availableSlots = this.getAvailableSlotsForPlayer(player);

    if (availableSlots.length === 0) {
      this.snackBar.open('No roster slots available for this position', 'OK', { duration: 3000 });
      return;
    }

    let slotPosition: string;

    if (availableSlots.length === 1) {
      slotPosition = availableSlots[0];
    } else {
      // Show dialog to select slot
      const dialogRef = this.dialog.open(PositionSelectDialogComponent, {
        data: {
          playerName: player.name,
          playerPosition: player.position,
          availableSlots
        } as PositionSelectDialogData
      });

      const result = await dialogRef.afterClosed().toPromise();
      if (!result) return;
      slotPosition = result;
    }

    await this.draftService.makePick(player.id, slotPosition);
  }

  async onDraftDefense(defense: Defense): Promise<void> {
    const roster = this.draftService.myRoster();
    const hasDst = roster.some(s => s.position === 'DST');

    if (hasDst) {
      this.snackBar.open('You already have a defense', 'OK', { duration: 3000 });
      return;
    }

    await this.draftService.makeDefensePick(defense.id);
  }

  private getAvailableSlotsForPlayer(player: Player): string[] {
    const roster = this.draftService.myRoster();
    const filledPositions = new Set(roster.map(s => s.position));
    const slots: string[] = [];

    // Check if the player's natural position is available
    if (!filledPositions.has(player.position)) {
      slots.push(player.position);
    }

    // Check FLEX eligibility (RB, WR, TE can fill FLEX)
    if (['RB', 'WR', 'TE'].includes(player.position) && !filledPositions.has('FLEX')) {
      slots.push('FLEX');
    }

    return slots;
  }

  private getMyPickNumbers(): number[] {
    const team = this.draftService.currentTeam();
    const league = this.draftService.league();
    if (!team || !league) return [];

    const teamCount = league.teams.length;
    const picks: number[] = [];

    for (let round = 1; round <= 7; round++) {
      const isReverseRound = round % 2 === 0;
      const basePickInRound = isReverseRound
        ? (teamCount - team.draftPosition + 1)
        : team.draftPosition;
      picks.push((round - 1) * teamCount + basePickInRound);
    }

    return picks;
  }
}
