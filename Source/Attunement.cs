using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace LumenStones;

// Attunement wakes light parts at a Lumen ritual circle or Lumenstone altar; Binding wakes dark parts at a Sacrificial altar.
public static class AttunementRules
{
    // The job without Ideology: an attuner and the recipient spend this long at the circle.
    public const int JobTicks = 4 * GenDate.TicksPerHour;

    private static HediffDef sickness;
    public static HediffDef Sickness => sickness ??= DefDatabase<HediffDef>.GetNamed("KM_AttunementSickness");

    public static string RitualName(StoneSide side) => (side == StoneSide.Light ? "Lumen_Attunement_Name" : "Lumen_Binding_Name").Translate();

    public static ResearchProjectDef Research(StoneSide side) =>
        DefDatabase<ResearchProjectDef>.GetNamedSilentFail(side == StoneSide.Light ? "KM_LumenAttunement" : "KM_DarkAttunement");

    public static List<HediffComp_Attunement> Dormant(Pawn pawn, StoneSide side) =>
        ImplantRules.Parts(pawn).Where(p => p.dormant && p.Props.side == side).ToList();

    // A dormant Dreadstone seed can be bound without the research or the cooldown. Other parts need both.
    public static bool PartsAllowed(Map map, StoneSide side) =>
        map != null && Research(side)?.IsFinished == true && MapState.Of<AttunementState>(map).For(side).Ready;

    private static Hediff_DreadstoneSeed Seed(Pawn pawn, StoneSide side) => side == StoneSide.Dark ? DarkSeedRules.Dormant(pawn) : null;

    public static bool CanReceive(Pawn pawn, StoneSide side) => pawn.RaceProps.Humanlike && !pawn.Dead &&
        (pawn.IsColonist || pawn.IsPrisonerOfColony || pawn.IsSlaveOfColony) &&
        (Seed(pawn, side) != null || PartsAllowed(pawn.MapHeld, side) && Dormant(pawn, side).Count > 0);

    public static IEnumerable<Pawn> Recipients(Map map, StoneSide side) => map.mapPawns.FreeColonistsSpawned
        .Concat(map.mapPawns.PrisonersOfColonySpawned).Concat(map.mapPawns.SlavesOfColonySpawned).Distinct().Where(p => CanReceive(p, side));

    // Shared by both rituals and the job. Null when it can start.
    public static string Blocked(Thing host, StoneSide side)
    {
        bool rightHost = side == StoneSide.Light ? host is Building_LumenstoneRitualHost : host is Building_SacrificialAltar;
        if (!rightHost || host.Faction != Faction.OfPlayer) return (side == StoneSide.Light ? "Lumen_Lunite_NeedsHostIdeology" : "Lumen_Attunement_NeedsAltar").Translate();
        if (ModsConfig.IdeologyActive && Find.IdeoManager.GetActiveRituals(host.Map).Any(r => r.Ritual?.behavior is RitualBehaviorWorker_Attunement worker && worker.Side == side))
            return (side == StoneSide.Light ? "Lumen_Attunement_Underway" : "Lumen_Binding_Underway").Translate();
        // Recipients already account for the research and cooldown, so those are only the reason when nobody qualifies.
        if (Recipients(host.Map, side).Any()) return null;
        var research = Research(side);
        if (research == null || !research.IsFinished) return "Lumen_NeedsResearch".Translate(research?.label ?? "Lumen_Attunement_ResearchFallback".Translate());
        return MapState.Of<AttunementState>(host.Map).For(side).Reason ??
            (side == StoneSide.Light ? "Lumen_Attunement_NeedsRecipient" : "Lumen_Binding_NeedsRecipient").Translate();
    }

