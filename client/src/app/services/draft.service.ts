import { Injectable, signal, computed, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as signalR from '@microsoft/signalr';
import { firstValueFrom } from 'rxjs';

export interface TeamInfo {
  id: string;
  userName: string;
  draftPosition: number;
}

export interface Player {
  id: number;
  name: string;
  position: string;
  nflTeam: string;
  projectedPoints: number;
}

export interface Defense {
  id: number;
  nflTeam: string;
  projectedPoints: number;
}

export interface DraftPick {
  pickNumber: number;
  teamId: string;
  slotPosition: string;
  playerName: string | null;
  playerPosition: string | null;
  defenseTeam: string | null;
}

export interface RosterSlot {
  position: string;
  playerName: string | null;
  playerPosition: string | null;
  pickNumber: number;
}

export interface LeagueState {
  id: number;
  draftStarted: boolean;
  draftComplete: boolean;
  currentPick: number;
  draftOrder: string | null;
  teams: TeamInfo[];
}

export interface CurrentTeam {
  id: string;
  userName: string;
  draftPosition: number;
}

interface DraftStateResponse {
  currentTeam: CurrentTeam;
  league: LeagueState;
  availablePlayers: Player[];
  availableDefenses: Defense[];
  allPicks: DraftPick[];
  myRoster: RosterSlot[];
  currentPickerTeamId: string | null;
}

@Injectable({ providedIn: 'root' })
export class DraftService {
  private readonly http = inject(HttpClient);
  private hubConnection: signalR.HubConnection | null = null;

  // State signals
  private readonly _currentTeam = signal<CurrentTeam | null>(null);
  private readonly _league = signal<LeagueState | null>(null);
  private readonly _availablePlayers = signal<Player[]>([]);
  private readonly _availableDefenses = signal<Defense[]>([]);
  private readonly _allPicks = signal<DraftPick[]>([]);
  private readonly _myRoster = signal<RosterSlot[]>([]);
  private readonly _currentPickerTeamId = signal<string | null>(null);
  private readonly _error = signal<string | null>(null);
  private readonly _isConnected = signal(false);
  private readonly _isLoading = signal(false);

  // Public readonly signals
  readonly currentTeam = this._currentTeam.asReadonly();
  readonly league = this._league.asReadonly();
  readonly availablePlayers = this._availablePlayers.asReadonly();
  readonly availableDefenses = this._availableDefenses.asReadonly();
  readonly allPicks = this._allPicks.asReadonly();
  readonly myRoster = this._myRoster.asReadonly();
  readonly currentPickerTeamId = this._currentPickerTeamId.asReadonly();
  readonly error = this._error.asReadonly();
  readonly isConnected = this._isConnected.asReadonly();
  readonly isLoading = this._isLoading.asReadonly();

  // Computed signals
  readonly isMyTurn = computed(() => {
    const team = this._currentTeam();
    const picker = this._currentPickerTeamId();
    return team !== null && picker !== null && team.id === picker;
  });

  readonly draftStarted = computed(() => this._league()?.draftStarted ?? false);
  readonly draftComplete = computed(() => this._league()?.draftComplete ?? false);
  readonly teamCount = computed(() => this._league()?.teams.length ?? 0);

  async loadInitialState(): Promise<void> {
    this._isLoading.set(true);
    this._error.set(null);

    try {
      const response = await firstValueFrom(
        this.http.get<DraftStateResponse>('/api/draft/state')
      );

      this._currentTeam.set(response.currentTeam);
      this._league.set(response.league);
      this._availablePlayers.set(response.availablePlayers);
      this._availableDefenses.set(response.availableDefenses);
      this._allPicks.set(response.allPicks);
      this._myRoster.set(response.myRoster);
      this._currentPickerTeamId.set(response.currentPickerTeamId);
    } catch (err) {
      this._error.set('Failed to load draft state');
      throw err;
    } finally {
      this._isLoading.set(false);
    }
  }

  async connect(leagueId: number): Promise<void> {
    if (this.hubConnection) {
      return;
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('/drafthub')
      .withAutomaticReconnect()
      .build();

    this.setupEventHandlers();

    try {
      await this.hubConnection.start();
      this._isConnected.set(true);
      await this.hubConnection.invoke('JoinDraftRoom', leagueId);
    } catch (err) {
      this._error.set('Failed to connect to draft room');
      throw err;
    }
  }

  private setupEventHandlers(): void {
    if (!this.hubConnection) return;

    this.hubConnection.on('TeamJoined', (data: { teamCount: number; teams: TeamInfo[] }) => {
      this._league.update(league => league ? { ...league, teams: data.teams } : null);
    });

    this.hubConnection.on('DraftStarted', (data: {
      draftOrder: string;
      currentPick: number;
      currentPickerTeamId: string;
      teams: TeamInfo[];
    }) => {
      this._league.update(league => league ? {
        ...league,
        draftStarted: true,
        draftOrder: data.draftOrder,
        currentPick: data.currentPick,
        teams: data.teams
      } : null);
      this._currentPickerTeamId.set(data.currentPickerTeamId);
    });

    this.hubConnection.on('PlayerPicked', (data: {
      teamId: string;
      player: { id: number; name: string; position: string; nflTeam: string };
      slotPosition: string;
      pickNumber: number;
      nextPick: number;
      nextPickerTeamId: string | null;
      draftComplete: boolean;
    }) => {
      // Add to all picks
      this._allPicks.update(picks => [...picks, {
        pickNumber: data.pickNumber,
        teamId: data.teamId,
        slotPosition: data.slotPosition,
        playerName: data.player.name,
        playerPosition: data.player.position.toString(),
        defenseTeam: null
      }]);

      // Remove from available players
      this._availablePlayers.update(players =>
        players.filter(p => p.id !== data.player.id)
      );

      // If it's my pick, add to my roster
      const currentTeam = this._currentTeam();
      if (currentTeam && data.teamId === currentTeam.id) {
        this._myRoster.update(roster => [...roster, {
          position: data.slotPosition,
          playerName: data.player.name,
          playerPosition: data.player.position.toString(),
          pickNumber: data.pickNumber
        }]);
      }

      // Update league state
      this._league.update(league => league ? {
        ...league,
        currentPick: data.nextPick,
        draftComplete: data.draftComplete
      } : null);
      this._currentPickerTeamId.set(data.nextPickerTeamId);
    });

    this.hubConnection.on('DefensePicked', (data: {
      teamId: string;
      defense: { id: number; nflTeam: string };
      pickNumber: number;
      nextPick: number;
      nextPickerTeamId: string | null;
      draftComplete: boolean;
    }) => {
      // Add to all picks
      this._allPicks.update(picks => [...picks, {
        pickNumber: data.pickNumber,
        teamId: data.teamId,
        slotPosition: 'DST',
        playerName: null,
        playerPosition: null,
        defenseTeam: data.defense.nflTeam.toString()
      }]);

      // Remove from available defenses
      this._availableDefenses.update(defenses =>
        defenses.filter(d => d.id !== data.defense.id)
      );

      // If it's my pick, add to my roster
      const currentTeam = this._currentTeam();
      if (currentTeam && data.teamId === currentTeam.id) {
        this._myRoster.update(roster => [...roster, {
          position: 'DST',
          playerName: `${data.defense.nflTeam} DEF`,
          playerPosition: 'DST',
          pickNumber: data.pickNumber
        }]);
      }

      // Update league state
      this._league.update(league => league ? {
        ...league,
        currentPick: data.nextPick,
        draftComplete: data.draftComplete
      } : null);
      this._currentPickerTeamId.set(data.nextPickerTeamId);
    });

    this.hubConnection.on('PickError', (errorMessage: string) => {
      this._error.set(errorMessage);
    });

    this.hubConnection.onclose(() => {
      this._isConnected.set(false);
    });

    this.hubConnection.onreconnected(() => {
      this._isConnected.set(true);
    });
  }

  async makePick(playerId: number, slotPosition: string): Promise<void> {
    const league = this._league();
    if (!this.hubConnection || !league) return;

    this._error.set(null);
    await this.hubConnection.invoke('MakePick', league.id, playerId, slotPosition);
  }

  async makeDefensePick(defenseId: number): Promise<void> {
    const league = this._league();
    if (!this.hubConnection || !league) return;

    this._error.set(null);
    await this.hubConnection.invoke('MakeDefensePick', league.id, defenseId);
  }

  clearError(): void {
    this._error.set(null);
  }

  async disconnect(): Promise<void> {
    if (this.hubConnection) {
      await this.hubConnection.stop();
      this.hubConnection = null;
      this._isConnected.set(false);
    }
  }
}
