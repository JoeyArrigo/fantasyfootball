import { Component, ChangeDetectionStrategy } from '@angular/core';

@Component({
  selector: 'app-scoreboard-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="page">
      <h1>Scoreboard</h1>
      <p>Scoreboard page (coming soon)</p>
    </div>
  `,
  styles: [`
    .page {
      padding: 2rem;
      text-align: center;
    }
  `]
})
export class ScoreboardPage {}
