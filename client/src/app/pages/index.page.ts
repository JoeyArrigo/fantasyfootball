import { Component, ChangeDetectionStrategy, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatTabsModule } from '@angular/material/tabs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-index-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatTabsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatProgressSpinnerModule
  ],
  template: `
    <div class="page-container">
      <mat-card class="auth-card">
        <mat-card-header>
          <mat-card-title>Fantasy Football Draft</mat-card-title>
          <mat-card-subtitle>NFL Conference Championship Weekend</mat-card-subtitle>
        </mat-card-header>

        <mat-card-content>
          @if (authService.error(); as error) {
            <div class="error-message">{{ error }}</div>
          }

          <mat-tab-group>
            <mat-tab label="Register">
              <form [formGroup]="registerForm" (ngSubmit)="onRegister()" class="auth-form">
                <mat-form-field appearance="outline">
                  <mat-label>Team Name</mat-label>
                  <input matInput formControlName="teamName" placeholder="Enter your team name" maxlength="50">
                  @if (registerForm.get('teamName')?.hasError('required') && registerForm.get('teamName')?.touched) {
                    <mat-error>Team name is required</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Password</mat-label>
                  <input matInput type="password" formControlName="password" placeholder="Choose a password">
                  @if (registerForm.get('password')?.hasError('required') && registerForm.get('password')?.touched) {
                    <mat-error>Password is required</mat-error>
                  }
                  @if (registerForm.get('password')?.hasError('minlength') && registerForm.get('password')?.touched) {
                    <mat-error>Password must be at least 4 characters</mat-error>
                  }
                </mat-form-field>

                <button mat-raised-button color="primary" type="submit"
                        [disabled]="registerForm.invalid || authService.isLoading()">
                  @if (authService.isLoading()) {
                    <mat-spinner diameter="20"></mat-spinner>
                  } @else {
                    Create Team & Join Draft
                  }
                </button>
              </form>
            </mat-tab>

            <mat-tab label="Login">
              <form [formGroup]="loginForm" (ngSubmit)="onLogin()" class="auth-form">
                <mat-form-field appearance="outline">
                  <mat-label>Team Name</mat-label>
                  <input matInput formControlName="teamName">
                  @if (loginForm.get('teamName')?.hasError('required') && loginForm.get('teamName')?.touched) {
                    <mat-error>Team name is required</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Password</mat-label>
                  <input matInput type="password" formControlName="password">
                  @if (loginForm.get('password')?.hasError('required') && loginForm.get('password')?.touched) {
                    <mat-error>Password is required</mat-error>
                  }
                </mat-form-field>

                <button mat-raised-button color="accent" type="submit"
                        [disabled]="loginForm.invalid || authService.isLoading()">
                  @if (authService.isLoading()) {
                    <mat-spinner diameter="20"></mat-spinner>
                  } @else {
                    Login
                  }
                </button>
              </form>
            </mat-tab>
          </mat-tab-group>

          <div class="info-footer">
            <p>4-team snake draft | 7 roster spots</p>
            <p>QB, RB, WR, TE, FLEX, K, DST</p>
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 100vh;
      padding: 1rem;
      box-sizing: border-box;
    }

    .auth-card {
      max-width: 400px;
      width: 100%;
    }

    .auth-form {
      display: flex;
      flex-direction: column;
      gap: 1rem;
      padding-top: 1rem;
    }

    .auth-form mat-form-field {
      width: 100%;
    }

    .auth-form button {
      height: 48px;
    }

    .auth-form mat-spinner {
      margin: 0 auto;
    }

    .error-message {
      background-color: #ffebee;
      color: #c62828;
      padding: 0.75rem 1rem;
      border-radius: 4px;
      margin-bottom: 1rem;
    }

    .info-footer {
      text-align: center;
      margin-top: 1.5rem;
      padding-top: 1rem;
      border-top: 1px solid #e0e0e0;
      color: #666;
      font-size: 0.875rem;
    }

    .info-footer p {
      margin: 0.25rem 0;
    }
  `]
})
export class IndexPage implements OnInit {
  readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  readonly registerForm = this.fb.nonNullable.group({
    teamName: ['', Validators.required],
    password: ['', [Validators.required, Validators.minLength(4)]]
  });

  readonly loginForm = this.fb.nonNullable.group({
    teamName: ['', Validators.required],
    password: ['', Validators.required]
  });

  async ngOnInit(): Promise<void> {
    const isAuth = await this.authService.checkAuth();
    if (isAuth) {
      this.router.navigate(['/draft']);
    }
  }

  async onRegister(): Promise<void> {
    if (this.registerForm.invalid) return;

    const { teamName, password } = this.registerForm.getRawValue();
    const success = await this.authService.register(teamName, password);
    if (success) {
      this.router.navigate(['/draft']);
    }
  }

  async onLogin(): Promise<void> {
    if (this.loginForm.invalid) return;

    const { teamName, password } = this.loginForm.getRawValue();
    const success = await this.authService.login(teamName, password);
    if (success) {
      this.router.navigate(['/draft']);
    }
  }
}
