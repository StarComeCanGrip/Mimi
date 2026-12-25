using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Net;


public readonly record struct HostsOperationResult(
    bool Success,
    string Message)
{
}

