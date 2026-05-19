using System.Reflection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using Test.Scripts.Cards;
using Test.Scripts.Relics;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Test.Scripts;

[ModInitializer(nameof(Init))]
public class Entry
{
    public const string ModId = "hello";
    public static readonly Logger Logger = RitsuLibFramework.CreateLogger(ModId);

    public static void Init()
    {
        var assembly = Assembly.GetExecutingAssembly();
        RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger);
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);

        RitsuLibFramework.SubscribeLifecycle<CombatStartingEvent>(evt =>
        {
            var combatState = evt.CombatState;
            if (combatState == null) return;

            foreach (var player in combatState.Players)
            {
                if (player.GetRelic<WinRelic>() == null) continue;

                var card = combatState.CreateCard<WinCard>(player);
                CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, addedByPlayer: true);
            }
        });

        Log.Info("Mod initialized!");
    }
}
