import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, FormGroupDirective, Validators } from '@angular/forms';
import { PageEvent } from '@angular/material/paginator';
import { forkJoin, map, Observable, Subscription } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { PublicationActionsComponent } from './publication-actions.component';
import { buildDetailsForm, readDetails } from './accommodation-details-form';
import {
  AccommodationLookups,
  AmenityItem,
  decisions,
  OwnerFilters,
  PublicationAction,
  ruleKinds,
  OwnerAccommodation,
  OwnerAccommodationsApiService,
} from '../../../api-services/accommodations/owner-accommodations-api.service';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { AppValidators } from '../../../core/forms/validators';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { PageResult } from '../../../core/models/paging/page-result';
import { SharedModule } from '../../shared/shared-module';

@Component({
  selector: 'app-owner-accommodations',
  imports: [SharedModule, RouterLink, PublicationActionsComponent],
  templateUrl: './owner-accommodations.component.html',
  styleUrl: './owner-accommodations.component.scss',
})
export class OwnerAccommodationsComponent implements OnInit {
  private readonly api = inject(OwnerAccommodationsApiService);
  private readonly destroyRef = inject(DestroyRef);
  private listRequest?: Subscription;

  protected readonly lookups = signal<AccommodationLookups | null>(null);
  protected readonly cityNames = computed(() =>
    new Map(this.lookups()?.cities.map(city => [city.id, city.name] as const)));
  protected readonly page = signal<PageResult<OwnerAccommodation> | null>(null);
  protected readonly listLoading = signal(false);
  protected readonly lookupsLoading = signal(false);
  protected readonly saving = signal(false);
  protected readonly saved = signal(false);
  protected readonly listError = signal('');
  protected readonly changingId = signal<number | null>(null);
  protected readonly actionMessage = signal('');
  protected readonly actionsDisabled = computed(() =>
    this.saving() || this.loadingDetails() || !!this.editor() || this.listLoading() || this.changingId() !== null);
  protected readonly lookupsError = signal('');
  protected readonly saveError = signal('');

  private readonly translate = inject(TranslateService);
  protected readonly statuses = ['Draft', 'Published', 'Withdrawn', 'Archived'] as const;
  protected readonly ruleKinds = ruleKinds;
  protected readonly decisions = decisions;
  protected readonly filters = new FormGroup({
    search: new FormControl('', { nonNullable: true }),
    cityId: new FormControl<number | null>(null),
    accommodationTypeId: new FormControl<number | null>(null),
    status: new FormControl<OwnerAccommodation['publicationStatus'] | null>(null),
  });
  private appliedFilters: OwnerFilters = this.filters.getRawValue();
  protected readonly loadingDetails = signal(false);
  protected readonly edited = signal(false);
  protected readonly editor = signal<{
    id: number;
    catalog: AmenityItem[];
    details: ReturnType<typeof buildDetailsForm>;
  } | null>(null);

