namespace BandService.Api.Models;

/// <summary>
/// Eine Band, so wie sie in der Datenbank steht.
/// Den Status speichern wir nicht, er wird aus DissolvedOn berechnet (siehe BandResponse).
/// </summary>
public class Band
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Genre { get; set; } = "";
    public DateOnly FoundedOn { get; set; }
    public int MemberCount { get; set; }
    public DateOnly? DissolvedOn { get; set; }
}
