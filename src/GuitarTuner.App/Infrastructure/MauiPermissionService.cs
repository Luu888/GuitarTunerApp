namespace GuitarTuner.Mobile.Infrastructure;

public sealed class MauiPermissionService : IPermissionService
{
    public async Task<bool> RequestMicrophoneAsync() =>
        await Permissions.RequestAsync<Permissions.Microphone>() == PermissionStatus.Granted;
}