  protected readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(160)],
    }),
    cityId: new FormControl<number | null>(null, Validators.required),
    accommodationTypeId: new FormControl<number | null>(null, Validators.required),
    roomNumber: new FormControl<string | null>(null, Validators.maxLength(20)),
    capacity: new FormControl<number | null>(null, [
      Validators.required, Validators.min(1), Validators.max(2147483647), AppValidators.integer,
    ]),
    baseNightlyPrice: new FormControl<number | null>(null, [
      Validators.required, Validators.min(0.01), AppValidators.maxDecimals(2),
    ]),
  });

  protected get isHotel(): boolean {
    const typeId = this.form.controls.accommodationTypeId.value;
    return this.lookups()?.accommodationTypes.some(t => t.id === typeId && t.requiresRoomNumber) ?? false;
  }

  ngOnInit(): void {
    this.form.controls.accommodationTypeId.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        const room = this.form.controls.roomNumber;
        if (this.isHotel) {
          room.setValidators([Validators.required, Validators.pattern(/\S/), Validators.maxLength(20)]);
        } else {
          room.clearValidators();
          room.reset();
        }
        room.updateValueAndValidity();
      });
    this.loadLookups();
    this.loadPage(1, 10);
  }

  protected loadLookups(): void {
    this.lookupsError.set('');
    this.lookupsLoading.set(true);
    this.api.getLookups().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (data) => {
        this.lookups.set(data);
        this.lookupsLoading.set(false);
      },
      error: (error) => {
        this.lookupsError.set(getErrorMessage(error));
        this.lookupsLoading.set(false);
      },
    });
  }

  protected loadPage(page: number, pageSize: number): void {
    this.listRequest?.unsubscribe();
    this.listError.set('');
    this.listLoading.set(true);
    this.listRequest = this.api.list(page, pageSize, this.appliedFilters).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (data) => {
        if (data.totalPages && data.currentPage > data.totalPages) {
          this.loadPage(data.totalPages, data.pageSize);
          return;
        }
        this.page.set(data);
        this.listLoading.set(false);
      },
      error: (error) => {
        this.listError.set(getErrorMessage(error));
        this.listLoading.set(false);
      },
    });
  }

  protected changePage(event: PageEvent): void {
    this.loadPage(event.pageIndex + 1, event.pageSize);
  }

  protected hasFilters(): boolean {
    return Object.values(this.appliedFilters).some(value => value !== null && value !== '');
  }

  protected filterList(clear = false): void {
    if (this.changingId() !== null) return;
    this.actionMessage.set('');
    if (clear) this.filters.reset();
    const filters = this.filters.getRawValue();
    this.appliedFilters = { ...filters, search: filters.search.trim() };
    this.loadPage(1, this.page()?.pageSize ?? 10);
  }

  protected changePublication(item: OwnerAccommodation, action: PublicationAction): void {
    if (this.actionsDisabled()) return;

    const request: Observable<string> = action === 'remove'
      ? this.api.remove(item.id).pipe(map(result => result.archived ? 'archived' : 'deleted'))
      : this.api.changePublication(item.id, action).pipe(map(() => action === 'publish' ? 'published' : 'withdrawn'));

    this.changingId.set(item.id);
    this.actionMessage.set('');
    this.saved.set(false);
    this.listError.set('');
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.changingId.set(null);
        this.actionMessage.set(this.translate.instant('OWNER_ACCOMMODATIONS.PUBLICATION.' + result, { name: item.name }));
        this.loadPage(this.page()?.currentPage ?? 1, this.page()?.pageSize ?? 10);
      },
      error: error => {
        this.changingId.set(null);
        this.listError.set(getErrorMessage(error));
      },
    });
  }

  protected edit(id: number): void {
    if (this.actionsDisabled()) return;
    if (this.form.dirty && !window.confirm(this.translate.instant('OWNER_ACCOMMODATIONS.DISCARD'))) return;

    this.loadingDetails.set(true);
    this.saved.set(false);
    this.listError.set('');
    this.form.disable();
    forkJoin({
      data: this.api.getDetails(id),
      catalog: this.api.getCatalog(),
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: ({data, catalog}) => {
        this.saveError.set('');
        this.editor.set({ id, catalog: catalog.amenities, details: buildDetailsForm(data, catalog.amenities) });
        this.form.enable();
        this.form.reset(data);
        this.loadingDetails.set(false);
        document.getElementById('create-draft-title')?.focus();
      },
      error: error => {
        this.form.enable();
        this.loadingDetails.set(false);
        this.listError.set(getErrorMessage(error));
      },
    });
  }

  protected cancelEdit(draftForm: FormGroupDirective): void {
    this.editor.set(null);
    this.saveError.set('');
    draftForm.resetForm();
  }

  protected save(draftForm: FormGroupDirective): void {
    if (this.changingId() !== null || this.saving() || this.loadingDetails() || !this.lookups()?.cities.length) return;

    this.saved.set(false);
    this.saveError.set('');
    const edit = this.editor();
    this.form.markAllAsTouched();
    edit?.details.markAllAsTouched();

    const { name, cityId, accommodationTypeId, roomNumber, capacity, baseNightlyPrice } = this.form.getRawValue();
    if (this.form.invalid || edit?.details.invalid || cityId === null || accommodationTypeId === null ||
        capacity === null || baseNightlyPrice === null) return;

    const draft = {
      name: name.trim(), cityId, accommodationTypeId, capacity, baseNightlyPrice,
      roomNumber: this.isHotel ? roomNumber?.trim() : null,
    };
    const saveRequest = edit
      ? this.api.update(edit.id, { ...draft, ...readDetails(edit.details, edit.catalog) })
      : this.api.createDraft(draft).pipe(map(() => undefined));
    this.actionMessage.set('');
    this.saving.set(true);
    this.form.disable();
    edit?.details.disable();
    saveRequest.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.form.enable();
        this.edited.set(!!edit);
        this.editor.set(null);
        draftForm.resetForm();
        this.saving.set(false);
        this.saved.set(true);
        if (edit) this.loadPage(this.page()?.currentPage ?? 1, this.page()?.pageSize ?? 10);
        else this.filterList(true);
      },
      error: (error) => {
        this.form.enable();
        edit?.details.enable();
        const message = applyServerErrors(this.form, error);
        if (edit) applyServerErrors(edit.details, error);
        this.saveError.set(message);
        this.saving.set(false);
      },
    });
  }
}
