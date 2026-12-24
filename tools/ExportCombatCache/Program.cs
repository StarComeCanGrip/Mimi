using MxClient.Core.Data;
using MxClient.Core.Data.Update;

if (args.Length != 3)
{
    Console.Error.WriteLine("Usage: ExportCombatCache <Angel.bin> <CombatConfig.xml> <staging-directory>");
    return 2;
}

try
{
    byte[] source = File.ReadAllBytes(args[0]);
    var documents = AngelConfigReader.ReadDocuments(source);
    var tables = CombatTableBuilder.Build(documents, File.ReadAllText(args[1]));
    if (tables.SkillRows == 0 || tables.SpiritRows == 0 || tables.WeatherRows == 0 ||
        tables.ItemRows == 0 || tables.SkillDescriptionRows == 0 || tables.TalentRows == 0)
        throw new InvalidDataException("The cached game data contains an empty table.");

    var manifest = new DataManifest
    {
        SourceVersion = "local-game-cache",
        SourceSha256 = DataStore.Sha256Bytes(source),
        SourceBytes = source.Length
    };
    var store = new DataStore(args[2]);
    string error = store.WriteNext(tables, manifest);
    if (error != null)
        throw new InvalidDataException(error);
    Console.WriteLine($"Skills: {tables.SkillRows}, spirits: {tables.SpiritRows}, weathers: {tables.WeatherRows}");
    return 0;
}
catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
