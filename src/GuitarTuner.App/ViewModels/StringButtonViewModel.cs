using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.ViewModels;

public sealed partial class StringButtonViewModel(int index, Note note, Action<StringButtonViewModel> onSelected)
    : ObservableObject
{
    public int Index { get; } = index;

    public Note Note { get; } = note;

    public string Label { get; } = NoteFormatter.WithSubscript(note);

    [ObservableProperty]
    public partial bool IsActive { get; set; }

    [RelayCommand]
    private void Select() => onSelected(this);
}
