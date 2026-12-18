# Guitar Tuner v1.2 — .NET MAUI / Android

Rozbudowana aplikacja narzędziowa dla gitarzysty. Działa lokalnie na Androidzie.

## Funkcje v1.2

### Stroik
- Automatyczne i ręczne strojenie.
- Detekcja wysokości dźwięku algorytmem YIN.
- Stabilizacja odczytu medianą.
- Tryb chromatyczny – wykrywanie dowolnej nuty.
- Presety: Standard E, Drop D, Drop C, Drop B, Half Step Down, D Standard, Open G, Open D, DADGAD.
- Własne strojenia zapisane lokalnie na urządzeniu.
- Kalibracja A4 w zakresie 430–450 Hz.
- Dźwięk referencyjny wybranej struny.

### Narzędzia
- Metronom 40–240 BPM z metrum 2/4, 3/4, 4/4 i 6/8.
- Biblioteka podstawowych akordów z diagramami.
- Wizualizacja gryfu do 13. progu dla standardowego stroju E.
- Dolna nawigacja między pięcioma sekcjami.

## Wymagania
- .NET 10 SDK.
- Workload `maui-android`.
- Visual Studio 2026 z workloadem .NET MAUI i Android SDK.
- Android 6.0 (API 23) lub nowszy.

## Uruchomienie
1. Otwórz `GuitarTuner.csproj` w Visual Studio.
2. Przywróć pakiety NuGet.
3. Wybierz emulator Android albo urządzenie.
4. Uruchom konfigurację Debug przez F5.

## Budowanie APK
W PowerShell, w katalogu projektu:

```powershell
.\build-apk.ps1
```

Skrypt publikuje konfigurację Release i kopiuje APK do `artifacts/GuitarTuner-v1.2.apk`.

## Własny strój
W zakładce Ustawienia podaj nazwę oraz nuty od najgrubszej do najcieńszej, np.:

`D2,A2,D3,G3,B3,E4`

Obsługiwane są nuty A–G z `#` lub `b` i oktawą 0–8. Preset zapisuje się w Preferences Androida.

## Uwagi i ograniczenia
- Emulator jest odpowiedni do sprawdzania UI. Rzeczywiste strojenie i jakość mikrofonu należy zweryfikować na fizycznym telefonie.
- Dźwięk referencyjny i metronom korzystają z Android AudioTrack.
- Gryf pokazuje standardowe strojenie E i nuty do 13. progu; wybór innych strojeń dla gryfu nie jest jeszcze dostępny.
- Diagramy akordów są poglądowymi diagramami podstawowych chwytów otwartych.
- Nie wykonano kompilacji Android APK w tym środowisku. Przed instalacją uruchom `dotnet publish` na komputerze z .NET MAUI Android.


## Branding v1.2.1
- Nowa ikona Androida: `Resources/AppIcon/appicon.png` (1024×1024).
- Logo poziome: `Resources/guitartuner-logo.png` (1800×560).
- Ikona jest podpięta przez element `<MauiIcon>` w pliku projektu.
- Po zmianie ikony należy wykonać Clean, a następnie ponownie zbudować APK.


## Branding 1.2.2
- Nowa ikona i logo z gitarą typu Les Paul w pomarańczowo-bursztynowej kolorystyce.
- Akcenty interfejsu zmienione z zielonych na pomarańczowe.
- Identyfikator aplikacji pozostaje `pl.luuu.guitartuner`.


## Architektura v1.3

Rozwiązanie jest podzielone na warstwy, a zależności wskazują zawsze do wnętrza:

```
src/GuitarTuner.Core        (net10.0, bez MAUI i Androida)
  Domain/                   Note, ConcertPitch, TuningPreset, Chord, Fretboard, Tempo…
  Application/
    Ports/                  IAudioCapture, IAudioOutput, magazyny ustawień
    Tuning/                 YIN, PitchTracker, TuningAnalyzer, TuningCatalog…
    Metronome/              MetronomePlayer
src/GuitarTuner.App         (MAUI / Android)
  ViewModels/               MVVM (CommunityToolkit.Mvvm), bez odwołań do widoków
  Views/                    XAML ze skompilowanymi bindingami
  Infrastructure/           Preferences, dialogi, uprawnienia
  Platforms/Android/Audio/  AudioRecord / AudioTrack za portami z Core
tests/GuitarTuner.Core.Tests  xUnit – domena, DSP, serwisy aplikacyjne
```

- Nawigacja: `Shell` + `TabBar`, okno tworzone w `App.CreateWindow`.
- Kolory i style: `Resources/Styles/Colors.xaml` i `Styles.xaml`.
- Wersje pakietów: `Directory.Packages.props`; analizatory i `TreatWarningsAsErrors`: `Directory.Build.props`.
- Testy: `dotnet test tests/GuitarTuner.Core.Tests`.
- APK budujesz skryptem `build-apk.ps1` (wynik: `artifacts/GuitarTuner-v1.3.apk`).
- Własne stroje i kalibracja A4 zapisują się pod nowymi kluczami Preferences, więc ustawienia z v1.2 nie są przenoszone.
