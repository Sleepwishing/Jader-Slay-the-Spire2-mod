using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;

using Jader.Scripts;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Charoite : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Charoite.png";

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [(HoverTipFactory.Static(StaticHoverTip.SummonDynamic, base.DynamicVars.Summon)),
      HoverTipFactory.FromPower<DoomPower>()
    ];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => 
	[
		new SummonVar(10m),
        new PowerVar<DoomPower>(20m)
    ];

	public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    public Charoite()
		: base(1, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
	{
	}
    	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
		await OstyCmd.Summon(choiceContext, base.Owner, base.DynamicVars.Summon.BaseValue, this);
        foreach (Creature hittableEnemy in base.CombatState.HittableEnemies)
		{
			await PowerCmd.Apply<DoomPower>(hittableEnemy, base.DynamicVars.Doom.BaseValue, base.Owner.Creature, this);
		}
	}

	protected override void OnUpgrade()
	{
		base.DynamicVars.Summon.UpgradeValueBy(6m);
        base.DynamicVars.Doom.UpgradeValueBy(6m);
	}
}