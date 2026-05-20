using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models;

namespace Jader.Relics;

[Pool(typeof(EventRelicPool))]
public class ImperialJadeSeal : CustomRelicModel
{
	    // 小图标（原版85x85）
    public override string PackedIconPath => $"res://Jader/images/relics/ImperialJadeSeal.png";
    // 轮廓图标（原版85x85）
    protected override string PackedIconOutlinePath => $"res://Jader/images/relics/ImperialJadeSeal.png";
    // 大图标（原版256x256）
    protected override string BigIconPath => $"res://Jader/images/relics/ImperialJadeSeal.png";
    public override RelicRarity Rarity => RelicRarity.Event;
    public override bool HasUponPickupEffect => true;
	protected override IEnumerable<DynamicVar> CanonicalVars => 
	[
		new CardsVar(1),
		new StringVar("Enchantment", ModelDb.Enchantment<RoyallyApproved>().Title.GetFormattedText())
	];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<RoyallyApproved>();
    public override async Task AfterObtained()
	{
		EnchantmentModel royalStamp = ModelDb.Enchantment<RoyallyApproved>();
		List<CardModel> list = PileType.Deck.GetPile(base.Owner).Cards.Where((CardModel c) => royalStamp.CanEnchant(c)).ToList();
		CardModel cardModel = (await CardSelectCmd.FromDeckForEnchantment(prefs: new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1), cards: list.UnstableShuffle(base.Owner.RunState.Rng.Niche).ToList(), enchantment: royalStamp, amount: 1)).FirstOrDefault();
		if (cardModel != null)
		{
			CardCmd.Enchant<RoyallyApproved>(cardModel, 1m);
			NCardEnchantVfx nCardEnchantVfx = NCardEnchantVfx.Create(cardModel);
			if (nCardEnchantVfx != null)
			{
				NRun.Instance?.GlobalUi.CardPreviewContainer.AddChildSafely(nCardEnchantVfx);
			}
		}
	}
}