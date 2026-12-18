using GuitarTuner.Core.Application.Ports;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.Infrastructure;

public sealed class PreferencesConcertPitchStore(IPreferences preferences) : IConcertPitchStore
{
    private const string Key = "concert_pitch_hz";

    public ConcertPitch Load() => new(preferences.Get(Key, ConcertPitch.StandardHz));

    public void Save(ConcertPitch concertPitch) => preferences.Set(Key, concertPitch.Hz);
}
