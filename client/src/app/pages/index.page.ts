import { Component, ChangeDetectionStrategy, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-index-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="page">
      <h1>Fantasy Football</h1>
      <p>Login / Register page (coming soon)</p>
    </div>
  `,
  styles: [`
    .page {
      padding: 2rem;
      text-align: center;
    }
  `]
})
export class IndexPage implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  async ngOnInit(): Promise<void> {
    // Check if already authenticated, redirect to draft
    const isAuth = await this.authService.checkAuth();
    if (isAuth) {
      this.router.navigate(['/draft']);
    }
  }
}
