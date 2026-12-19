# Wypożyczalnia sprzętu uczelnianego (C#, .NET 8)

Aplikacja konsolowa obsługująca uczelnianą wypożyczalnię sprzętu: rejestrowanie sprzętu i użytkowników,
wypożyczenia, zwroty z naliczaniem kar, oznaczanie sprzętu jako niedostępnego oraz raporty.

Ćwiczenia 2 – APBD, PJATK.

## Uruchomienie

Wymagany .NET SDK 8.0 (lub nowszy).

```bash
git clone <adres-repozytorium>
cd <katalog-repozytorium>

# scenariusz demonstracyjny z treści zadania (kroki 1–7)
dotnet run --project src/EquipmentRental

# interaktywne menu tekstowe (z kilkoma przykładowymi rekordami na start)
dotnet run --project src/EquipmentRental -- --menu
```

Można też otworzyć `EquipmentRental.sln` w Riderze / Visual Studio.

## Co robi scenariusz demonstracyjny

`UI/DemoScenario.cs` używa „ręcznego” zegara (`ManualClock`), żeby bez czekania przesunąć czas:

1. dodaje 7 egzemplarzy sprzętu (laptopy, projektory, aparaty),
2. dodaje dwóch studentów i pracownika,
3. wykonuje poprawne wypożyczenia,
4. próbuje niepoprawnych operacji: sprzęt w serwisie, przekroczony limit studenta, sprzęt już wypożyczony,
   wyłączenie z użytku wypożyczonego sprzętu, za długi okres wypożyczenia – każda kończy się czytelnym komunikatem,
5. przyjmuje zwrot w terminie (kara 0 zł) i pokazuje, że po zwrocie student znów mieści się w limicie,
6. przesuwa czas o ponad tydzień, wyświetla przeterminowane wypożyczenia i przyjmuje zwrot spóźniony (kara 40 zł),
7. wyświetla raport końcowy.

## Struktura projektu

```
src/EquipmentRental/
├── Domain/                  model domeny – dane + własne niezmienniki, zero logiki wypożyczalni
│   ├── Entity.cs            wspólny identyfikator
│   ├── Inventory/           Equipment (abstrakcyjna), Laptop, Projector, Camera, EquipmentStatus
│   ├── Users/               User (abstrakcyjna), Student, Employee, UserType
│   └── Rentals/             Rental
├── Policies/                reguły biznesowe, które mogą się zmieniać
│   ├── RentalRules.cs       WSZYSTKIE wartości: limity, stawka kary, maks. kara, maks. okres
│   ├── IRentalLimitPolicy   + UserTypeRentalLimitPolicy
│   └── IPenaltyPolicy       + DailyLateFeePolicy
├── Services/                operacje: UserService, EquipmentService, RentalService, ReportService
├── Persistence/             IRepository<T> + InMemoryRepository<T> (generuje identyfikatory)
├── Common/                  Result / Result<T>, IClock (SystemClock, ManualClock)
├── Bootstrap/               AppComposition – składa obiekty w całość (composition root)
├── UI/                      ConsolePresenter, ConsoleInput, InteractiveMenu, DemoScenario, SampleData
└── Program.cs               tylko wybór trybu i uruchomienie
```

Zależności idą w jedną stronę: `UI → Services → Policies/Persistence → Domain`.
Domena nie wie nic o serwisach ani konsoli; serwisy nie wiedzą nic o konsoli.

## Decyzje projektowe

### Dziedziczenie tylko tam, gdzie wynika z domeny
- `Laptop`, `Projector`, `Camera` **są** sprzętem – dzielą nazwę, producenta, status i reguły przejść
  między statusami, a różnią się polami specyficznymi (RAM/procesor, jasność/rozdzielczość, matryca/wymienna optyka).
  Dlatego `Equipment` jest klasą abstrakcyjną z abstrakcyjnymi `Category` i `SpecificDetails`.
- Tak samo `Student` i `Employee` dziedziczą po `User` (każdy ma własne pole: numer indeksu / jednostka).
- `Rental` nie dziedziczy po niczym domenowym – **zawiera** użytkownika i sprzęt (kompozycja).

### Limity i kary nie siedzą w klasach użytkowników
Kuszące byłoby dodanie `Student.MaxRentals => 2`. Zrezygnowałem z tego, bo wtedy reguły biznesowe
byłyby rozsiane po modelu. Zamiast tego:
- **wartości** są w jednym miejscu – `Policies/RentalRules.cs` (`RentalRules.Default`),
- **sposób decyzji** jest za interfejsami `IRentalLimitPolicy` i `IPenaltyPolicy`.