    // Wakes up to count random dormant parts of that side, with a dormant Dreadstone seed as one more candidate. Returns their labels.
    // counted is false when only the seed could be or was woken: that starts no cooldown and causes no sickness.
    public static List<string> Activate(Pawn recipient, StoneSide side, int count, bool sick, out bool counted)
    {
        var parts = PartsAllowed(recipient.MapHeld, side) ? Dormant(recipient, side) : new List<HediffComp_Attunement>();
        var seed = Seed(recipient, side);
        var candidates = parts.Select(p => (Hediff)p.parent).ToList();
        if (seed != null) candidates.Add(seed);
        var picked = candidates.InRandomOrder().Take(count).ToList();
        foreach (var hediff in picked)
        {
            if (hediff == seed) seed.Activate();
            else hediff.TryGetComp<HediffComp_Attunement>().Activate();
        }
        counted = parts.Count > 0 && !(picked.Count == 1 && picked[0] == seed);
        if (sick && counted) recipient.health.AddHediff(Sickness);
        return picked.Select(h => h.LabelBase).ToList();
    }

    public static string Describe(Pawn recipient, List<string> woken) => woken.Count == 0
        ? "Lumen_Attunement_NothingWoke".Translate(recipient.LabelShort).ToString()
        : (woken.Count == 1 ? "Lumen_Attunement_WokeOne" : "Lumen_Attunement_WokeMany").Translate(recipient.LabelShortCap, woken.ToCommaList(true)).ToString();

    public static Command_Action Command(Building host, StoneSide side, string precept)
    {
        var command = new Command_Action
        {
            defaultLabel = RitualName(side),
            defaultDesc = (side == StoneSide.Light ? "Lumen_Attunement_Desc" : "Lumen_Binding_Desc")
                .Translate(side == StoneSide.Light ? ImplantRules.AttunementCooldownDays : ImplantRules.BindingCooldownDays) +
                (side == StoneSide.Dark && DarkSeedRules.Seed != null ? " " + "Lumen_Binding_SeedNote".Translate().ToString() : ""),
            icon = ContentFinder<Texture2D>.Get(side == StoneSide.Light ? "UI/Icons/Attunement" : "UI/Icons/Binding"),
            action = () => StartRitual(host, precept)
        };
        string reason = Blocked(host, side);
        if (reason != null) command.Disable(reason);
        return command;
    }

    // The hidden ritual precept, added to the primary ideoligion on first use.
    public static Precept_Ritual Ritual(string precept)
    {
        var ideo = Faction.OfPlayer?.ideos?.PrimaryIdeo;
        if (ideo == null) return null;
        var def = DefDatabase<PreceptDef>.GetNamed(precept);
        var ritual = ideo.PreceptsListForReading.OfType<Precept_Ritual>().FirstOrDefault(p => p.def == def);
        if (ritual != null) return ritual;
        ritual = (Precept_Ritual)PreceptMaker.MakePrecept(def);
        ideo.AddPrecept(ritual, init: true, fillWith: def.ritualPatternBase);
        return ritual;
    }

    public static void StartRitual(Building host, string precept)
    {
        var ritual = Ritual(precept);
        if (ritual == null) return;
        string blocked = ritual.behavior.CanStartRitualNow(host, ritual);
        if (blocked != null) Messages.Message(blocked, host, MessageTypeDefOf.RejectInput, false);
        else ritual.ShowRitualBeginWindow(host);
    }

    // Without Ideology: pick a recipient, then an attuner, and order the job at the circle.
    public static Command_Action JobCommand(Building_LumenCircle circle) => CircleJobs.Command(circle, "Lumen_Attunement_JobLabel".Translate(),
        "Lumen_Attunement_JobDesc".Translate(JobTicks / GenDate.TicksPerHour, ImplantRules.AttunementCooldownDays),
        ContentFinder<Texture2D>.Get("UI/Icons/Attunement"), DefDatabase<JobDef>.GetNamed("KM_AttuneAtCircle"),
        () => Recipients(circle.Map, StoneSide.Light), Blocked(circle, StoneSide.Light));
}

