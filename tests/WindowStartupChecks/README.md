# 主窗口初始化检查

在仓库根目录执行，每次传入一个待检查的 DLL。

```powershell
dotnet run --project tests/WindowStartupChecks -c Release -- src/Mimi/bin/Release/net8.0-windows/Mimi.dll
```

项目使用本机 .NET 8 SDK，NuGet 配置关闭包源。程序只读取指定 DLL 的 PE 元数据和 IL。关键调用点以旧 Release DLL 中的静态次数为基准。检查从 `MxClient.UI.GameForm` 三参数构造器开始，沿名单中的私有初始化方法展开，最多四层。直接方法组和一层转发回调单独计数。

旧版 case 链为 `27 → 130 → 18（订阅 SnapshotChanged）→ 154 → 53 → 40 → 131（Start）`。顺序检查要求每条分析到的 `BattleWatcher.Start` 路径都先经过 `SnapshotChanged` 订阅。分析将条件分支和 switch 的所有目标都视为可能路径，未解析旧版 switch 的状态值。旧版因此可能输出 `SKIP order`，此时以静态断言判断结果。检测到新版拆分方法时，顺序未能建立会导致失败。

两个版本都检查网络订阅和退订使用同一回调，并核对战斗快照、两个计时器、窗体 Load 和设置面板缩放事件的回调。旧版检查 `OnFormClosed` 直接退订。新版要求 `OnFormClosed` 与绑定到 `Disposed` 的释放回调调用同一退订方法，并核对两个计时器的释放调用点及共享回调的设置和清理调用点。新版启动路径还须调用一次 `ApplyInitialWindowScale`，设置面板通过事件触发 `RefreshWindowScale`。

事件检查识别 IL 中紧邻事件访问器的委托构造。调用点和绑定均为静态断言，实际模式分支、异常处理、重复释放行为和缩放结果需要通过运行时测试验证。

退出码 `0` 表示通过，`1` 表示断言失败，`2` 表示参数或读取错误。
