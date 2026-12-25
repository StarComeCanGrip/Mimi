using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Behavior;


public readonly record struct NativeNavigationIdentity(
    int LoadRequest,
    uint Account,
    long SceneRevision,
    long BattleStartedAt)
{
}

