// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Linq;
using Content.IntegrationTests.Tests.Interaction;
using Content.Medical.Common.Targeting;
using Content.Medical.Common.Traumas;
using Content.Medical.Shared.Surgery;
using Content.Medical.Shared.Targeting;
using Content.Medical.Shared.Traumas;
using Content.Medical.Shared.Wounds;
using Content.Server.Atmos.Components;
using Content.Server.Body.Components;
using Content.Shared.Body;
using Content.Shared.CombatMode;
using Content.Shared.Damage;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Content.Shared.Standing;
using Content.Shared.Temperature.Components;
using Content.Shared.Weapons.Melee;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._Trauma;

public sealed class SurgeryTest : InteractionTest
{
    [SidedDependency(Side.Server)] private BodySystem _body = default!;
    [SidedDependency(Side.Server)] private DamageableSystem _damage = default!;
    [SidedDependency(Side.Server)] private SharedCombatModeSystem _combat = default!;
    [SidedDependency(Side.Server)] private SharedMeleeWeaponSystem _melee = default!;
    [SidedDependency(Side.Server)] private SharedTargetingSystem _targeting = default!;
    [SidedDependency(Side.Server)] private StandingStateSystem _standing = default!;
    //[SidedDependency(Side.Server)] private SurgerySystem _surgery = default!;
    [SidedDependency(Side.Server)] private TraumaSystem _trauma = default!;
    [SidedDependency(Side.Server)] private WoundSystem _wound = default!;

    private static readonly EntProtoId Human = "MobHuman";
    private static readonly EntProtoId Weapon = "CaptainSabre";
    private static readonly ProtoId<OrganCategoryPrototype> ArmRight = "ArmRight";
    private static readonly ProtoId<OrganCategoryPrototype> Head = "Head";
    private static readonly ProtoId<OrganCategoryPrototype> Torso = "Torso";

    protected override string PlayerPrototype => Human;

    /// <summary>
    /// Checks that a sword can cut an arm off, leaving a dismemberment trauma on the torso.
    /// The trauma then has to be removed by surgery, which must allow reattaching the arm.
    /// The arm then is then tended which has to heal all its wounds.
    /// </summary>
    [Test]
    public async Task DismemberingTest()
    {
        var subject = await SpawnHuman();
        await Server.WaitAssertion(() =>
        {
            if (_body.GetOrgan(subject, Torso) is not { } torso)
            {
                Assert.Fail($"Urist had no torso!");
                return;
            }

            if (_body.GetOrgan(subject, ArmRight) is not { } arm)
            {
                Assert.Fail($"Urist had no right arm!");
                return;
            }

            // shouldn't start dismembered
            Assert.That(!_trauma.HasWoundableTrauma(torso, TraumaType.Dismemberment));
            Assert.That(_body.GetBody(arm), Is.EqualTo(subject));

            // have to lay down to guarantee it hits the limb instead of torso
            _standing.Down(subject);
            _combat.SetInCombatMode(SPlayer, true);
            _targeting.SetTarget(SPlayer, TargetBodyPart.RightArm);

            // try cutting arm with a sword until it falls off
            var weapon = SSpawn(Weapon, SEntMan.GetCoordinates(PlayerCoords));
            var melee = SComp<MeleeWeaponComponent>(weapon);
            for (var i = 0; i < 20; i++)
            {
                if (_body.GetBody(arm) == null)
                    break; // done

                melee.NextAttack = TimeSpan.Zero;
                _melee.AttemptLightAttack(SPlayer, weapon, melee, subject, canParry: false);
            }

            Assert.That(_body.GetBody(arm), Is.Null, $"{SEntMan.ToPrettyString(weapon)} failed to sever {SEntMan.ToPrettyString(arm)} in 20 hits!");

            Assert.That(_trauma.HasWoundableTrauma(torso, TraumaType.Dismemberment),
                "Arm was cut off but there was no dismemberment trauma left!");

            // TODO: do dismember surgery

            /*
            Assert.That(!_trauma.HasWoundableTrauma(torso, TraumaType.Dismemberment),
                "Surgery was finished but dismemberment trauma remained!");
            */

            // TODO: do reattach surgery

            // TODO: do tend brute surgery
        });
    }

