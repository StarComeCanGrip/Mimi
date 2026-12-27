namespace MxClient.Core.Data.Update;

public sealed record PromoteResult(PromoteOutcome Outcome, string Message, DataManifest? Manifest = null);
