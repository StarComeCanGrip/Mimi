using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Net;


public readonly record struct CacheDeleteResult(
    bool Success,
    bool Removed,
    string Error)
{
}

