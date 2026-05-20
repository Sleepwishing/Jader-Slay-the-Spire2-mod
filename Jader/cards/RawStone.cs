using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using Jader.Scripts;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class RawStone : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/RawStone.png";

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4, ValueProp.Move), new BlockVar(3, ValueProp.Move)];



	protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Rock };

	public RawStone()
		: base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, true)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
	{
		ArgumentNullException.ThrowIfNull(play.Target, "play.Target");
		await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
			.FromCard(this) 
            .Targeting(play.Target) 
			.WithHitFx("vfx/vfx_rock_shatter", null, "blunt_attack.mp3")
            .Execute(ctx);

		await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, play);
	}
	public static async Task<IEnumerable<CardModel>> CreateInHand(Player owner, int count, CombatState combatState)
    {
        if (count <= 0 || CombatManager.Instance.IsOverOrEnding)
        {
            return Array.Empty<CardModel>();
        }

        List<CardModel> stones = new List<CardModel>();
        for (int i = 0; i < count; i++)
        {
            stones.Add(combatState.CreateCard<RawStone>(owner));
        }

        await CardPileCmd.AddGeneratedCardsToCombat(stones, PileType.Hand, addedByPlayer: true);
        
        return stones;
    }

	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(3);
		DynamicVars.Block.UpgradeValueBy(2);
	}
}
