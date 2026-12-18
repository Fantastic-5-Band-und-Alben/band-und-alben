namespace BandService.Api.Errors;

/// <summary>
/// Das Repository wirft diesen Fehler, wenn die Datenbank nicht erreichbar ist.
/// Der ErrorHandler macht daraus 503 mit DATABASE_UNAVAILABLE.
/// </summary>
public class DatabaseUnavailableException(Exception inner)
    : Exception("Die Datenbank ist nicht erreichbar.", inner);
