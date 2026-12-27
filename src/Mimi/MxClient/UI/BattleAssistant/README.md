# 对战助手的宠物标记

`GameForm.PetCards.cs` 从每次对战快照组装宠物卡片。`GameForm.CardMarks.cs` 收集标记，`BattleCardProjection.cs` 填充技能与治疗目标，并用 `FinalizeCardSummary` 应用本次显示设置、排序和生成播报摘要。卡片、设置和摘要使用同一个标记键，已有键也用于读取玩家保存的配置。

## 添加宠物标记

1. 如果标记直接来自 `SpiritState` 字段，在 `PetBattleMarks.cs` 编写显示方法并从 `AddTo` 调用。泷景的 `AddLongjingMarks` 展示了如何提供图标键、计数和摘要。若对战规则已经产生了 `TalentDisplayMark`，`AddObservedMarks` 会读取 `pet.TalentDisplayMarks` 并保留标记来源。
2. 在 [显示选项目录](../../Core/Combat/BattleAssistant/BattleDisplayOptionCatalog.cs) 的 `Build` 中用 `AddPetMark` 注册键、中文名、类别和提示。多个图标共用一个开关时，把其余键作为别名传入。
3. 需要按队伍筛选时，在 [标记目录](../../Core/Combat/BattleAssistant/BattleMarkCatalog.cs) 核对 `GetSourcePetName` 和 `GetSpeciesTargetMarks`。需要专用分组时，在 [分组目录](../../Core/Combat/BattleAssistant/BattleMarkGroupCatalog.cs) 的 `Definitions` 添加键。普通计数标记默认归入 `counters`。

标记何时增加、消耗或跨回合保留，由 `Core/Combat` 的对战规则决定。例如阴阳达到 2-2 时，卡片读取并显示待触发状态，下一次匹配的主动技能才消耗它。双方的这一行为及关闭显示后的状态保留已有 [离线检查](../../../../../tests/YinYangChecks/Program.cs)。
