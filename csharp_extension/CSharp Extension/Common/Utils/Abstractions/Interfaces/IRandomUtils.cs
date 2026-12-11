namespace CSharp_Extension.Common.Utils.Abstractions.Interfaces;

/// <summary>
///     Represents a randomization utilities provider.
/// </summary>
public interface IRandomUtils {

    /// <summary>
    ///     Gets a randomized string.
    /// </summary>
    /// <param name="size">
    ///     String size
    /// </param>
    /// <returns>
    ///     A randomized string.
    /// </returns>
    string String(int size);
}
