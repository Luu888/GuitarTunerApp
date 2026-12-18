# Guitar Tuner v1.3

Refaktoryzacja bez zmian w funkcjach aplikacji.

- Podział na Core (domena + logika aplikacji), App (MAUI) i testy.
- MVVM z CommunityToolkit.Mvvm; widoki w XAML z compiled bindings.
- `Shell` zamiast `TabbedPage`; `CreateWindow` zamiast `MainPage`.
- Usunięto przestarzałe API: `DisplayAlert`, `TranslateTo`, `MainPage`, konstruktor `AudioTrack`.
- Przetwarzanie dźwięku (próg ciszy, YIN) przeniesione z warstwy Androida do Core i pokryte testami.
- Style i kolory w słownikach zasobów zamiast stałych w kodzie.
- Central Package Management, analizatory, `TreatWarningsAsErrors`.
- Zmiana kluczy Preferences: kalibracja A4 i własne stroje z v1.2 nie są migrowane.
