using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Test.Scripts.Cards;

[RegisterCard(typeof(ColorlessCardPool))]
public class WinCard : ModCardTemplate
{
    private const int energyCost = 0;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AllEnemies;
    private const bool shouldShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://hello/images/cards/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(77, ValueProp.Move),
        new BlockVar(77, ValueProp.Move),
        new PowerVar<PoisonPower>(77),
        new PowerVar<DoomPower>(77)
    ];

    public WinCard() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 造成77伤害 x7次（对所有敌人）
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(7)
            .FromCard(this)
            .TargetingAllOpponents(base.CombatState!)
            .Execute(choiceContext);

        // 给予所有敌人77层中毒和77层灾厄
        foreach (var enemy in base.CombatState!.Enemies)
        {
            if (enemy.IsAlive)
            {
                await PowerCmd.Apply<PoisonPower>(enemy, DynamicVars["Poison"].BaseValue, base.Owner.Creature, this);
                await PowerCmd.Apply<DoomPower>(enemy, DynamicVars["Doom"].BaseValue, base.Owner.Creature, this);
            }
        }

        // 获得77层格挡
        await CreatureCmd.GainBlock(base.Owner.Creature, DynamicVars.Block, cardPlay);
    }
}
