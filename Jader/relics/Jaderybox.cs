using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Jader.Relics;

[Pool(typeof(EventRelicPool))]
public class Jaderybox : CustomRelicModel
{
        // 小图标（原版85x85）
    public override string PackedIconPath => $"res://Jader/images/relics/Jaderybox.png";
    // 轮廓图标（原版85x85）
    protected override string PackedIconOutlinePath => $"res://Jader/images/relics/Jaderybox.png";
    // 大图标（原版256x256）
    protected override string BigIconPath => $"res://Jader/images/relics/Jaderybox.png";
    public override RelicRarity Rarity => RelicRarity.Ancient;
	
    public override bool HasUponPickupEffect => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2)];

	protected override IEnumerable<IHoverTip> ExtraHoverTips => 
    [HoverTipFactory.ForEnergy(this),
     HoverTipFactory.FromCard<Debt>(),
     HoverTipFactory.FromCard<Greed>()];

	public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
	{
		if (side == base.Owner.Creature.Side)
		{
			Flash();
			await PlayerCmd.GainEnergy(base.DynamicVars.Energy.BaseValue, base.Owner);
		}
	}
    public override async Task AfterObtained()
	{
		List<CardModel> list = 
        [
            base.Owner.RunState.CreateCard<Debt>(base.Owner),
            base.Owner.RunState.CreateCard<Greed>(base.Owner),
        ];
        await CardPileCmd.Add(list, PileType.Deck);
	}
}
