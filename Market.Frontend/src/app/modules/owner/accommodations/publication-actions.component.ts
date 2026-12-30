import { Component, DestroyRef, inject, input, output } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { OwnerAccommodation, PublicationAction } from '../../../api-services/accommodations/owner-accommodations-api.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { SharedModule } from '../../shared/shared-module';

@Component({
  selector: 'app-publication-actions',
  imports: [SharedModule],
  templateUrl: './publication-actions.component.html',
  styles: [`
    :host { display: flex; flex-wrap: wrap; align-items: center; gap: .25rem; }
    .remove:not(:disabled) { color: var(--mat-sys-error, #a32124); }
  `],
})
export class PublicationActionsComponent {
  private readonly dialogs = inject(DialogHelperService);
  private readonly destroyRef = inject(DestroyRef);
  readonly listing = input.required<OwnerAccommodation>();
  readonly disabled = input.required<boolean>();
  readonly requested = output<PublicationAction>();

  protected confirm(action: PublicationAction): void {
    if (this.disabled()) return;
    const item = this.listing();
    const labels = 'OWNER_ACCOMMODATIONS.PUBLICATION.';
    const key = action === 'remove' && item.publicationStatus === 'Withdrawn' ? 'archive' : action;
    const name = item.roomNumber ? `${item.name} · ${item.roomNumber}` : item.name;
    this.dialogs.confirm(labels + key, labels + key + 'Confirm', { name })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(result => {
        if (result?.button === DialogButton.YES && !this.disabled()) this.requested.emit(action);
      });
  }
}