// For add-ons: the circle command that picks a recipient, then an attuner, and orders a JobDriver_CircleSession job.
public static class CircleJobs
{
    // blocked is the reason the command is disabled, or null. recipients is read when the command is clicked.
    public static Command_Action Command(Building_LumenCircle circle, string label, string description, Texture2D icon, JobDef job,
        Func<IEnumerable<Pawn>> recipients, string blocked)
    {
        var command = new Command_Action
        {
            defaultLabel = label,
            defaultDesc = description,
            icon = icon,
            action = () => Find.WindowStack.Add(new FloatMenu(recipients().Select(recipient =>
                new FloatMenuOption(recipient.LabelShortCap, () => ChooseAttuner(circle, recipient, job))).ToList()))
        };
        if (blocked != null) command.Disable(blocked);
        return command;
    }

    private static void ChooseAttuner(Building_LumenCircle circle, Pawn recipient, JobDef job)
    {
        var options = circle.Map.mapPawns.FreeColonistsSpawned
            .Where(p => p != recipient && !p.Downed && !p.WorkTagIsDisabled(WorkTags.Caring) && p.CanReach(recipient, PathEndMode.Touch, Danger.Deadly))
            .Select(attuner => new FloatMenuOption("Lumen_Attunement_AttunerOption".Translate(attuner.LabelShortCap, SkillDefOf.Medicine.LabelCap, attuner.skills.GetSkill(SkillDefOf.Medicine).Level), () =>
                attuner.jobs.TryTakeOrderedJob(JobMaker.MakeJob(job, circle, recipient, circle.Position))))
            .ToList();
        if (options.Count == 0) Messages.Message("Lumen_Attunement_NoAttuner".Translate(recipient.LabelShort), circle, MessageTypeDefOf.RejectInput, false);
        else Find.WindowStack.Add(new FloatMenu(options));
    }
}

// Per map and per ritual. Separate from the Lumenstone ritual and Crystallize.
public class AttunementState : MapComponent
{
    public readonly SettlementCooldown Attunement = new("nextAttunementTick", "Lumen_Cooldown_Attunement", () => ImplantRules.AttunementCooldownDays);
    public readonly SettlementCooldown Binding = new("nextBindingTick", "Lumen_Cooldown_Binding", () => ImplantRules.BindingCooldownDays);
    public AttunementState(Map map) : base(map) { }

    public SettlementCooldown For(StoneSide side) => side == StoneSide.Light ? Attunement : Binding;

    public override void ExposeData()
    {
        Attunement.ExposeData();
        Binding.ExposeData();
    }
}

// A colonist, prisoner or slave with at least one dormant part of the ritual's side.
public class RitualRoleAttunementRecipient : RitualRole
{
    public StoneSide side;

    public override bool AppliesToRole(Precept_Role role, out string reason, Precept_Ritual ritual = null, Pawn p = null, bool skipReason = false)
    {
        reason = null;
        return false;
    }

    public override bool AppliesToPawn(Pawn p, out string reason, TargetInfo selectedTarget, LordJob_Ritual ritual = null,
        RitualRoleAssignments assignments = null, Precept_Ritual precept = null, bool skipReason = false)
    {
        reason = null;
        if (!AppliesIfChild(p, out reason, skipReason)) return false;
        if (!AttunementRules.CanReceive(p, side))
        {
            reason = skipReason ? null : (side == StoneSide.Light ? "Lumen_Attunement_RecipientRole" : "Lumen_Binding_RecipientRole").Translate().ToString();
            return false;
        }
        var attuner = ritual != null ? ritual.PawnWithRole("attuner") : assignments?.FirstAssignedPawn("attuner");
        if (attuner == p)
        {
            reason = skipReason ? null : "Lumen_Attunement_NotAttuner".Translate().ToString();
            return false;
        }
        return true;
    }
}

// For add-ons: the start check and prisoner handling of a ritual at a Lumen circle or altar with roles "recipient" and "attuner".
// An add-on subclasses it, names its blocking reason (AddonCooldown.Blocked covers host and cooldown) and starts its cooldown in its outcome worker.
public abstract class RitualBehaviorWorker_SettlementCooldown : RitualBehaviorWorker
{
    protected RitualBehaviorWorker_SettlementCooldown() { }
    protected RitualBehaviorWorker_SettlementCooldown(RitualBehaviorDef def) : base(def) { }

