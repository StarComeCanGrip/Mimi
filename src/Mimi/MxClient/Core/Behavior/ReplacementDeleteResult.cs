using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Behavior;


public readonly record struct ReplacementDeleteResult(
    ReplacementDeleteState State,
    string Error = "")
{
}

