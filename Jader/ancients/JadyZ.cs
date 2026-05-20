using System.Collections.Generic;
using System.Linq;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using Jader.Relics;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Jader.Events;

public class JadyZ : CustomAncientModel
{
    // 选项按钮颜色
    public override Color ButtonColor => new(0.15f, 0.72f, 0.45f,0.75f);
    // 对话框颜色
    public override Color DialogueColor => new(0.15f, 0.72f, 0.45f);

    // 出现条件。这里是只能在第二幕出现
    public override bool IsValidForAct(ActModel act) => act.ActNumber() == 3;
    // 自定义场景的路径
    public override string? CustomScenePath => "res://Jader/images/ancients/JadyZ_Scene.tscn";
    // 自定义地图图标和轮廓的路径
    public override string? CustomMapIconPath => "res://Jader/images/ancients/JadyZ_node.png";
    public override string? CustomMapIconOutlinePath => "res://Jader/images/ancients/JadyZ_node.png";
    // 历史记录图标路径
    public override string? CustomRunHistoryIconPath => "res://Jader/images/ancients/little_JadyZ.png";
    public override string? CustomRunHistoryIconOutlinePath => "res://Jader/images/ancients/little_JadyZ.png";

    // 生成选项。每个选项有自己的池子。
    protected override OptionPools MakeOptionPools => new OptionPools(
        MakePool(
            AncientOption<JewelryBox>(),
            AncientOption<HistoryCourse>()
        ),
        MakePool(
            AncientOption<Storybook>(weight: 2),
            AncientOption<Jaderybox>(weight: 3)
        ),
        MakePool(
            AncientOption<Karmicjade>(),
            AncientOption<Jadevault>()
        )
    );
}