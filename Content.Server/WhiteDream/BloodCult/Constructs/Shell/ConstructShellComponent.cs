// SPDX-License-Identifier: AGPL-3.0-or-later
// Blood Cult: ported from WWhiteDreamProject/wwdpublic. See Content.Shared/WhiteDream/BloodCult/ATTRIBUTION.md

using Content.Shared.Containers.ItemSlots;
using Content.Trauma.Common.RadialSelector;

namespace Content.Server.WhiteDream.BloodCult.Constructs.Shell;

[RegisterComponent]
[ComponentProtoName("WhiteDreamConstructShell")]
public sealed partial class ConstructShellComponent : Component
{
    [DataField(required: true)]
    public ItemSlot ShardSlot = new();

    public readonly string ShardSlotId = "Shard";

    [DataField]
    public List<RadialSelectorEntry> Constructs = new()
    {
        new() { Prototype = "WhiteDreamConstructJuggernaut", },
        new() { Prototype = "WhiteDreamConstructArtificer", },
        new() { Prototype = "WhiteDreamConstructWraith", }
    };

    [DataField]
    public List<RadialSelectorEntry> PurifiedConstructs = new()
    {
        new() { Prototype = "WhiteDreamConstructJuggernautHoly", },
        new() { Prototype = "WhiteDreamConstructArtificerHoly", },
        new() { Prototype = "WhiteDreamConstructWraithHoly", }
    };
}
