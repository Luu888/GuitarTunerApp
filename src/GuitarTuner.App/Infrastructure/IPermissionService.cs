namespace GuitarTuner.Mobile.Infrastructure;

public interface IPermissionService
{
    /// <returns><see langword="true"/> when microphone access is granted.</returns>
    Task<bool> RequestMicrophoneAsync();
}