    // Null when the ritual can start at this host.
    protected abstract string BlockedReason(Thing host);

    public override string CanStartRitualNow(TargetInfo target, Precept_Ritual ritual, Pawn selectedPawn = null,
        Dictionary<string, Pawn> forcedForRole = null) =>
        BlockedReason(target.Thing) ?? base.CanStartRitualNow(target, ritual, selectedPawn, forcedForRole);

    public override void Cleanup(LordJob_Ritual ritual)
    {
        base.Cleanup(ritual);
        // Lord.Cleanup releases pawns between Cleanup and PostCleanup, and a released prisoner picks its next job then.
        // The grace must already be set, or a prisoner near the map edge starts escaping (as vanilla's Trial avoids).
        var recipient = ritual.PawnWithRole("recipient");
        if (recipient != null && !recipient.Dead && recipient.IsPrisonerOfColony) recipient.guest.WaitInsteadOfEscapingFor(1250);
    }

    public override void PostCleanup(LordJob_Ritual ritual)
    {
        base.PostCleanup(ritual);
        // A prisoner left on the circle or altar goes back to bed.
        var recipient = ritual.PawnWithRole("recipient");
        var attuner = ritual.PawnWithRole("attuner");
        if (recipient == null || recipient.Dead || !recipient.IsPrisonerOfColony || attuner == null) return;
        WorkGiver_Warden_TakeToBed.TryTakePrisonerToBed(recipient, attuner);
    }
}

public class RitualBehaviorWorker_Attunement : RitualBehaviorWorker_SettlementCooldown
{
    public RitualBehaviorWorker_Attunement() { }
    public RitualBehaviorWorker_Attunement(RitualBehaviorDef def) : base(def) { }

    public StoneSide Side => def.roles.OfType<RitualRoleAttunementRecipient>().First().side;

    protected override string BlockedReason(Thing host) => AttunementRules.Blocked(host, Side);
}

public class RitualOutcomeEffectWorker_Attunement : RitualOutcomeEffectWorker_FromQuality
{
    public RitualOutcomeEffectWorker_Attunement() { }
    public RitualOutcomeEffectWorker_Attunement(RitualOutcomeEffectDef def) : base(def) { }
    public override bool SupportsAttachableOutcomeEffect => false;

    protected override void ApplyExtraOutcome(Dictionary<Pawn, int> totalPresence, LordJob_Ritual jobRitual,
        RitualOutcomePossibility outcome, out string extraOutcomeDesc, ref LookTargets letterLookTargets)
    {
        extraOutcomeDesc = null;
        var recipient = jobRitual.PawnWithRole("recipient");
        if (recipient == null || jobRitual.Ritual?.behavior is not RitualBehaviorWorker_Attunement worker) return;
        var side = worker.Side;
        // positivityIndex is the number of parts woken: -1 poor, then 1, 2 and 3. Only exceptional spares the sickness.
        int count = Mathf.Max(0, outcome.positivityIndex);
        var woken = AttunementRules.Activate(recipient, side, count, outcome.positivityIndex < 3, out bool counted);
        extraOutcomeDesc = AttunementRules.Describe(recipient, woken);
        if (!counted) return;
        MapState.Of<AttunementState>(jobRitual.Map).For(side).Start();
        float days = side == StoneSide.Light ? ImplantRules.AttunementCooldownDays : ImplantRules.BindingCooldownDays;
        extraOutcomeDesc += " " + (side == StoneSide.Light ? "Lumen_Attunement_Recovers" : "Lumen_Binding_Recovers").Translate(days);
    }
}

