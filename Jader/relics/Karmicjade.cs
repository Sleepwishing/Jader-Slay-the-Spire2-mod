using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.RelicPools;
using Jader.Scripts;


namespace Jader.Relics;
[Pool(typeof(EventRelicPool))]
public class Karmicjade : CustomRelicModel
{
        // 小图标（原版85x85）
    public override string PackedIconPath => $"res://Jader/images/relics/Karmicjade.png";
    // 轮廓图标（原版85x85）
    protected override string PackedIconOutlinePath => $"res://Jader/images/relics/Karmicjade.png";
    // 大图标（原版256x256）
    protected override string BigIconPath => $"res://Jader/images/relics/Karmicjade.png";
    public override RelicRarity Rarity => RelicRarity.Ancient;

	public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, CombatState combatState)	{
		if (player != base.Owner)
		{
			return;
		}
        List<CardModel> cards = CardFactory.GetDistinctForCombat(base.Owner, from c in ModelDb.CardPool<TokenCardPool>().GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint)
        where c.Tags.Contains(JadeTag.Jade)
        select c, 1, base.Owner.RunState.Rng.CombatCardGeneration).ToList();
		
		foreach (CardModel item in cards)
        {
            await CardPileCmd.AddGeneratedCardToCombat(item, PileType.Hand, addedByPlayer: true);
        }
		
	}
}
