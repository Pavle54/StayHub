import { FormArray, FormControl, FormGroup, Validators } from '@angular/forms';
import {
  AccommodationDetails, AmenityItem, ruleKinds, decisions,
} from '../../../api-services/accommodations/owner-accommodations-api.service';
import { AppValidators } from '../../../core/forms/validators';

function requiredText(value: string | null, limit: number) {
  return new FormControl(value ?? '', {
    nonNullable: true,
    validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(limit)],
  });
}

function noteField(value?: string | null) {
  return new FormControl(value ?? '', { nonNullable: true, validators: Validators.maxLength(300) });
}

export function buildDetailsForm(data: AccommodationDetails, catalog: AmenityItem[]) {
  const amenities = catalog.map(item => {
    const saved = data.amenities.find(x => x.amenityId === item.id);
    return new FormGroup({
      selected: new FormControl(!!saved, { nonNullable: true }),
      quantity: new FormControl<number | null>(saved?.quantity ?? null, [
        AppValidators.integer, Validators.min(1), Validators.max(2147483647),
      ]),
      guestNote: noteField(saved?.guestNote),
    });
  });

  const rules = ruleKinds.map(kind => {
    const saved = data.houseRules.find(rule => rule.ruleKind === kind);
    return new FormGroup({
      decision: new FormControl<typeof decisions[number] | null>(saved?.decision ?? null),
      guestNote: noteField(saved?.guestNote),
    });
  });

  return new FormGroup({
    description: requiredText(data.description, 4000),
    street: requiredText(data.street, 160),
    streetNumber: requiredText(data.streetNumber, 20),
    postalCode: new FormControl(data.postalCode, Validators.maxLength(16)),
    arrivalInstructions: new FormControl(data.arrivalInstructions, Validators.maxLength(1000)),
    amenities: new FormArray(amenities),
    houseRules: new FormArray(rules),
  });
}

export function readDetails(form: ReturnType<typeof buildDetailsForm>, catalog: AmenityItem[]): AccommodationDetails {
  const { amenities, houseRules, ...fields } = form.getRawValue();
  return {
    ...fields,
    amenities: amenities.flatMap((entry, i) => entry.selected
      ? [{ amenityId: catalog[i].id, quantity: entry.quantity, guestNote: entry.guestNote }]
      : []),
    houseRules: houseRules.flatMap((entry, i) => entry.decision
      ? [{ ruleKind: ruleKinds[i], decision: entry.decision, guestNote: entry.guestNote }]
      : []),
  };
}
