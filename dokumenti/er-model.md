# StayHub — početni model baze

Issue #1 povezuje vlasnika, smještaj, adresu i osnovne vrste smještaja.

```mermaid
erDiagram
    USERS ||--o{ ACCOMMODATIONS : "vlasnik"
    ACCOMMODATION_TYPES ||--o{ ACCOMMODATIONS : "vrsta"
    ACCOMMODATIONS ||--|| ACCOMMODATION_ADDRESSES : "adresa oglasa"
    CITIES ||--o{ ACCOMMODATION_ADDRESSES : "grad"
```

| Veza | Strani ključ |
|---|---|
| Smještaj → vlasnik | `Accommodations.OwnerId → Users.Id` |
| Smještaj → vrsta | `Accommodations.AccommodationTypeId → AccommodationTypes.Id` |
| Adresa → smještaj | `AccommodationAddresses.AccommodationId → Accommodations.Id`, jedinstven |
| Adresa → grad | `AccommodationAddresses.CityId → Cities.Id` |

Smještaj i adresa nastaju u jednom upisu. Za nacrt su dovoljni naziv, grad, vrsta, kapacitet i osnovna cijena po noći u KM. Identitet vlasnika dolazi iz prijavljenog naloga. Novi oglas ima status `Draft`.

`AccommodationAddresses.CityId` je strani ključ prema `Cities.Id`. Vlasnički obrazac učitava gradove iz šifarnika iz #4, a backend pri spremanju provjerava da je odabrani grad dostupan. Za #2 grad se čita preko `Accommodation.Address.CityId`, a javna pretraga prikazuje smještaje sa statusom `Published`. Potpuna adresa dolazi kroz uređivanje smještaja u #5.
