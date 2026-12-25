using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;



namespace MxClient.Core.Data.Update;

public sealed record RemoteValidators(
    string? ETag,
    string? LastModified,
    long? ContentLength)
{
}