// For add-ons: the circle job without Ideology. A colonist or slave who can walk goes onto the circle themselves; prisoners and downed
// pawns are carried. The recipient is held there while the worker spends SessionTicks, then Complete runs.
// Targets: A the circle, B the recipient pawn, C the circle cell. An add-on subclasses it, points its JobDef's driverClass at the
// subclass and orders it with CircleJobs.Command.
public abstract class JobDriver_CircleSession : JobDriver
{
    private const TargetIndex CircleIndex = TargetIndex.A, RecipientIndex = TargetIndex.B, CellIndex = TargetIndex.C;
    protected Thing Circle => job.GetTarget(CircleIndex).Thing;
    protected Pawn Recipient => (Pawn)job.GetTarget(RecipientIndex).Thing;
    protected abstract int SessionTicks { get; }
    protected abstract SettlementCooldown Cooldown { get; }
    protected abstract bool CanReceive(Pawn recipient);
    // Applies the effect and starts the cooldown. Returns the message to show.
    protected abstract string Complete();
    private bool Walks => !Recipient.Downed && !Recipient.IsPrisonerOfColony && Recipient.CanReach(Circle.Position, PathEndMode.OnCell, Danger.Deadly);

    public override bool TryMakePreToilReservations(bool errorOnFailed) =>
        pawn.Reserve(Recipient, job, 1, -1, null, errorOnFailed) && pawn.Reserve(Circle, job, 1, -1, null, errorOnFailed);

    protected override IEnumerable<Toil> MakeNewToils()
    {
        this.FailOnDespawnedOrNull(CircleIndex);
        this.FailOnDestroyedOrNull(RecipientIndex);
        this.FailOnAggroMentalStateAndHostile(RecipientIndex);
        this.FailOn(() => !CanReceive(Recipient));
        // Another attuner may finish first and start the cooldown while this job is under way.
        this.FailOn(() => !Cooldown.Ready);
        var attune = Toils_General.Wait(SessionTicks).WithProgressBarToilDelay(CircleIndex)
            .FailOn(() => Recipient.Position != Circle.Position);
        var carry = Toils_Goto.GotoThing(RecipientIndex, PathEndMode.OnCell).FailOnSomeonePhysicallyInteracting(RecipientIndex);
        var hold = Toils_General.Do(() => Recipient.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_MaintainPosture, SessionTicks + 600), JobCondition.InterruptForced));
        yield return Toils_Jump.JumpIf(attune, () => Recipient.Position == Circle.Position && pawn.Position == Circle.InteractionCell);
        yield return Toils_Jump.JumpIf(carry, () => !Walks);
        yield return Toils_General.Do(() => Recipient.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, Circle.Position), JobCondition.InterruptForced));
        var arrive = ToilMaker.MakeToil("WaitForRecipient");
        arrive.defaultCompleteMode = ToilCompleteMode.Never;
        arrive.tickAction = () => { if (Recipient.Position == Circle.Position) ReadyForNextToil(); };
        yield return arrive.FailOn(() => Recipient.Position != Circle.Position && Recipient.CurJobDef != JobDefOf.Goto);
        yield return Toils_Jump.Jump(hold);
        yield return carry;
        yield return Toils_Haul.StartCarryThing(RecipientIndex);
        yield return Toils_Goto.GotoCell(CellIndex, PathEndMode.OnCell);
        yield return Toils_Haul.PlaceHauledThingInCell(CellIndex, null, storageMode: false);
        yield return hold;
        yield return Toils_Goto.GotoCell(Circle.InteractionCell, PathEndMode.OnCell);
        yield return attune;
        yield return Toils_General.Do(() =>
        {
            string message = Complete();
            Recipient.jobs.EndCurrentJob(JobCondition.Succeeded);
            Messages.Message(message, Recipient, MessageTypeDefOf.PositiveEvent);
        });
    }
}

// Without Ideology: bring the recipient onto the circle, keep them there and attune for four hours.
public class JobDriver_AttuneAtCircle : JobDriver_CircleSession
{
    private AttunementState State => MapState.Of<AttunementState>(Circle.Map);
    protected override int SessionTicks => AttunementRules.JobTicks;
    protected override SettlementCooldown Cooldown => State.Attunement;
    protected override bool CanReceive(Pawn recipient) => AttunementRules.CanReceive(recipient, StoneSide.Light);

    protected override string Complete()
    {
        var woken = AttunementRules.Activate(Recipient, StoneSide.Light, 1, true, out _);
        State.Attunement.Start();
        return AttunementRules.Describe(Recipient, woken);
    }
}
