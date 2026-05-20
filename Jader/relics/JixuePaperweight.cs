using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace Jader.Relics;

[Pool(typeof(EventRelicPool))]
public class JixuePaperweight : CustomRelicModel
{
	    // 小图标（原版85x85）
    public override string PackedIconPath => $"res://Jader/images/relics/JixuePaperweight.png";
    // 轮廓图标（原版85x85）
    protected override string PackedIconOutlinePath => $"res://Jader/images/relics/JixuePaperweight.png";
    // 大图标（原版256x256）
    protected override string BigIconPath => $"res://Jader/images/relics/JixuePaperweight.png";
	public override RelicRarity Rarity => RelicRarity.Event;

	public override bool HasUponPickupEffect => true;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
     [new MaxHpVar(2m)];

	public override async Task AfterObtained()
	{
		await CreatureCmd.GainMaxHp(base.Owner.Creature, base.DynamicVars.MaxHp.BaseValue);
	}
}