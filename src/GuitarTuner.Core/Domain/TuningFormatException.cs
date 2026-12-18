namespace GuitarTuner.Core.Domain;

public enum TuningFormatError
{
    InvalidNote,
    InvalidStringCount,
}

/// <summary>Raised when user-supplied tuning data is malformed. Presentation maps the error to a message.</summary>
public sealed class TuningFormatException : Exception
{
    public TuningFormatException()
    {
    }

    public TuningFormatException(string message)
        : base(message)
    {
    }

    public TuningFormatException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public TuningFormatException(TuningFormatError error, string? detail = null)
        : base($"{error}: {detail}")
    {
        Error = error;
        Detail = detail;
    }

    public TuningFormatError Error { get; }

    public string? Detail { get; }
}
