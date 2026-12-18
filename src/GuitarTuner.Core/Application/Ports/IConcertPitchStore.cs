using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Application.Ports;

public interface IConcertPitchStore
{
    ConcertPitch Load();

    void Save(ConcertPitch concertPitch);
}
