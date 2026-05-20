using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using Jader.Scripts;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Dushan : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Dushan.png";

    private const string _powerKey = "Power";
	protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new DamageVar(4, ValueProp.Move),
         new BlockVar(3, ValueProp.Move),
         new DynamicVar("Power", 1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipFactory.FromPower<WeakPower>(),
		HoverTipFactory.FromPower<VulnerablePower>()
	];


	protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };

	public Dushan()
		: base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, true)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
	{
		ArgumentNullException.ThrowIfNull(play.Target, "play.Target");
		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this) 
            .Targeting(play.Target)  
            .Execute(ctx);

		await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, play);
        int amount = base.DynamicVars["Power"].IntValue;
		await PowerCmd.Apply<WeakPower>(play.Target, amount, base.Owner.Creature, this);
		await PowerCmd.Apply<VulnerablePower>(play.Target, amount, base.Owner.Creature, this);
	}
	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(2);
		DynamicVars.Block.UpgradeValueBy(1);
        DynamicVars["Power"].UpgradeValueBy(1m);
	}
}
