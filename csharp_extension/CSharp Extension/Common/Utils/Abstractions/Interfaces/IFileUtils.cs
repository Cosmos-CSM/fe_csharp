namespace CSharp_Extension.Common.Utils.Abstractions.Interfaces;

/// <summary>
///     Represents a system files utilities provider.
/// </summary>
public interface IFileUtils {

    /// <summary>
    ///     Formats the given <paramref name="path"/> for the current system path separator char.
    /// </summary>
    /// <param name="path">
    ///     System file path.
    /// </param>
    /// <returns>
    ///     Formatted system file path.
    /// </returns>
    string FormatPath(string path);

    /// <summary>
    ///     Gets the given <paramref name="path"/> file content as an <typeparamref name="TModel"/> instance.
    /// </summary>
    /// <typeparam name="TModel">
    ///     Type of the converted data model.
    /// </typeparam>
    /// <param name="path">
    ///     File system path.
    /// </param>
    /// <returns>
    ///     Converted file content into a <typeparamref name="TModel"/> instance.
    /// </returns>
    /// <exception cref="FileNotFoundException">
    ///     Thrown when the given <paramref name="path"/> does not exist.
    /// </exception>
    public TModel Deserealize<TModel>(string path);
}
