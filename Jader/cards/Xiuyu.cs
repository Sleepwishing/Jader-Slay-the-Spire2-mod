using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Jader.Scripts;
using MegaCrit.Sts2.Core.Models.CardPools;


namespace Jader.cards;

[Pool(typeof(TokenCardPool))]

public class Xiuyu : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Xiuyu.png";
	protected override IEnumerable<DynamicVar> CanonicalVars => 
	[
		new PowerVar<StrengthPower>(6m),
		new PowerVar<DexterityPower>(6m)
	];

	protected override IEnumerable<IHoverTip> ExtraHoverTips => 
	[
		HoverTipFactory.FromPower<StrengthPower>(),
		HoverTipFactory.FromPower<DexterityPower>()
	];

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };

	protected override IEnumerable<string> ExtraRunAssetPaths => NGroundFireVfx.AssetPaths;

	public Xiuyu()
		: base(3, CardType.Power, CardRarity.Uncommon, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<StrengthPower>(base.Owner.Creature, base.DynamicVars.Strength.BaseValue, base.Owner.Creature, this);
		await PowerCmd.Apply<DexterityPower>(base.Owner.Creature, base.DynamicVars.Dexterity.BaseValue, base.Owner.Creature, this);
	}


	protected override void OnUpgrade()
	{
		base.DynamicVars.Strength.UpgradeValueBy(3m);	
        base.DynamicVars.Dexterity.UpgradeValueBy(3m);
    }
}
