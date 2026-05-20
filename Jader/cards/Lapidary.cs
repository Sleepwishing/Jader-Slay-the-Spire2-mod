using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using Jader.Scripts;
using Jader.powers;
using Jader.Relics;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Lapidary : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Lapidary.png";
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Produce };

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    public Lapidary()
        : base(3, CardType.Power, CardRarity.Rare, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		var player = base.Owner;

		// 1. 播放施法动画
		await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

		// 2. 随机决定获得哪一个玉石
		// 我们直接调用 RelicCmd.Obtain<T>，它内部会处理所有实例化逻辑
		float roll = player.RunState.Rng.CombatCardGeneration.NextFloat(0f, 1f);

		if (roll < 0.178f) 
			await RelicCmd.Obtain<JadeOfMercy>(player);
		else if (roll < 0.356f) 
			await RelicCmd.Obtain<JadeOfJustice>(player);
		else if (roll < 0.534f) 
			await RelicCmd.Obtain<TianhuangBracelet>(player);
		else if (roll < 0.712f) 
			await RelicCmd.Obtain<JixuePaperweight>(player);
		else if (roll < 0.807f) 
			await RelicCmd.Obtain<GrandJar>(player);
		else if (roll < 0.902f) 
			await RelicCmd.Obtain<C_Dragon>(player);
		else 
			await RelicCmd.Obtain<ImperialJadeSeal>(player);

		// 3. 施加标识能力
		//await PowerCmd.Apply<LapidaryPower>(base.Owner.Creature, 1m, base.Owner.Creature, this);
	}

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Ethereal);
    }
}