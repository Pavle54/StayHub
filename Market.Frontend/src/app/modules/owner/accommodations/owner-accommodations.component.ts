import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, FormGroupDirective, Validators } from '@angular/forms';
import { PageEvent } from '@angular/material/paginator';
import { Subscription } from 'rxjs';
import {
  AccommodationLookups,
  OwnerFilters,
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
  imports: [SharedModule, RouterLink],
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
  protected readonly lookupsError = signal('');
  protected readonly saveError = signal('');

  protected readonly statuses = ['Draft', 'Published', 'Withdrawn', 'Archived'] as const;
  protected readonly filters = new FormGroup({
    search: new FormControl('', { nonNullable: true }),
    cityId: new FormControl<number | null>(null),
    accommodationTypeId: new FormControl<number | null>(null),
    status: new FormControl<OwnerAccommodation['publicationStatus'] | null>(null),
  });
  private appliedFilters: OwnerFilters = this.filters.getRawValue();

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
    if (clear) this.filters.reset();
    const filters = this.filters.getRawValue();
    this.appliedFilters = { ...filters, search: filters.search.trim() };
    this.loadPage(1, this.page()?.pageSize ?? 10);
  }

  protected save(draftForm: FormGroupDirective): void {
    if (this.saving() || !this.lookups()?.cities.length) return;

    this.saved.set(false);
    this.saveError.set('');
    this.form.markAllAsTouched();

    const { name, cityId, accommodationTypeId, roomNumber, capacity, baseNightlyPrice } = this.form.getRawValue();
    if (this.form.invalid || cityId === null || accommodationTypeId === null ||
        capacity === null || baseNightlyPrice === null) return;

    this.saving.set(true);
    this.form.disable();
    this.api.createDraft({
      name: name.trim(), cityId, accommodationTypeId, capacity, baseNightlyPrice,
      roomNumber: this.isHotel ? roomNumber?.trim() : null,
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.form.enable();
        draftForm.resetForm();
        this.saving.set(false);
        this.saved.set(true);
        this.filterList(true);
      },
      error: (error) => {
        this.form.enable();
        this.saveError.set(applyServerErrors(this.form, error));
        this.saving.set(false);
      },
    });
  }
}
