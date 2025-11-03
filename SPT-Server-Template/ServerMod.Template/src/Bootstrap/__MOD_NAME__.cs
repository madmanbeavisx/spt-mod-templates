using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Utils;

namespace __MOD_NAME__;

[UsedImplicitly] // Prevents "class is never used" warnings in Rider
public sealed record ModMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.__AUTHOR__.__MOD_NAME__";
    public override string Author { get; init; } = "__AUTHOR__";
    public override string Name { get; init; } = "__MOD_NAME__";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; }
    public override string? License { get; init; } = "MIT";
}

[UsedImplicitly] // Prevents "class is never used" warnings in Rider
[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
public sealed class __MOD_NAME__(ISptLogger<__MOD_NAME__> logger, DatabaseServer databaseServer) : IOnLoad
{
    public Task OnLoad()
    {
        logger.Info("We're in!");
        // Do you thing here.
        return Task.CompletedTask;
    }
}
