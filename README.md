[README.md](https://github.com/user-attachments/files/28040149/README.md)
# Jader — 杀戮尖塔2 玉石知识Mod

> **"玉，石之美者。"**  
> 在尖塔中传播玉石文化，用十八般美玉打造全新牌组体验。

---

## 简介

**Jader** 是一款以中国传统玉石文化为主题的《杀戮尖塔2》（Slay the Spire 2）内容Mod。  
我们将各类真实存在的玉石融入卡牌、遗物与先古之民设计，配合AI生成的卡图，为爬塔之旅增添一抹东方雅韵。

- **作者**：Zzy、Zhl、Zzy的朋友们
- **版本**：v1.0
- **依赖**：[BaseLib](https://github.com/gaminganonymous/SlayTheSpire2-BaseLib)

---

## 内容一览

### 新增先古之民
| Ancient| 说明 |
|------|------|
| **JadyZ** | 与玉石共鸣的先古之民，拥有独特的先古之民遗物 |

### 新增卡牌（18张）
每张卡牌都以一种真实玉石命名，涵盖攻击、技能、能力多种类型：

| 卡牌名 | 玉石 | 卡牌名 | 玉石 |
|--------|------|--------|------|
| 昌化 | Changhua | 查罗玉 | Charoite |
| 独山玉 | Dushan | 大地馈赠 | EarthGift |
| 祖母绿 | Emerald | 和田玉 | Hetian |
| 鸡血石 | Jixue | 精雕细琢 | Lapidary |
| 青金石 | Lazuli | 绿松石 | Lvsong |
| 欧泊 | Opal | 切磋 | Qiecuo |
| 青田石 | Qingtian | 原石 | RawStone |
| 寿山石 | Shoushan | 田黄石 | Tianhuang |
| 岫玉 | Xiuyu | | |

> 卡图均由AI生成，力求呈现每种玉石的独特质感与色彩。

### 新增遗物（10个）
| 遗物 | 名称 |
|------|------|
| C_Dragon | 红山玉龙 |
| GrandJar | 渎山大玉海 |
| ImperialJadeSeal | **传国玉玺** |
| JadeOfJustice | 义之玉剑 |
| JadeOfMercy | 仁之玉剑 |
| Jaderybox | 藏玉匣 |
| Jadevault | 玉之宝库 |
| JixuePaperweight | 鸡血镇纸 |
| Karmicjade | 石来运转 |
| TianhuangBracelet | 田黄手链 |

### 新增能力
- **LapidaryPower** — 玉雕师的精湛技艺，获得一个玉器遗物
- **LvsongPower** — 绿松石的自然之力

### 其他改动
- 修改了全部角色的初始卡组配置
- 新增玉石相关Tag系统，方便未来扩展联动
- 完整的中英双语本地化支持（zhs / eng）

---

## 安装方法

### 前置要求
1. 安装 [BaseLib](https://github.com/gaminganonymous/SlayTheSpire2-BaseLib)（必需依赖）
2. 确保游戏版本与Mod兼容

### 手动安装
1. 下载本Mod的最新Release（`Jader.pck` + `Jader.dll`）
2. 将文件放入游戏的Mods文件夹：
   ```
   SlayTheSpire2/Mods/Jader/
   ```
3. 启动游戏，在Mod管理器中启用Jader即可

### 从源码构建
```bash
# 1. 克隆仓库
git clone https://github.com/yourname/Jader-Slay-the-Spire2-mod.git

# 2. 使用 Godot 4.5 + .NET 打开项目
# 3. 构建 C# 项目（Ctrl+Shift+B）
# 4. 导出 PCK + DLL，放入游戏Mods目录
```

---

## 项目结构

```
Jader/
├── ancients/           # 新增角色（先古之民）
│   └── JadyZ.cs
├── cards/              # 卡牌逻辑（18张）
│   ├── Changhua.cs
│   ├── Hetian.cs
│   └── ...
├── relics/             # 遗物逻辑（10个）
│   ├── ImperialJadeSeal.cs
│   └── ...
├── power/              # 能力逻辑
│   ├── LapidaryPower.cs
│   └── LvsongPower.cs
├── patches/            # 游戏Patch
│   ├── CharacterPatch.cs
│   └── PrimalForcePatch.cs
├── images/             # 卡图、角色立绘、遗物图标
│   ├── cards/
│   ├── relics/
│   ├── ancients/
│   └── powers/
└── localization/       # 本地化文件
    ├── zhs/
    └── eng/

Scripts/
├── Entry.cs            # Mod入口
└── JadeTag.cs          # 玉石Tag定义
```

---

## 技术栈

- **引擎**：Godot 4.5
- **语言**：C# (.NET)
- **平台**：Slay the Spire 2 Modding API

---

## 特别感谢

- [BaseLib](https://github.com/gaminganonymous/SlayTheSpire2-BaseLib) 提供的Mod开发基础框架
- AI绘画工具生成的精美卡图
- 所有试玩并提供反馈的朋友们

---

## 许可证

本项目仅供学习交流使用，相关游戏素材版权归 [Mega Crit Games](https://www.megacrit.com/) 所有。

---

> **玉不琢，不成器。**  
> 愿你在尖塔中，雕琢属于自己的传奇。
