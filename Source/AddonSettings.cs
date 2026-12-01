using System;
using Verse;

namespace LumenStones;

// For add-ons: a tab of their own in the Lumen Stones settings window, built from the same tab, row and effect-switch types
// as Lumen Stones' own. Every key the tab saves starts with the add-on's prefix ("LumenGolems_"), so the tab's reset
// clears only the add-on's keys. Values are saved with Lumen Stones' settings; with the add-on removed they stay in the
// file untouched and unread, and come back when it returns.
//
// Register from the add-on's Mod constructor or a [StaticConstructorOnStartup] class, and create effect switches straight
// after, typically as static fields: Lumen Stones declares every tab once loading finishes, and refuses later calls.
public static class AddonSettings
{
    // For add-ons. Registers a tab after Lumen Stones' own, sorted by order. The label is the add-on's own translated text.
    // With enabledLabel the tab gets an availability switch, saved as "<prefix>enabled" and read from Tab.Enabled.
    // declare runs once at startup with the tab's scope: add sections with scope.In(...) and rows with Add, Things and
    // AfterApply, exactly as Lumen Stones' tabs do. Returns null, with a logged error, if the tab is refused.
    public static TunableTab RegisterTab(string keyPrefix, Func<string> label, int order, Action<TunableScope> declare,
        Func<string> enabledLabel = null, Func<bool> when = null)
    {
        if (label == null) { Log.Error("Lumen Stones: add-on settings tab " + keyPrefix + " was registered without a label."); return null; }
        var tab = new TunableTab(keyPrefix, keyPrefix, label, enabledLabel, when, null, null, order);
        string problem = Tunables.AddAddon(tab, declare);
        if (problem == null) return tab;
        Log.Error("Lumen Stones: add-on settings tab " + keyPrefix + " refused: " + problem);
        return null;
    }

    // For add-ons. An on/off switch for one of the add-on's effects, listed in its tab's Effects section and saved as
    // "<prefix>effect.<id>". Read On where the effect runs; it is cached between settings changes and applies at once.
    public static EffectSwitch AddEffect(TunableTab tab, string id, Func<string> label)
    {
        if (tab == null || !tab.IsAddon || Tunables.Initialized)
        {
            Log.Error("Lumen Stones: effect switch " + id + " must be added to a registered add-on tab before loading finishes.");
            return null;
        }
        var effect = new EffectSwitch(tab, id, false, null, null, label);
        Effects.Register(effect);
        return effect;
    }
}
