namespace GuitarTuner.Mobile.Infrastructure;

public sealed class ShellDialogService : IDialogService
{
    public Task AlertAsync(string title, string message) =>
        Shell.Current?.DisplayAlertAsync(title, message, "OK") ?? Task.CompletedTask;
}
