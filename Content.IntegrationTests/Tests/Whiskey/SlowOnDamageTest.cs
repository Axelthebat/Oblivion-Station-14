// SPDX-FileCopyrightText: 2026 Whiskey Station Contributors
// SPDX-License-Identifier: AGPL-3.0-or-later

#nullable enable
using Content.IntegrationTests.Fixtures;
using Content.Medical.Common.Targeting;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Content.Shared.Movement.Components;
using Content.Shared.Movement.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Whiskey;

[TestFixture]
public sealed class SlowOnDamageTest : GameTest
{
    private static readonly ProtoId<DamageGroupPrototype> GrupoDeDano = "Brute";

    [Test]
    public async Task CurarSoftCritRemoveSlowdownSemRejuvenescimento()
    {
        var pair = Pair;
        var server = Server;
        var mapa = await pair.CreateTestMap();

        EntityUid pessoa = default;
        DamageSpecifier? danoAplicado = null;

        await server.WaitPost(() =>
        {
            pessoa = server.EntMan.SpawnAtPosition("MobHuman", mapa.GridCoords);
            server.System<MovementSpeedModifierSystem>().RefreshMovementSpeedModifiers(pessoa);
        });
        await pair.RunTicksSync(5);

        var movimento = server.EntMan.GetComponent<MovementSpeedModifierComponent>(pessoa);
        var caminhadaBase = movimento.WalkSpeedModifier;
        var corridaBase = movimento.SprintSpeedModifier;
        var dano = new DamageSpecifier(
            server.ProtoMan.Index(GrupoDeDano),
            FixedPoint2.New(100));

        await server.WaitPost(() =>
            server.System<DamageableSystem>().ChangeDamage(
                pessoa,
                dano,
                ignoreResistances: true,
                targetPart: TargetBodyPart.Head,
                canMiss: false));
        await pair.RunTicksSync(2);

        Assert.Multiple(() =>
        {
            // O dano aplicado passa pela conversão médica por tipo e parte do corpo,
            // então o total não é exatamente o valor do grupo (100 Brute vira ~103
            // somando os tipos convertidos). O que importa para este teste é que o
            // dano foi aplicado e o slowdown entrou; a cura abaixo volta ao zero.
            var danoTotal = server.System<DamageableSystem>().GetTotalDamage(pessoa);
            danoAplicado = server.System<DamageableSystem>().GetAllDamage(pessoa);
            Assert.That(danoTotal,
                Is.GreaterThan(FixedPoint2.Zero),
                $"dano total={danoTotal}, detalhe={danoAplicado}");
            Assert.That(movimento.WalkSpeedModifier, Is.LessThan(caminhadaBase));
            Assert.That(movimento.SprintSpeedModifier, Is.LessThan(corridaBase));
        });

        // Cura exatamente o que foi aplicado (ja convertido), nao o -100 do grupo:
        // a conversao medica nao e simetrica para o valor cru do grupo.
        await server.WaitPost(() =>
            server.System<DamageableSystem>().ChangeDamage(
                pessoa,
                -danoAplicado!,
                ignoreResistances: true,
                targetPart: TargetBodyPart.Head,
                canMiss: false));
        await pair.RunTicksSync(2);

        Assert.Multiple(() =>
        {
            Assert.That(server.System<DamageableSystem>().GetTotalDamage(pessoa), Is.EqualTo(FixedPoint2.Zero));
            Assert.That(movimento.WalkSpeedModifier, Is.EqualTo(caminhadaBase).Within(0.001f));
            Assert.That(movimento.SprintSpeedModifier, Is.EqualTo(corridaBase).Within(0.001f));
        });
    }
}
