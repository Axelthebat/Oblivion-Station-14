// SPDX-FileCopyrightText: 2026 Whiskey Station Contributors
// SPDX-License-Identifier: AGPL-3.0-or-later

#nullable enable
using Content.IntegrationTests.Fixtures;
using Content.Medical.Common.Targeting;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Content.Shared.Mobs.Systems;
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
        FixedPoint2 danoTotalAplicado = FixedPoint2.Zero;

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
            // somando os tipos convertidos). O pré-requisito do teste é cair em
            // SoftCrit (100 de dano vital na escada de species_base.yml); sem isso
            // a cura abaixo não exercita a recuperação de SoftCrit. O slowdown
            // começa bem antes (60), então ele sozinho não prova o estado.
            var danoTotal = server.System<DamageableSystem>().GetTotalDamage(pessoa);
            danoAplicado = server.System<DamageableSystem>().GetAllDamage(pessoa);
            danoTotalAplicado = danoTotal;
            Assert.That(server.System<MobStateSystem>().IsSoftCrit(pessoa), Is.True,
                $"esperado SoftCrit apos o dano, dano total={danoTotal}, detalhe={danoAplicado}");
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
            // A conversao por tipo/parte nao e invertivel: curar o specifier
            // aplicado deixa residuo pequeno (medido ~3 de 103). O invariante
            // do teste e: dano cai drasticamente e o slowdown some.
            var danoFinal = server.System<DamageableSystem>().GetTotalDamage(pessoa);
            Assert.That(danoFinal, Is.LessThan(danoTotalAplicado / 10),
                $"dano final={danoFinal} apos curar {danoTotalAplicado} aplicado (detalhe={danoAplicado})");
            Assert.That(movimento.WalkSpeedModifier, Is.EqualTo(caminhadaBase).Within(0.001f));
            Assert.That(movimento.SprintSpeedModifier, Is.EqualTo(corridaBase).Within(0.001f));
        });
    }
}
