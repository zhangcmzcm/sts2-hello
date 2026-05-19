using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Test.Scripts.Relics;

[RegisterRelic(typeof(SharedRelicPool))]
public class WinRelic : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://hello/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://hello/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://hello/images/relics/{GetType().Name}.png"
    );
}
