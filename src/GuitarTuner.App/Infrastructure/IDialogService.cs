namespace GuitarTuner.Mobile.Infrastructure;

public interface IDialogService
{
    Task AlertAsync(string title, string message);
}
