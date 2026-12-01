using System.Collections.Generic;
using Verse;

namespace LumenStones;

// For add-ons: what light-stone fixtures a room holds, read from the room support cache, never from a room scan.
// Reading it changes nothing for Vitalite, Serenite or Animastone, which keep counting only their own fixtures. Ferrite,
// Verdite, Aegite and Glacite fixtures are tracked only for this query.
// Like their support, it lags fixture changes by up to one cache interval.
public readonly struct RoomFixtureQuery
{
    private readonly SupportReading[] readings;

    internal RoomFixtureQuery(SupportReading[] readings, bool enclosed, bool hasDarkStone)
    {
        this.readings = readings;
        Enclosed = enclosed;
        HasDarkStone = hasDarkStone;
    }

    // The stone families whose fixtures the room support cache tracks: every light stone with room fixtures. Lumenstone's
    // fixtures give ritual support around an altar and are not among them.
    public static IReadOnlyList<SupportStone> Families { get; } = new[]
    {
        SupportStone.Vitalite, SupportStone.Serenite, SupportStone.Animastone,
        SupportStone.Ferrite, SupportStone.Verdite, SupportStone.Aegite, SupportStone.Glacite,
    };

    // For add-ons: the family in Families with this name ("Ferrite"), or null when none has it. Lets defs name a family.
    public static SupportStone Family(string name)
    {
        foreach (var family in Families) if (family.ToString() == name) return family;
        return null;
    }

    // Whether the room is enclosed and fully roofed. Fixtures in any other room read as absent.
    public bool Enclosed { get; }
    // Whether the room holds a Sanguinite, Dreadstone, Hollowstone or Dark Stone ritual fixture.
    public bool HasDarkStone { get; }

    // The strongest weight (0 to 1) of the family's fixtures in the category, or 0 when it has none.
    public float Weight(SupportStone family, FixtureCategory category)
    {
        if (readings == null) return 0;
        for (int i = 0; i < readings.Length; i++)
            if (readings[i].Stone == family) return readings[i].Weight(category);
        return 0;
    }

    // The strongest weight in the category across every family.
    public float Strongest(FixtureCategory category)
    {
        float best = 0;
        foreach (var family in Families) best = System.Math.Max(best, Weight(family, category));
        return best;
    }

    // The families with at least one fixture in the room.
    public IEnumerable<SupportStone> PresentFamilies()
    {
        foreach (var family in Families)
            for (var c = FixtureCategory.Column; c <= FixtureCategory.Cluster; c++)
                if (Weight(family, c) > 0) { yield return family; break; }
    }

    internal static RoomFixtureQuery Of(Room room)
    {
        if (room?.Map == null) return default;
        var readings = new SupportReading[Families.Count];
        bool enclosed = FixtureSupport.Enclosed(room);
        for (int i = 0; i < readings.Length; i++) readings[i] = FixtureSupport.Of(Families[i], room);
        return new RoomFixtureQuery(readings, enclosed, DarkFixtureCache.For(room.Map).AnyIn(room));
    }
}
