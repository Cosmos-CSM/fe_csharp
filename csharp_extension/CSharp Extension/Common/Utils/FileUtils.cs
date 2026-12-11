using System.Text.Json;

using CSharp_Extension.Common.Utils.Abstractions.Interfaces;

namespace CSharp_Extension.Common.Utils;


/// <inheritdoc cref="IFileUtils"/>
public class FileUtils
    : IFileUtils {

    /// <inheritdoc/>
    public string FormatPath(string path) {
        if (path.Contains(Path.DirectorySeparatorChar)) {
            return path;
        }

        if (Path.DirectorySeparatorChar == '/') {
            return path.Replace('\\', '/');
        }

        return path.Replace('/', '\\');
    }

    /// <inheritdoc/>
    public TModel Deserealize<TModel>(string path) {
        if (!File.Exists(path)) {
            throw new FileNotFoundException(path);
        }

        Stream fs = File.OpenRead(path);
        TModel m = JsonSerializer.Deserialize<TModel>(fs)!;
        return m;
    }
}
