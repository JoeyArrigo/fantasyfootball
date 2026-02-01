import { Routes } from '@angular/router';
import { IndexPage } from './pages/index.page';
import { DraftPage } from './pages/draft.page';
import { ScoreboardPage } from './pages/scoreboard.page';

export const routes: Routes = [
  { path: '', component: IndexPage },
  { path: 'draft', component: DraftPage },
  { path: 'scoreboard', component: ScoreboardPage },
  { path: '**', redirectTo: '' }
];
