# Guitar Tuner — .NET MAUI / Android

Ciemny stroik gitarowy działający lokalnie na Androidzie. Dźwięk jest pobierany z mikrofonu telefonu; aplikacja nie wysyła audio do sieci.

## Funkcje

- Tryb automatyczny: wykrywanie wysokości dźwięku i najbliższej struny.
- Tryb ręczny: wybór jednej z sześciu strun.
- Algorytm YIN z interpolacją paraboliczną i odrzucaniem niepewnych detekcji.
- Stabilizacja odczytu medianą z ostatnich próbek.
- Wskazówka z płynną animacją, częstotliwość w Hz i odchylenie w centach.
- Stroje: Standard E, Drop D, pół tonu niżej, D Standard i Open G.
- Kalibracja A4 w zakresie 430–450 Hz.
- Działa offline po instalacji.

## Wymagania

- .NET 10 SDK z workloadem `maui-android`.
- Visual Studio 2026 z workloadem .NET MAUI i Android SDK (albo Android SDK + command-line tools).
- Android 6.0 (API 23) lub nowszy.

## Uruchomienie w Visual Studio

1. Otwórz `GuitarTuner.csproj`.
2. Poczekaj na przywrócenie workloadów.
3. Włącz debugowanie USB w telefonie i podłącz go do komputera.
4. Wybierz urządzenie Android i uruchom F5.
5. Zezwól aplikacji na używanie mikrofonu.

## Budowanie APK

W katalogu projektu:

```powershell
.\build-apk.ps1
```

Skrypt przywróci workload i skopiuje gotowy plik do `artifacts/GuitarTuner-debug.apk`. Możesz też wykonać ręcznie:

Wynikowy APK powinien znaleźć się w katalogu `bin/Debug/net10.0-android/`. W razie potrzeby znajdź go poleceniem:

```powershell
Get-ChildItem .\bin -Recurse -Filter *.apk
```

Debug APK jest przeznaczony do instalacji testowej. Do publikacji w Google Play należy skonfigurować podpisywanie wydania (keystore) i przygotować pakiet AAB.

## Ważne wskazówki do testów

- Emulator służy do sprawdzania interfejsu i uruchamiania aplikacji. Do wiarygodnego testu strojenia z mikrofonem użyj później fizycznego telefonu.
- Zagraj pojedynczą strunę i wycisz pozostałe.
- Zacznij od struny E2 lub A2; unikaj mocnego uderzania.
- W głośnym pomieszczeniu przybliż telefon do gitary.
- Stroik pokazuje wynik dopiero wtedy, gdy detekcja ma wystarczającą pewność.

## Ograniczenia pierwszego wydania

Nie da się zagwarantować dokładności na każdym modelu telefonu bez testów mikrofonu i akustyki. Przed codziennym użyciem warto porównać odczyt z referencyjnym stroikiem. Nie jest to jeszcze zweryfikowany build produkcyjny.
