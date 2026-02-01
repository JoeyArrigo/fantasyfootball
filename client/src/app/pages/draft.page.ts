import { Component, ChangeDetectionStrategy } from '@angular/core';

@Component({
  selector: 'app-draft-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="page">
      <h1>Draft Room</h1>
      <p>Draft page (coming soon)</p>
    </div>
  `,
  styles: [`
    .page {
      padding: 2rem;
      text-align: center;
    }
  `]
})
export class DraftPage {}
