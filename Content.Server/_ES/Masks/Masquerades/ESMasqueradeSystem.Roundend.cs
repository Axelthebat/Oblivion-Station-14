using System.Linq;
using Content.Server.GameTicking;
using Content.Shared.GameTicking.Components;
using Content.Shared.GameTicking;

namespace Content.Server._ES.Masks.Masquerades;

public sealed partial class ESMasqueradeSystem
{
    [Dependency] private ILocalizationManager _loc = default!;

    protected override void AppendRoundEndText(Entity<ESMasqueradeRuleComponent> rule, ref RoundEndTextAppendEvent ev)
    {
        if (rule.Comp.Masquerade is not { } masquerade)
            return;

        ev.AddLine(
            Loc.GetString(
                "es-roundend-masquerade-reveal",
                ("masquerade", masquerade.LocName(_loc)),
                ("description", masquerade.LocDescription(_loc))
                )
            );

        // I just want like, a couple blanks.
        ev.AddLine(string.Empty);
        ev.AddLine(string.Empty);
    }
}
