using GuitarTuner.Services;

namespace GuitarTuner;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

#if ANDROID
        builder.Services.AddSingleton<IAudioCaptureService, Platforms.Android.AudioCaptureService>();
#endif
        builder.Services.AddSingleton<MainPage>();
        return builder.Build();
    }
}
