using Content.Server.Screens.Components;
using Content.Shared.AlertLevel;
using Content.Shared._DV.Screens;
using Content.Shared.DeviceNetwork.Events;
using Content.Shared.Station;
using Content.Shared.Station.Systems;
using Robust.Shared.Timing;

namespace Content.Server._DV.Screens;

public sealed partial class DVScreenSystem : DVSharedScreenSystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private StationSystem _station = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<DVScreenComponent, DeviceNetworkPacketEvent<DVScreenPayload>>(OnPacket);
        SubscribeLocalEvent<AlertLevelChangedEvent>(OnAlertLevelChanged);
    }

    private void OnPacket(Entity<DVScreenComponent> ent, ref DeviceNetworkPacketEvent<DVScreenPayload> args)
    {
        var data = args.Data;
        // es change
        if (data.Time is { } timer)
            OnTimerPacket(ent, timer);
        if (data.ShuttleMap != null)
            OnShuttlePacket(ent, data);
        if (data.Line1 != null || data.Line2 != null)
            OnTextPacket(ent, data.Line1 ?? string.Empty, data.Line2 ?? string.Empty);
        if (data.ShowBorders is { } showBorders)
            OnBordersPacket(ent, showBorders);
        if (data.Content is { } content)
            OnContentPacket(ent, content);
    }

    // es change
    private void OnTimerPacket(Entity<DVScreenComponent> ent, TimeSpan time)
    {
        ent.Comp.TargetTime = _timing.CurTime + time;
        Dirty(ent);
        UpdateVisuals(ent);
    }

    private void OnShuttlePacket(Entity<DVScreenComponent> ent, DVScreenPayload data)
    {
        var xform = Transform(ent);

        var shuttleMap = data.ShuttleMap;
        var source = data.SourceMap;
        var dest = data.DestMap;
        var screenIsAtDestination = data.Docked;
        TimeSpan? duration;

        switch (xform.MapUid)
        {
            // sometimes the timer transforms on FTL shuttles have a hyperspace mapuid, so matching by grid works as a fallback.
            case var local when local == shuttleMap || xform.GridUid == shuttleMap:
                duration = data.ShuttleTime;
                break;
            case var origin when origin == source:
                duration = data.SourceTime;
                break;
            case var remote when remote == dest:
                duration = data.DestTime;
                screenIsAtDestination = false;
                break;
            default:
                return;
        }

        if (duration == null)
            return;

        ent.Comp.ScreenIsAtDestination = screenIsAtDestination;
        ent.Comp.TargetTime = _timing.CurTime + duration.Value;
        Dirty(ent);
        UpdateVisuals(ent);
    }

    private void OnTextPacket(Entity<DVScreenComponent> ent, string line1, string line2)
    {
        ent.Comp.Line1 = line1;
        ent.Comp.Line2 = line2;

        Dirty(ent);
        UpdateVisuals(ent);
    }

    private void OnBordersPacket(Entity<DVScreenComponent> ent, bool showBorders)
    {
        ent.Comp.ShowAlertBorder = showBorders;

        Dirty(ent);
        UpdateVisuals(ent);
    }

    private void OnContentPacket(Entity<DVScreenComponent> ent, DVScreenContent content)
    {
        ent.Comp.Content = content;

        Dirty(ent);
        UpdateVisuals(ent);
    }

    private void OnAlertLevelChanged(ref AlertLevelChangedEvent ev)
    {
        var query = EntityQueryEnumerator<DVScreenComponent>();
        while (query.MoveNext(out var uid, out var screen))
        {
            if (_station.GetOwningStation(uid) != ev.Station)
                continue;

            screen.AlertLevel = ev.AlertLevel;
            Dirty(uid, screen);
            UpdateVisuals((uid, screen));
        }
    }
}
