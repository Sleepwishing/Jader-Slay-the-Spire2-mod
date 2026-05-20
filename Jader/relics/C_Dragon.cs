using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models;

namespace Jader.Relics;

[Pool(typeof(EventRelicPool))]
public class C_Dragon : CustomRelicModel
{
	    // 小图标（原版85x85）
    public override string PackedIconPath => $"res://Jader/images/relics/C_Dragon.png";
    // 轮廓图标（原版85x85）
    protected override string PackedIconOutlinePath => $"res://Jader/images/relics/C_Dragon.png";
    // 大图标（原版256x256）
    protected override string BigIconPath => $"res://Jader/images/relics/C_Dragon.png";
    public override RelicRarity Rarity => RelicRarity.Event;

	protected override IEnumerable<DynamicVar> CanonicalVars => 
	[
		new PowerVar<StrengthPower>(3m),
        new PowerVar<ThornsPower>(6m)
	];
	protected override IEnumerable<IHoverTip> ExtraHoverTips => 
	[
		(HoverTipFactory.FromPower<StrengthPower>()),
		(HoverTipFactory.FromPower<ThornsPower>())
	];
    public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
	{
		if (potion.Owner == base.Owner && CombatManager.Instance.IsInProgress)
		{
			Flash();
			await PowerCmd.Apply<ReptileTrinketPower>(base.Owner.Creature, base.DynamicVars.Strength.BaseValue, base.Owner.Creature, null);
            await PowerCmd.Apply<ThornsPower>(base.Owner.Creature, base.DynamicVars["ThornsPower"].BaseValue, base.Owner.Creature, null);
		}
	}
}
