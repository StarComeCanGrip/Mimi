namespace MxClient.Core;

/// <summary>Features intentionally unavailable in the distributed Mimi client.</summary>
internal static class ClientFeaturePolicy
{
    // Keep the implementation for source readers, but do not expose or apply model replacements.
    internal static bool ModelReplacementEnabled => false;
}
