using BandService.Api.Models;

namespace BandService.Tests;

/// <summary>
/// Die Beispiel-Bands aus dem API-Contract, damit nicht jeder Test sie neu tippen muss.
/// </summary>
public static class TestBands
{
    public static Band GhostDx() => new()
    {
        Id = Guid.Parse("3f2b8c1e-5d4a-4e7b-9a10-2c6f1e8d7b42"),
        Name = "Ghost DX",
        Genre = "Nu Metal",
        FoundedOn = new DateOnly(2021, 5, 15),
        MemberCount = 5,
        DissolvedOn = null,
    };

    public static Band TheOldOnes() => new()
    {
        Id = Guid.Parse("9c1d2e3f-4a5b-4c6d-8e7f-0a1b2c3d4e5f"),
        Name = "The Old Ones",
        Genre = "Rock",
        FoundedOn = new DateOnly(1998, 3, 1),
        MemberCount = 4,
        DissolvedOn = new DateOnly(2015, 10, 31),
    };

    public static Band MitName(string name) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        Genre = "Pop",
        FoundedOn = new DateOnly(2010, 1, 1),
        MemberCount = 3,
    };
}
