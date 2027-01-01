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

export type PublicationAction = 'publish' | 'withdraw' | 'remove';

export interface RemoveAccommodationResponse {
  archived: boolean;
}

export interface OwnerFilters {
  search: string;
  cityId: number | null;
  accommodationTypeId: number | null;
  status: OwnerAccommodation['publicationStatus'] | null;
}

export interface AmenityItem extends AccommodationLookupItem {
  categoryId: number;
  categoryName: string;
}

export const ruleKinds = ['Smoking', 'Pets', 'Parties', 'QuietHours', 'Children'] as const;
export const decisions = ['Allowed', 'NotAllowed', 'OnRequest'] as const;

export interface AccommodationDetails {
  description: string | null;
  street: string | null;
  streetNumber: string | null;
  postalCode: string | null;
  arrivalInstructions: string | null;
  amenities: { amenityId: number; quantity: number | null; guestNote: string | null }[];
  houseRules: {
    ruleKind: typeof ruleKinds[number];
    decision: typeof decisions[number];
    guestNote: string | null;
  }[];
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

  changePublication(id: number, action: 'publish' | 'withdraw') {
    return this.http.post<void>(`${this.url}/${id}/${action}`, null);
  }

  remove(id: number) {
    return this.http.delete<RemoveAccommodationResponse>(`${this.url}/${id}`);
  }

  getDetails(id: number) {
    return this.http.get<OwnerAccommodation & AccommodationDetails>(`${this.url}/${id}`);
  }

  getCatalog() {
    return this.http.get<{ amenities: AmenityItem[] }>(`${environment.apiUrl}/api/accommodations/catalog`);
  }

  update(id: number, data: CreateAccommodationDraft & AccommodationDetails) {
    return this.http.put<void>(`${this.url}/${id}`, data);
  }

  getLookups() {
    return this.http.get<AccommodationLookups>(`${this.url}/lookups`);
  }

  createDraft(draft: CreateAccommodationDraft) {
    return this.http.post<CreatedResponse>(this.url, draft);
  }
}
