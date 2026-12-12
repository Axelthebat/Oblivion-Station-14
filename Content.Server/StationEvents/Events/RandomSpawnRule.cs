using Content.Server.Pinpointer;
using Content.Server.Radio.EntitySystems;
using Content.Server.StationEvents.Components;
using Content.Shared._Starlight.Lock;
using Content.Shared.GameTicking.Components;
using Robust.Shared.Utility;

namespace Content.Server.StationEvents.Events;

/// <summary>
/// Handler for events that spawn a given entity at a random tile on the affected station.
/// </summary>
/// <seealso cref="RandomSpawnRuleComponent"/>
public sealed partial class RandomSpawnRule : StationEventSystem<RandomSpawnRuleComponent>
{
    [Dependency] private NavMapSystem _navMap = default!;
    [Dependency] private RadioSystem _radio = default!;

    protected override void Started(Entity<RandomSpawnRuleComponent, GameRuleComponent> ent, ref GameRuleStartedEvent args)
    {
        base.Started(ent, ref args);

        if (Station.TryFindRandomTile(out _, out _, out _, out var coords))
        {
            Sawmill.Info($"Spawning {ent.Comp1.Prototype} at {coords}");
            var spawned = Spawn(ent.Comp1.Prototype, coords);

            if (ent.Comp1.RadioMessage is not { } radioMessage)
                return;

            var location = FormattedMessage.RemoveMarkupOrThrow(_navMap.GetNearestBeaconString(spawned));
            var message = Loc.GetString(radioMessage.Message, ("location", location));

            if (TryComp<DigitalLockComponent>(spawned, out var digitalLock) && digitalLock.Code == string.Empty)
            {
                var code = string.Empty;
                for (var i = 0; i < digitalLock.MaxCodeLength; i++)
                    code += RobustRandom.Next(0, 10).ToString();

                digitalLock.Code = code;
                message += Loc.GetString("dead-drop-code-announcement", ("code", code));
            }

            _radio.SendRadioMessage(spawned, message, radioMessage.Channel, spawned);
        }
    }
}