Zmiana limitu studenta to jedna liczba w `RentalRules`. Zmiana sposobu liczenia kary (np. stawka zależna od
kategorii sprzętu) to nowa implementacja `IPenaltyPolicy` podpięta w `AppComposition` – `RentalService` się nie zmienia.

Obecna reguła kary: **10 zł za każdy rozpoczęty dzień po terminie, maksymalnie 300 zł** za jedno wypożyczenie.
Maksymalny okres wypożyczenia: 30 dni.

### Jawna obsługa błędów
- Przewidywalne porażki biznesowe (brak sprzętu, sprzęt niedostępny, przekroczony limit) to **`Result` / `Result<T>`**,
  a nie wyjątki – to normalny przebieg programu, a wywołujący musi świadomie sprawdzić `IsSuccess`.
- Wyjątki zostają dla złamanych niezmienników: np. `Equipment.MarkAsRented()` rzuca wyjątek, jeśli ktoś spróbuje
  wypożyczyć sprzęt w złym stanie z pominięciem serwisu. Konstruktory domenowe rzucają `ArgumentException` przy błędnych danych
  (menu łapie je i wyświetla komunikat).

### Czas jako zależność
Serwisy nie wołają `DateTime.Now`, tylko `IClock`. W menu jest to `SystemClock`, w demo – `ManualClock`,
który pozwala pokazać spóźniony zwrot bez czekania tygodnia i bez dodawania do API parametru „data zwrotu”.

## Gdzie widać kohezję, coupling i odpowiedzialności klas

| Aspekt | Gdzie w kodzie |
|---|---|
| **Wysoka kohezja** | `RentalService` zajmuje się wyłącznie procesem wypożyczenia/zwrotu; `ReportService` tylko zbiera dane do raportu (zwraca `RentalReport` bez formatowania); `ConsolePresenter` tylko formatuje wyjście; `ConsoleInput` tylko czyta i waliduje dane z klawiatury. |
| **Jedna odpowiedzialność** | `Equipment` pilnuje poprawnych przejść statusu, ale nie wie o limitach. `DailyLateFeePolicy` wie tylko, jak policzyć karę. `InMemoryRepository<T>` przechowuje obiekty i nadaje im identyfikatory. `AppComposition` jako jedyna klasa wie, które implementacje łączymy. |
| **Luźne powiązania (coupling)** | Serwisy zależą od `IRepository<T>`, `IRentalLimitPolicy`, `IPenaltyPolicy`, `IClock` – nie od konkretnych klas. Konkretne obiekty tworzy tylko `AppComposition`. Warstwa UI dostaje gotowy `AppServices` i nie tworzy repozytoriów ani polityk. |
| **Otwarte na rozszerzenia** | Nowy typ sprzętu = nowa klasa dziedzicząca po `Equipment` (raporty grupują po `Category`, więc działają bez zmian). Nowa reguła kary = nowa implementacja `IPenaltyPolicy`. |
| **Reguły w jednym miejscu** | `RentalRules` – limity, stawka i limit kary, maksymalny okres. |

## Dlaczego taki podział plików

Jeden projekt z katalogami-warstwami zamiast kilku projektów `.csproj`: przy tej skali osobne biblioteki
dodałyby konfiguracji, a nie czytelności. Granice warstw są widoczne w przestrzeniach nazw
(`EquipmentRental.Domain`, `.Services`, `.UI`, …) i w kierunku `using`-ów – domena nie importuje niczego z pozostałych warstw.
Gdyby projekt urósł (np. API webowe obok konsoli), naturalnym krokiem jest wydzielenie `Domain` + `Services` do biblioteki klas.

## Funkcje „dla chętnych”
- ✅ pełne menu tekstowe (`--menu`),
- ✅ filtrowanie raportu: pełny / tylko dostępny sprzęt / tylko przeterminowane wypożyczenia (`ReportFilter`),
- ⏳ zapis do JSON – nie zrealizowany; dzięki `IRepository<T>` wystarczyłoby dodać implementację zapisującą do pliku
  i podmienić ją w `AppComposition`.

## Historia pracy (gałęzie)
- `feature/domain-model` – model domeny,
- `feature/business-logic` – repozytoria, polityki, serwisy,
- `feature/console-ui` – presenter, scenariusz demo, menu interaktywne.

Wszystkie gałęzie zostały scalone do `main` (merge `--no-ff`, żeby historia gałęzi pozostała widoczna).
