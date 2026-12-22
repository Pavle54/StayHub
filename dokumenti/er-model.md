# StayHub — početni model baze

Issue #1 povezuje vlasnika, smještaj, adresu i osnovne vrste smještaja.

```mermaid
erDiagram
    USERS ||--o{ ACCOMMODATIONS : "vlasnik"
    ACCOMMODATION_TYPES ||--o{ ACCOMMODATIONS : "vrsta"
    ACCOMMODATIONS ||--|| ACCOMMODATION_ADDRESSES : "adresa oglasa"
```

| Veza | Strani ključ |
|---|---|
| Smještaj → vlasnik | `Accommodations.OwnerId → Users.Id` |
| Smještaj → vrsta | `Accommodations.AccommodationTypeId → AccommodationTypes.Id` |
| Adresa → smještaj | `AccommodationAddresses.AccommodationId → Accommodations.Id`, jedinstven |

Smještaj i adresa nastaju u jednom upisu. Za nacrt su dovoljni naziv, grad, vrsta, kapacitet i osnovna cijena po noći u KM. Identitet vlasnika dolazi iz prijavljenog naloga. Novi oglas ima status `Draft`.

Adresa ima `CityId` kao identifikator iz šifarnika gradova koji Tarik radi u #4. Vlasnički dio čita i provjerava taj identifikator preko ugovora `IAccommodationCityCatalog`. Nakon spajanja #4 treba povezati vlasničku formu na gotov šifarnik i dodati strani ključ na tabeli `AccommodationAddresses`. Dogovor za #2 je čitanje grada preko `Accommodation.Address.CityId` i prikazivanje smještaja sa statusom `Published`. Potpuna adresa dolazi kroz uređivanje smještaja u #5.
