import { Injectable, signal, computed, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface Team {
  teamId: string;
  teamName: string;
  leagueId: number | null;
  draftPosition: number;
}

interface AuthResponse {
  teamId: string;
  teamName: string;
  leagueId: number | null;
  draftPosition: number;
}

interface ErrorResponse {
  error: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);

  private readonly _currentTeam = signal<Team | null>(null);
  private readonly _isLoading = signal(false);
  private readonly _error = signal<string | null>(null);

  readonly currentTeam = this._currentTeam.asReadonly();
  readonly isLoading = this._isLoading.asReadonly();
  readonly error = this._error.asReadonly();
  readonly isAuthenticated = computed(() => this._currentTeam() !== null);

  async checkAuth(): Promise<boolean> {
    this._isLoading.set(true);
    this._error.set(null);

    try {
      const response = await firstValueFrom(
        this.http.get<AuthResponse>('/api/auth/me')
      );
      this._currentTeam.set({
        teamId: response.teamId,
        teamName: response.teamName,
        leagueId: response.leagueId,
        draftPosition: response.draftPosition
      });
      return true;
    } catch {
      this._currentTeam.set(null);
      return false;
    } finally {
      this._isLoading.set(false);
    }
  }

  async login(teamName: string, password: string): Promise<boolean> {
    this._isLoading.set(true);
    this._error.set(null);

    try {
      const response = await firstValueFrom(
        this.http.post<AuthResponse>('/api/auth/login', { teamName, password })
      );
      this._currentTeam.set({
        teamId: response.teamId,
        teamName: response.teamName,
        leagueId: response.leagueId,
        draftPosition: response.draftPosition
      });
      return true;
    } catch (err: unknown) {
      const errorResponse = err as { error?: ErrorResponse };
      this._error.set(errorResponse.error?.error ?? 'Login failed');
      return false;
    } finally {
      this._isLoading.set(false);
    }
  }

  async register(teamName: string, password: string): Promise<boolean> {
    this._isLoading.set(true);
    this._error.set(null);

    try {
      const response = await firstValueFrom(
        this.http.post<AuthResponse>('/api/auth/register', { teamName, password })
      );
      this._currentTeam.set({
        teamId: response.teamId,
        teamName: response.teamName,
        leagueId: response.leagueId,
        draftPosition: response.draftPosition
      });
      return true;
    } catch (err: unknown) {
      const errorResponse = err as { error?: ErrorResponse };
      this._error.set(errorResponse.error?.error ?? 'Registration failed');
      return false;
    } finally {
      this._isLoading.set(false);
    }
  }

  async logout(): Promise<void> {
    this._isLoading.set(true);

    try {
      await firstValueFrom(this.http.post('/api/auth/logout', {}));
    } finally {
      this._currentTeam.set(null);
      this._error.set(null);
      this._isLoading.set(false);
    }
  }

  clearError(): void {
    this._error.set(null);
  }
}
