import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { CreatedResponse } from '../../core/models/created-response';
import { PageResult } from '../../core/models/paging/page-result';

export interface AccommodationLookupItem {
  id: number;
  name: string;
}

export interface AccommodationLookups {
  cities: AccommodationLookupItem[];
  accommodationTypes: (AccommodationLookupItem & { requiresRoomNumber: boolean })[];
}

export interface CreateAccommodationDraft {
  name: string;
  cityId: number;
  accommodationTypeId: number;
  roomNumber?: string | null;
  capacity: number;
  baseNightlyPrice: number;
}

export interface OwnerAccommodation extends CreateAccommodationDraft {
  id: number;
  accommodationTypeName: string;
  publicationStatus: 'Draft' | 'Published' | 'Withdrawn' | 'Archived';
}

export interface OwnerFilters {
  search: string;
  cityId: number | null;
  accommodationTypeId: number | null;
  status: OwnerAccommodation['publicationStatus'] | null;
}

@Injectable({ providedIn: 'root' })
export class OwnerAccommodationsApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/api/owner/accommodations`;

  list(page: number, pageSize: number, filters: OwnerFilters) {
    let params = new HttpParams().set('paging.page', page).set('paging.pageSize', pageSize);
    for (const [key, value] of Object.entries(filters)) {
      if (value !== null && value !== '') params = params.set(key, value);
    }
    return this.http.get<PageResult<OwnerAccommodation>>(this.url, { params });
  }

  getLookups() {
    return this.http.get<AccommodationLookups>(`${this.url}/lookups`);
  }

  createDraft(draft: CreateAccommodationDraft) {
    return this.http.post<CreatedResponse>(this.url, draft);
  }
}
