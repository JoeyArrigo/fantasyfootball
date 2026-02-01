import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { getPositionColor } from './position-badge.component';

export interface PositionSelectDialogData {
  playerName: string;
  playerPosition: string;
  availableSlots: string[];
}

@Component({
  selector: 'app-position-select-dialog',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [MatDialogModule, MatButtonModule, MatListModule],
  template: `
    <h2 mat-dialog-title>Select Roster Slot</h2>
    <mat-dialog-content>
      <p>Drafting: <strong>{{ data.playerName }}</strong></p>
      <mat-selection-list [multiple]="false" (selectionChange)="onSelect($event.options[0]?.value)">
        @for (slot of data.availableSlots; track slot) {
          <mat-list-option [value]="slot">
            <span [style.color]="getColor(slot)">{{ slot }}</span>
          </mat-list-option>
        }
      </mat-selection-list>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancel</button>
    </mat-dialog-actions>
  `
})
export class PositionSelectDialogComponent {
  readonly data = inject<PositionSelectDialogData>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<PositionSelectDialogComponent>);

  getColor(position: string): string {
    return getPositionColor(position);
  }

  onSelect(slot: string | undefined): void {
    if (slot) {
      this.dialogRef.close(slot);
    }
  }
}
