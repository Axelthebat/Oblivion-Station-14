using Content.Server._ES.SpawnRegion.Components;
using Content.Server.GameTicking.Rules;
using Content.Shared.EntityTable;
using Content.Shared.GameTicking.Components;
using Content.Shared.GameTicking.Rules;
using Content.Server.Station.Systems;
using Content.Shared.Station.Components;

namespace Content.Server._ES.SpawnRegion;

public sealed partial class ESSpawnRandomRule : GameRuleSystem<ESSpawnRandomRuleComponent>
{
    [Dependency] private EntityTableSystem _entityTable = default!;
    [Dependency] private ESSpawnRegionSystem _spawnRegion = default!;
    [Dependency] private ServerStationSystem _station = default!;

    protected override void Started(EntityUid uid,
        ESSpawnRandomRuleComponent component,
        GameRuleComponent gameRule,
        GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        if (!_station.TryGetRandomStation<StationEventEligibleComponent>(out var station))
            return;

        foreach (var spawn in _entityTable.GetSpawns(component.Table))
        {
            if (!_spawnRegion.TryGetRandomCoords(station.Value.AsNullable(), out var coords, checkPlayerLOS: false, minPlayerDistance: 5f))
                continue;

            SpawnAtPosition(spawn, coords!.Value);
        }
    }
}
