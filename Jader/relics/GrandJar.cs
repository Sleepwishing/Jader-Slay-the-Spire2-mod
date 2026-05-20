using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace Jader.Relics;

[Pool(typeof(EventRelicPool))]
public class GrandJar : CustomRelicModel
{
	    // 小图标（原版85x85）
    public override string PackedIconPath => $"res://Jader/images/relics/GrandJar.png";
    // 轮廓图标（原版85x85）
    protected override string PackedIconOutlinePath => $"res://Jader/images/relics/GrandJar.png";
    // 大图标（原版256x256）
    protected override string BigIconPath => $"res://Jader/images/relics/GrandJar.png";
    private const string _potionSlotsKey = "PotionSlots";

    public override RelicRarity Rarity => RelicRarity.Event;

    public override bool HasUponPickupEffect => true;
	protected override IEnumerable<DynamicVar> CanonicalVars => 
	[
		new DynamicVar("PotionSlots", 1m)
	];
	public override bool IsAllowed(IRunState runState)
	{
		return RelicModel.IsBeforeAct3TreasureChest(runState);
	}

    	public override async Task AfterObtained()
	{
		await PlayerCmd.GainMaxPotionCount(base.DynamicVars["PotionSlots"].IntValue, base.Owner);		
	}
    	public override bool ShouldForcePotionReward(Player player, RoomType roomType)
	{
		if (player != base.Owner)
		{
			return false;
		}
		if (!roomType.IsCombatRoom())
		{
			return false;
		}
		return true;
	}
}