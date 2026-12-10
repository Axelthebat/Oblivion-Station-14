using Content.Shared.DeviceNetwork;

namespace Content.Shared._DV.Screens;

/// <summary>
/// Typed replacement for the legacy dictionary <c>NetworkPayload</c> packets sent to DV screens.
/// Optional fields mirror the old DVScreenPackets/ShuttleTimerMasks dictionary keys.
/// </summary>
public partial record struct DVScreenPayload : INetworkPayload
{
    [DataField]
    public string? Line1;

    [DataField]
    public string? Line2;

    [DataField]
    public DVScreenContent? Content;

    [DataField]
    public TimeSpan? Time;

    [DataField]
    public bool? ShowBorders;

    [DataField]
    public EntityUid? ShuttleMap;

    [DataField]
    public EntityUid? SourceMap;

    [DataField]
    public EntityUid? DestMap;

    [DataField]
    public bool Docked;

    [DataField]
    public TimeSpan? ShuttleTime;

    [DataField]
    public TimeSpan? SourceTime;

    [DataField]
    public TimeSpan? DestTime;
}
