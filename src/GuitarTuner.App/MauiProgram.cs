using GuitarTuner.Core.Application.Metronome;
using GuitarTuner.Core.Application.Ports;
using GuitarTuner.Core.Application.Tuning;
using GuitarTuner.Mobile.Infrastructure;
using GuitarTuner.Mobile.ViewModels;
using GuitarTuner.Mobile.Views;

namespace GuitarTuner.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("DMSerifDisplay-Regular.ttf", "Display");
                fonts.AddFont("DMSerifDisplay-Italic.ttf", "DisplayItalic");
                fonts.AddFont("IBMPlexSans-Regular.ttf", "Body");
                fonts.AddFont("IBMPlexSans-Medium.ttf", "BodyMedium");
                fonts.AddFont("IBMPlexSans-SemiBold.ttf", "BodySemibold");
            });

        builder.Services
            .AddCoreServices()
            .AddInfrastructure()
            .AddPlatformServices()
            .AddPresentation();

        return builder.Build();
    }

    private static IServiceCollection AddCoreServices(this IServiceCollection services) => services
        .AddSingleton<TunerSettings>()
        .AddSingleton<TuningCatalog>()
        .AddSingleton<PitchTracker>()
        .AddSingleton<PitchListener>()
        .AddSingleton<MetronomePlayer>();

    private static IServiceCollection AddInfrastructure(this IServiceCollection services) => services
        .AddSingleton(Preferences.Default)
        .AddSingleton<IConcertPitchStore, PreferencesConcertPitchStore>()
        .AddSingleton<ICustomTuningStore, PreferencesCustomTuningStore>()
        .AddSingleton<IDialogService, ShellDialogService>()
        .AddSingleton<IPermissionService, MauiPermissionService>();

    private static IServiceCollection AddPlatformServices(this IServiceCollection services)
    {
#if ANDROID
        services.AddSingleton<IAudioCapture, Audio.AndroidAudioCapture>();
        services.AddSingleton<IAudioOutput, Audio.AndroidAudioOutput>();
#endif
        return services;
    }

    private static IServiceCollection AddPresentation(this IServiceCollection services) => services
        .AddSingleton<ConcertPitchViewModel>()
        .AddSingleton<TunerViewModel>()
        .AddSingleton<MetronomeViewModel>()
        .AddTransient<ChordsViewModel>()
        .AddTransient<FretboardViewModel>()
        .AddTransient<SettingsViewModel>()
        .AddTransient<TunerPage>()
        .AddTransient<MetronomePage>()
        .AddTransient<ChordsPage>()
        .AddTransient<FretboardPage>()
        .AddTransient<SettingsPage>();
}
