
using CSharp_Extension.Errors.Abstractions.Interfaces;

using Details = System.Collections.Generic.Dictionary<string, object?>;

namespace CSharp_Extension.Common.Utils.Abstractions.Interfaces;

/// <summary>
///     Represents system console utilities provider.
/// </summary>
public interface IConsoleUtils {

    /// <summary>
    ///     Writes a generic customizable message.
    /// </summary>
    /// <param name="severity"> 
    ///     Severity label.
    /// </param>
    /// <param name="title">
    ///     Message title.
    /// </param>
    /// <param name="color">
    ///     Foreground message color.
    /// </param>
    /// <param name="details">
    ///     Details about the message.
    /// </param>
    void Write(string severity, string title, ConsoleColor color, Details? details = null);

    /// <summary>
    ///     Writes an announce message.
    /// </summary>
    /// <param name="title"> 
    ///     Message title.
    /// </param>
    /// <param name="details">
    ///     Message details.
    /// </param>
    void Announce(string title, Details? details = null);

    /// <summary>
    ///     Writes a note message.
    /// </summary>
    /// <param name="title"> 
    ///     Message title.
    /// </param>
    /// <param name="details">
    ///     Message details.
    /// </param>
    void Note(string title, Details? details = null);

    /// <summary>
    ///     Writes a success message.
    /// </summary>
    /// <param name="title"> 
    ///     Message title.
    /// </param>
    /// <param name="details">
    ///     Message details.
    /// </param>
    void Success(string title, Details? details = null);

    /// <summary>
    ///     Writes a warning message.
    /// </summary>
    /// <param name="title"> 
    ///     Message title.
    /// </param>
    /// <param name="details">
    ///     Message details.
    /// </param>
    void Warning(string title, Details? details = null);

    /// <summary>
    ///     Writes an error message.
    /// </summary>
    /// <param name="title"> 
    ///     Message title.
    /// </param>
    /// <param name="details">
    ///     Message details.
    /// </param>
    void Error(string title, Details? details = null);

    /// <summary>
    ///     Writes an message from an error object.
    /// </summary>
    /// <param name="error">
    ///     Error data.
    /// </param>
    void Error(IError error);
}
