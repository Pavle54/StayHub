# StayHub — smještaj i šifarnici (#1, #3, #4)

Dijagram prikazuje podatke vlasničkog oglasa i šifarnike za unos. Za korisnike i gradove prikazani su samo ključevi koje koristi oglas.

```mermaid
erDiagram
    USERS ||--o{ ACCOMMODATIONS : "vlasnik"
    ACCOMMODATION_TYPES ||--o{ ACCOMMODATIONS : "vrsta"
    ACCOMMODATIONS ||--|| ACCOMMODATION_ADDRESSES : "adresa oglasa"
    CITIES ||--o{ ACCOMMODATION_ADDRESSES : "grad"
    AMENITY_CATEGORIES ||--o{ AMENITIES : "kategorija"

    USERS {
        int Id PK
    }
    ACCOMMODATION_TYPES {
        int Id PK
        string Name
    }
    ACCOMMODATIONS {
        int Id PK
        int OwnerId FK
        int AccommodationTypeId FK
        string Name
        string RoomNumber "samo za hotel"
        int Capacity
        decimal BaseNightlyPrice
        int PublicationStatus
    }
    ACCOMMODATION_ADDRESSES {
        int Id PK
        int AccommodationId FK, UK
        int CityId FK
    }
    CITIES {
        int Id PK
    }
    AMENITY_CATEGORIES {
        int Id PK
        string Name
    }
    AMENITIES {
        int Id PK
        int CategoryId FK
        string Name
    }
```

| Veza | Strani ključ |
|---|---|
| Smještaj → vlasnik | `Accommodations.OwnerId → Users.Id` |
| Smještaj → vrsta | `Accommodations.AccommodationTypeId → AccommodationTypes.Id` |
| Sadržaj → kategorija | `Amenities.CategoryId → AmenityCategories.Id` |
| Adresa → smještaj | `AccommodationAddresses.AccommodationId → Accommodations.Id`, jedinstven |
| Adresa → grad | `AccommodationAddresses.CityId → Cities.Id` |

## Unos nacrta

Smještaj i adresa nastaju u jednom upisu. Backend uzima vlasnika iz prijavljenog naloga. Vlasnik unosi naziv, grad, vrstu, kapacitet i osnovnu cijenu po noći u KM. Za hotel je obavezna i oznaka sobe. Novi oglas ima status `Draft`.

| ID | Vrsta | Šta predstavlja jedan oglas | `RoomNumber` |
|---|---|---|---|
| 1 | Apartman | Jedan apartman | `null` |
| 2 | Vikendica | Jedna vikendica | `null` |
| 3 | Hotel | Jedna hotelska soba | Obavezna oznaka, do 20 znakova |

Za hotel `Accommodations.Name` čuva naziv hotela. Kombinacija `OwnerId`, `Name` i `RoomNumber` mora biti jedinstvena među neobrisanim oglasima za sobe. Svaka soba ima svoj `Accommodations.Id`. Polje `Capacity` određuje koliko gostiju može boraviti u toj sobi, a `BaseNightlyPrice` cijenu te sobe za jednu noć.

## Šifarnici iz #3

- `GET /api/owner/accommodations/lookups` vraća prijavljenom vlasniku gradove iz #4 i vrste smještaja. Backend pri spremanju provjerava dostupnost grada i vrste.
- Javni `GET /api/accommodations/catalog` vraća vrste smještaja i sadržaje. Polje `requiresRoomNumber` je uključeno samo za hotel. Svaki sadržaj ima identifikator i naziv kategorije.
- Početni podaci obuhvataju 18 sadržaja u 6 kategorija. Nazivi su jedinstveni među neobrisanim zapisima unutar svakog šifarnika. Povezivanje sadržaja s konkretnim smještajem planirano je za #5, zajedno s unosom potpune adrese.

## Nadogradnja baze

Prije #3 ID 2 označavao je kuću, a ID 3 sobu. Ako baza ima oglase tih vrsta, migracija `UpdateAccommodationTypesAndHotelRooms` se zaustavlja kako bi vlasnik prvo provjerio klasifikaciju postojećih oglasa.
