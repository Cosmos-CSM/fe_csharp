using System.Text.Json;

using CSharp_Extension.Common.Utils.Abstractions.Interfaces;
using CSharp_Extension.Errors;
using CSharp_Extension.Errors.Abstractions.Interfaces;

using Detail = System.Collections.Generic.KeyValuePair<string, object?>;
using Details = System.Collections.Generic.Dictionary<string, object?>;

namespace CSharp_Extension.Common.Utils;

/// <inheritdoc cref="IConsoleUtils"/>
public class ConsoleUtils
    : IConsoleUtils {

    /// <inheritdoc/>
    public void Write(string severity, string title, ConsoleColor color, Details? details = null) {
        string msgBody = $"[{DateTime.UtcNow}] ({severity}): {title}";

        if (details != null) {
            msgBody += BuildDetailsBody(0, "\t", color, details);
        }

        Console.ForegroundColor = color;
        Console.WriteLine(msgBody);

        Restore();
    }

    /// <inheritdoc/>
    public void Announce(string title, Details? details = null) {
        Write("Announce", title, ConsoleColor.Cyan, details);
    }

    /// <inheritdoc/>
    public void Note(string title, Details? details = null) {
        Write("Note", title, ConsoleColor.White, details);
    }

    /// <inheritdoc/>
    public void Success(string title, Details? details = null) {
        Write("Success", title, ConsoleColor.DarkGreen, details);
    }

    /// <inheritdoc/>   
    public void Warning(string title, Details? details = null) {
        Write("Warning", title, ConsoleColor.DarkYellow, details);
    }

    /// <inheritdoc/>
    public void Error(string title, Details? details = null) {
        Write("Error", title, ConsoleColor.DarkRed, details);
    }

    /// <inheritdoc/>
    public void Error(IError error) {
        Write(
            "Exception",
            error.Message,
            ConsoleColor.DarkRed,
            new Details {
                    { "Message", error.Message },
                    { "Thrower", error.GetType() },
                    { "Data", error.Data },
                    { "Trace", error.StackTrace?.ToString() },
                }
            );
    }

    /// <summary>
    ///     Composes the given <paramref name="details"/> information into a printable console text.
    /// </summary>
    /// <param name="depthLevel">
    ///     Current recursion depth level.
    /// </param>
    /// <param name="depthIndent">
    ///     Current recursion depth level for identation.
    /// </param>
    /// <param name="color">
    ///     Current written information foreground color.
    /// </param>
    /// <param name="details">
    ///     Details information to be written.
    /// </param>
    static string BuildDetailsBody(int depthLevel, string depthIndent, ConsoleColor color, Details details) {
        string detailsBody = string.Empty;

        foreach (Detail detail in details) {
            string key = detail.Key;
            object? content = detail.Value;
            try {
                string objectContent = JsonSerializer.Serialize(content);
                Details castedDetails = JsonSerializer.Deserialize<Details>(objectContent)
                    ?? throw new SystemError("Failed to deserialize message details");

                detailsBody += $"\n{depthIndent}[{key}]:";
                detailsBody += BuildDetailsBody(depthLevel + 1, $"{depthIndent}\t", color, castedDetails);
            } catch {
                detailsBody += $"\n{depthIndent}[{key}]: {content}";
            }
        }

        return detailsBody;
    }

    /// <summary>
    ///     Restores the current <see cref="Console"/> configuration.
    /// </summary>
    static void Restore() {
        Console.ResetColor();
    }
}