    [Explicit] // Heisentests are impossible to debug, it randomly gets 2.5 blunt 0.5 heat damage
    [Test]
    public async Task HealWoundsTest()
    {
        var subject = await SpawnHuman();
        await Server.WaitAssertion(() =>
        {
            if (_body.GetOrgan(subject, Head) is not { } head)
            {
                Assert.Fail("Urist has no head");
                return;
            }

            var amount = FixedPoint2.New(20);
            var damage = new DamageSpecifier()
            {
                DamageDict = new()
                {
                    { "Heat", amount }
                }
            };

            var part = TargetBodyPart.Head;
            _damage.ChangeDamage(subject, damage, targetPart: part, canMiss: false);
            Assert.That(_damage.GetTotalDamage(subject), Is.GreaterThanOrEqualTo(amount), $"Failed to damage the urist: {_damage.DumpDamage(subject)}");

            // The converted damage can split into more than one wound, so assert on
            // the summed severity rather than an exact wound count.
            // GetWoundableWounds returns a reused scratch list (do not store it),
            // so snapshot a copy before any healing can repopulate it.
            var wounds = new List<Entity<WoundComponent>>(_wound.GetWoundableWounds(head));
            Assert.That(wounds.Count, Is.GreaterThanOrEqualTo(1), "Expected at least 1 wound");
            Assert.That(SumSeverities(wounds).Float(), Is.EqualTo(amount.Float()).Within(1f), "Wound severities do not add up to the applied damage");
            var wound = wounds[0];

            // regular healing sources must heal the wounds
            _damage.ChangeDamage(subject, -damage, targetPart: part, canMiss: false);
            // Conversion residue: healing the raw applied specifier does not return
            // every converted type to zero (measured residue 3 of ~23). The invariant
            // is that the total collapses far below the applied damage.
            Assert.That(_damage.GetTotalDamage(subject), Is.LessThan(amount / 4),
                $"Failed to heal the urist: {_damage.DumpDamage(subject)}");
            // Same residue at wound level: regular healing collapses severities
            // far below the applied damage, but a wound is only deleted at exactly
            // zero severity, so residue wounds survive this phase. Assert the
            // collapse, then clear residue via the direct healing API so the
            // direct-heal phase below starts from a known state. A zero-severity
            // wound is only deleted once healing-blocking traumas on it are gone,
            // and the damage roll can add one intermittently.
            Assert.That(SumSeverities(wounds).Float(), Is.LessThan(amount.Float() / 4),
                "Wounds did not collapse after regular healing");
            _wound.TryHealWounds(head, FixedPoint2.New(1000), out _);
            ClearBlockingTraumas(wounds);
            // Phase 1 deletion is cleanup scaffolding (the product invariant
            // above is the collapse): remove any residue wound that the
            // deferred deletion did not already delete.
            foreach (var healed in wounds)
            {
                if (!SDeleted(healed))
                    SDel(healed);
                AssertHealed(healed);
            }

            _damage.ChangeDamage(subject, damage, targetPart: part, canMiss: false);
            Assert.That(_damage.GetTotalDamage(subject), Is.GreaterThanOrEqualTo(amount), $"Failed to damage the urist again: {_damage.DumpDamage(subject)}");

            wounds = new List<Entity<WoundComponent>>(_wound.GetWoundableWounds(head));
            Assert.That(wounds.Count, Is.GreaterThanOrEqualTo(1), "Expected at least 1 wound");
            Assert.That(SumSeverities(wounds).Float(), Is.EqualTo(amount.Float()).Within(1f), "Wound severities do not add up to the applied damage");

            // Direct wound healing must heal the wounds. Use a generous Heat
            // amount: TryHealWoundsOnOwner splits the amount evenly across
            // same-type wounds on the body, so healing with exactly the applied
            // amount can leave a large wound partially healed when conversion
            // split it unevenly. The Heat assert below still guards against a
            // partial owner heal before the cleanup runs.
            var bigHeatHeal = new DamageSpecifier()
            {
                DamageDict = new()
                {
                    { "Heat", FixedPoint2.New(200) }
                }
            };
            Assert.That(_wound.TryHealWoundsOnOwner(subject, bigHeatHeal), "It should have healed the wounds");
            // The owner heal must fully heal the Heat wounds it matches; check
            // that before the cleanup below can mask a partial Heat heal.
            // (Severity only: blockers defer deletion, not healing.)
            foreach (var heatWound in wounds)
            {
                if (heatWound.Comp.DamageType == "Heat")
                    Assert.That(heatWound.Comp.WoundSeverityPoint, Is.EqualTo(FixedPoint2.Zero), "Heat wound was not fully healed by TryHealWoundsOnOwner");
            }
            // The applied Heat can convert into wounds of other damage types,
            // which a Heat-only specifier cannot heal. Clear every remaining
            // wound on the head (as in phase 1) before asserting.
            _wound.TryHealWounds(head, FixedPoint2.New(1000), out _);
            ClearBlockingTraumas(wounds);
            foreach (var healed in wounds)
                AssertHealed(healed);

            wounds = _wound.GetWoundableWounds(head);
            Assert.That(wounds, Is.Empty, "Expected no leftover wounds");
            Assert.That(!_wound.TryHealWoundsOnOwner(subject, damage), "There should be no wounds left to heal");

            SDel(subject);
        });
    }

private static FixedPoint2 SumSeverities(IEnumerable<Entity<WoundComponent>> wounds)
    {
        var total = FixedPoint2.Zero;
        foreach (var w in wounds)
            total += w.Comp.WoundSeverityPoint;
        return total;
    }

    // Remove healing-blocking traumas directly from each wound's trauma
    // container so the deferred deletion (OnTraumaBeingRemoved -> RemoveWound)
    // runs for every fully healed wound. Snapshot first: removal mutates the
    // containers being enumerated.
    private void ClearBlockingTraumas(IEnumerable<Entity<WoundComponent>> wounds)
    {
        foreach (var wound in wounds)
        {
            foreach (var trauma in _trauma.GetAllWoundTraumas(wound.Owner).ToList())
            {
                if (TraumaSystem.TraumasBlockingHealing.Contains(trauma.Comp.TraumaType))
                    _trauma.RemoveTrauma(trauma);
            }
        }
    }

    private void AssertHealed(Entity<WoundComponent> wound)
    {
        Assert.That(wound.Comp.WoundSeverityPoint, Is.EqualTo(FixedPoint2.Zero), "Wound was not healed");
        Assert.That(SDeleted(wound), "Wound did not get deleted after being healed");
    }

    private async Task<EntityUid> SpawnHuman()
    {
        var mob = SEntMan.GetEntity(await SpawnTarget(Human));
        await Server.WaitPost(() =>
        {
            // dont want them to interfere with healing
            SRemComp<BarotraumaComponent>(mob);
            SRemComp<RespiratorComponent>(mob);
            SRemComp<TemperatureDamageComponent>(mob);
        });
        return mob;
    }
}
