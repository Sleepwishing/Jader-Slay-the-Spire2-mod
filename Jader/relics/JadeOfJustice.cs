using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace Jader.Relics;

[Pool(typeof(EventRelicPool))]
public class JadeOfJustice : CustomRelicModel
{
	    // 小图标（原版85x85）
    public override string PackedIconPath => $"res://Jader/images/relics/JadeOfJustice.png";
    // 轮廓图标（原版85x85）
    protected override string PackedIconOutlinePath => $"res://Jader/images/relics/JadeOfJustice.png";
    // 大图标（原版256x256）
    protected override string BigIconPath => $"res://Jader/images/relics/JadeOfJustice.png";
    public override RelicRarity Rarity => RelicRarity.Event;

	protected override IEnumerable<DynamicVar> CanonicalVars => 
	[new PowerVar<StrengthPower>(1m)];

	protected override IEnumerable<IHoverTip> ExtraHoverTips => 
	[HoverTipFactory.FromPower<StrengthPower>()];

	public override async Task AfterRoomEntered(AbstractRoom room)
	{
		if (room is CombatRoom)
		{
			await PowerCmd.Apply<StrengthPower>(base.Owner.Creature, base.DynamicVars.Strength.BaseValue, null, null);
		}
	}
}