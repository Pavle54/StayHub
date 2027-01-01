# StayHub — smještaj i šifarnici (#1, #3, #4, #5)

Dijagram prikazuje podatke vlasničkog oglasa i šifarnike za unos. Za korisnike i gradove prikazani su samo ključevi koje koristi oglas.

```mermaid
erDiagram
    USERS ||--o{ ACCOMMODATIONS : "vlasnik"
    ACCOMMODATION_TYPES ||--o{ ACCOMMODATIONS : "vrsta"
    ACCOMMODATIONS ||--|| ACCOMMODATION_ADDRESSES : "adresa oglasa"
    CITIES ||--o{ ACCOMMODATION_ADDRESSES : "grad"
    ACCOMMODATIONS ||..o| HOTEL_ROOM_KEYS : "oglas za sobu"
    ACCOMMODATION_ADDRESSES ||..o| HOTEL_ROOM_KEYS : "grad sobe"
    AMENITY_CATEGORIES ||--o{ AMENITIES : "kategorija"
    ACCOMMODATIONS ||--o{ ACCOMMODATION_AMENITIES : "sadržaji oglasa"
    AMENITIES ||--o{ ACCOMMODATION_AMENITIES : "odabrani sadržaj"
    ACCOMMODATIONS ||--o{ ACCOMMODATION_HOUSE_RULES : "pravila boravka"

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
        string Description
        int Capacity
        decimal BaseNightlyPrice
        int PublicationStatus
    }
    ACCOMMODATION_ADDRESSES {
        int Id PK
        int AccommodationId FK, UK
        int CityId FK
        string Street
        string StreetNumber
        string PostalCode
        string ArrivalInstructions
    }
    ACCOMMODATION_AMENITIES {
        int Id PK
        int AccommodationId FK
        int AmenityId FK
        int Quantity
        string GuestNote
    }
    ACCOMMODATION_HOUSE_RULES {
        int Id PK
        int AccommodationId FK
        string RuleKind
        string Decision
        string GuestNote
    }
    HOTEL_ROOM_KEYS {
        int OwnerId
        int CityId
        string Name
        string RoomNumber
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
| Sadržaj oglasa → smještaj | `AccommodationAmenities.AccommodationId → Accommodations.Id` |
| Sadržaj oglasa → šifarnik | `AccommodationAmenities.AmenityId → Amenities.Id` |
| Pravilo → smještaj | `AccommodationHouseRules.AccommodationId → Accommodations.Id` |

## Unos nacrta

Smještaj i adresa nastaju u jednom upisu. Backend uzima vlasnika iz prijavljenog naloga. Vlasnik unosi naziv, grad, vrstu, kapacitet i osnovnu cijenu po noći u KM. Za hotel je obavezna i oznaka sobe. Novi oglas ima status `Draft`.

| ID | Vrsta | Šta predstavlja jedan oglas | `RoomNumber` |
|---|---|---|---|
| 1 | Apartman | Jedan apartman | `null` |
| 2 | Vikendica | Jedna vikendica | `null` |
| 3 | Hotel | Jedna hotelska soba | Obavezna oznaka, do 20 znakova |

`HOTEL_ROOM_KEYS` na dijagramu predstavlja SQL pogled `dbo.HotelRoomKeys`. Isprekidane linije pokazuju iz kojih tabela pogled čita podatke. Preko `AccommodationAddresses.AccommodationId = Accommodations.Id` povezuje grad s vlasnikom, nazivom hotela i oznakom sobe.

Jedinstveni indeks na pogledu provjerava kombinaciju `OwnerId`, `CityId`, `Name` i `RoomNumber` za neobrisane oglase s neobrisanom adresom i unesenom oznakom sobe. Isti vlasnik može oglasiti sobu 204 u istoimenim hotelima u Sarajevu i Mostaru. Ponovni unos sobe 204 za isti hotel u Mostaru baza odbija.

Za hotelsku sobu `Accommodations.Name` čuva naziv hotela. Svaka soba ima vlastiti `Accommodations.Id`, kapacitet i cijenu po noći u KM.

## Šifarnici iz #3

- `GET /api/owner/accommodations/lookups` vraća prijavljenom vlasniku gradove iz #4 i vrste smještaja. Backend pri spremanju provjerava dostupnost grada i vrste.
- Javni `GET /api/accommodations/catalog` vraća vrste smještaja i sadržaje. Polje `requiresRoomNumber` je uključeno samo za hotel. Svaki sadržaj ima identifikator i naziv kategorije.
- Početni podaci obuhvataju 18 sadržaja u 6 kategorija. Nazivi su jedinstveni među neobrisanim zapisima unutar svakog šifarnika.

## Uređivanje vlastitih smještaja (#5)

Vlasnik u listi filtrira svoje smještaje po nazivu ili oznaci sobe (`search`), gradu (`cityId`), vrsti (`accommodationTypeId`) i statusu (`status`). Backend primjenjuje filtere prije brojanja i straničenja (`paging.page`, `paging.pageSize`).

`GET /api/owner/accommodations/{id}` i `PUT /api/owner/accommodations/{id}` provjeravaju vlasnika preko prijavljenog naloga. Za uređivanje se uz podatke nacrta unose opis, ulica i kućni broj. Poštanski broj i upute za dolazak su opcionalni. Postojeći nacrti mogu se dopuniti nakon nadogradnje. Izmjena čuva status oglasa, a arhivirani oglas je zaključan za uređivanje.

- `AccommodationAmenities` povezuje smještaj i sadržaj iz #3. Za svaki odabrani sadržaj moguće je upisati pozitivnu količinu i napomenu za gosta.
- `AccommodationHouseRules` po kategoriji čuva odluku i opcionalnu napomenu. Svaka kategorija pravila i svaki sadržaj mogu se pojaviti samo jednom među aktivnim stavkama jednog oglasa.
- Prilikom spremanja vlasnik šalje obje liste u cijelosti. Izostavljene stavke se logički brišu. Prazna lista uklanja sve odabire te vrste.
- Tačna adresa i upute za dolazak dostupne su na vlasničkim detaljima. Lista oglasa sadrži samo `CityId` od podataka adrese. Gostujući tok pri javnom prikazu koristi grad, opis, odabrane sadržaje i pravila. Za otkrivanje pune adrese gostu potreban je dokaz da ima vlastitu potvrđenu rezervaciju tog smještaja.

## Objava i povlačenje oglasa (#6)

Oglas koristi postojeći `Accommodation.PublicationStatus`. Za promjenu statusa API traži vlasničku ulogu i oglas prijavljenog vlasnika. Nema nove migracije.

| Radnja na `/api/owner/accommodations/{id}` | Početni status | Rezultat |
| --- | --- | --- |
| `POST /publish` | `Draft` ili `Withdrawn` | `Published` nakon provjere podataka |
| `POST /withdraw` | `Published` | `Withdrawn`, bez otkazivanja rezervacija |
| `DELETE` | `Draft` bez rezervacija | Logičko brisanje (`IsDeleted`), odgovor `{"archived":false}` |
| `DELETE` | `Withdrawn` ili `Draft` s historijom rezervacija | `Archived`, odgovor `{"archived":true}`. Oglas ostaje na vlasničkoj listi, zaključan za izmjene. |

Objava zahtijeva naziv, vrstu, kapacitet, cijenu po noći, opis, grad, ulicu i kućni broj ili oznaku bb. Za hotel je obavezna oznaka sobe. Poštanski broj i upute za dolazak ostaju opcionalni. U javnu pretragu ulazi samo `Published` koji odgovara zadanim filterima i terminu.

Objavljeni oglas treba prvo povući. Potvrđena rezervacija s datumom odlaska nakon današnjeg dana blokira arhiviranje i uklanjanje nacrta (`409`). Oglas ostaje dostupan vlasniku za izmjenu uputa za dolazak. Na dan odlaska arhiviranje je dozvoljeno ako nema drugih tekućih ili budućih potvrđenih boravaka. Arhiviranje čuva vezu između smještaja i svih njegovih rezervacija. API vraća `404` za tuđi ili obrisani oglas i `409` za nepotpun oglas pri objavi ili nedozvoljenu promjenu statusa.

## Nadogradnja baze

Prije #3 ID 2 označavao je kuću, a ID 3 sobu. Ako baza ima oglase tih vrsta, migracija `UpdateAccommodationTypesAndHotelRooms` se zaustavlja kako bi vlasnik prvo provjerio klasifikaciju postojećih oglasa.
