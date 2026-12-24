using System.IO;
using System.Text.Json;

namespace MxClient.Core.Data;

internal static class GameDataFiles
{
    internal static T Read<T>(string directory, string fileName, JsonSerializerOptions? options = null) where T : class
    {
        string path = Path.Combine(directory, fileName);
        using Stream source = File.Exists(path)
            ? File.OpenRead(path)
            : typeof(GameDataFiles).Assembly.GetManifestResourceStream("Mimi.DefaultData." + fileName)
                ?? throw new InvalidDataException("缺少内置资料：" + fileName);
        try
        {
            return JsonSerializer.Deserialize<T>(source, options)
                ?? throw new InvalidDataException(fileName + " 内容为空");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException(fileName + ": " + ex.Message, ex);
        }
    }
}
