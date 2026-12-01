using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace LumenStones;

// For add-ons: a settlement cooldown an add-on owns, saved beside Lumen's own (Attunement, Lumenstone ritual) and shared by every
// circle and altar in the settlement. Create one once, in a static field or at startup, before any save loads, and keep it:
//   static readonly AddonCooldown Awakening = new("lumenGolemsAwakeningTick", "LumenGolems_Cooldown_Awakening", () => days);
//   Awakening.On(map).Start();  Awakening.On(map).Ready;  Awakening.Blocked(circleOrAltar);
// saveKey is the XML element it saves under and must be unique; reasonKey is a Keyed sentence whose {0} is the time remaining;
// days is read at each Start, so a setting can change it.
public sealed class AddonCooldown
{
    private static readonly List<AddonCooldown> registered = new();
    internal static IReadOnlyList<AddonCooldown> Registered => registered;

    public string SaveKey { get; }
    internal string ReasonKey { get; }
    internal Func<float> Days { get; }

    public AddonCooldown(string saveKey, string reasonKey, Func<float> days)
    {
        SaveKey = saveKey;
        ReasonKey = reasonKey;
        Days = days;
        // Logged rather than thrown, like other add-on registrations: a throw here would fail the add-on's static init. The
        // duplicate still works in play but is never saved.
        if (registered.Exists(c => c.SaveKey == saveKey))
        {
            Log.Error("Lumen Stones: a settlement cooldown with save key " + saveKey + " is already registered; this one will not be saved."); // not translated
            return;
        }
        registered.Add(this);
    }

    // This settlement's cooldown: Start, StartFor, Reset, Ready, RemainingTicks, EndTick and Reason.
    public SettlementCooldown On(Map map) => MapState.Of<AddonCooldownState>(map).For(this);

    // Why a ritual or job at this host cannot begin, or null when it can: the host must be a player-owned Lumen ritual circle or
    // Lumenstone altar and the cooldown must be ready.
    public string Blocked(Thing host)
    {
        if (host is not Building_LumenstoneRitualHost || host.Faction != Faction.OfPlayer) return "Lumen_Cooldown_NeedsHost".Translate();
        return On(host.Map).Reason;
    }
}

// Saves every registered add-on cooldown for its map.
public class AddonCooldownState : MapComponent
{
    private readonly Dictionary<AddonCooldown, SettlementCooldown> cooldowns = new();
    public AddonCooldownState(Map map) : base(map) { }

    internal SettlementCooldown For(AddonCooldown cooldown)
    {
        if (!cooldowns.TryGetValue(cooldown, out var value))
            cooldowns[cooldown] = value = new SettlementCooldown(cooldown.SaveKey, cooldown.ReasonKey, cooldown.Days);
        return value;
    }

    public override void ExposeData()
    {
        foreach (var cooldown in AddonCooldown.Registered) For(cooldown).ExposeData();
    }
}
