import { Injectable, signal, inject } from '@angular/core';
import * as signalR from '@microsoft/signalr';

export interface RosterSlotScore {
  slotId: number;
  position: string;
  playerName: string;
  nflTeam: string | null;
  score: number;
  projectedPoints: number;
}

export interface TeamStanding {
  teamId: string;
  teamName: string;
  totalScore: number;
  totalProjectedPoints: number;
  roster: RosterSlotScore[];
}

@Injectable({ providedIn: 'root' })
export class ScoreboardService {
  private hubConnection: signalR.HubConnection | null = null;

  private readonly _standings = signal<TeamStanding[]>([]);
  private readonly _isConnected = signal(false);
  private readonly _isLoading = signal(false);
  private readonly _error = signal<string | null>(null);

  readonly standings = this._standings.asReadonly();
  readonly isConnected = this._isConnected.asReadonly();
  readonly isLoading = this._isLoading.asReadonly();
  readonly error = this._error.asReadonly();

  async connect(leagueId: number): Promise<void> {
    if (this.hubConnection) {
      return;
    }

    this._isLoading.set(true);
    this._error.set(null);

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('/scoreboardhub')
      .withAutomaticReconnect()
      .build();

    this.setupEventHandlers();

    try {
      await this.hubConnection.start();
      this._isConnected.set(true);
      await this.hubConnection.invoke('JoinScoreboard', leagueId);
    } catch (err) {
      this._error.set('Failed to connect to scoreboard');
      throw err;
    } finally {
      this._isLoading.set(false);
    }
  }

  private setupEventHandlers(): void {
    if (!this.hubConnection) return;

    this.hubConnection.on('ScoreUpdate', (standings: TeamStanding[]) => {
      this._standings.set(standings);
    });

    this.hubConnection.onclose(() => {
      this._isConnected.set(false);
    });

    this.hubConnection.onreconnected(() => {
      this._isConnected.set(true);
    });
  }

  async requestUpdate(leagueId: number): Promise<void> {
    if (!this.hubConnection) return;
    await this.hubConnection.invoke('RequestUpdate', leagueId);
  }

  async disconnect(): Promise<void> {
    if (this.hubConnection) {
      await this.hubConnection.stop();
      this.hubConnection = null;
      this._isConnected.set(false);
      this._standings.set([]);
    }
  }
}
