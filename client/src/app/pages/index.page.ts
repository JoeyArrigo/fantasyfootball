import { Component, ChangeDetectionStrategy } from '@angular/core';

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
export class IndexPage {}
