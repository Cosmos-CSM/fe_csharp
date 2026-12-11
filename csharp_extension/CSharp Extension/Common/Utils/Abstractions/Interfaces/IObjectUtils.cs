namespace CSharp_Extension.Common.Utils.Abstractions.Interfaces;

/// <summary>
///     Represents an object utilities provider.
/// </summary>
public interface IObjectUtils {

    /// <summary>
    ///     Clones the current object into a new instance with the same property values.
    /// </summary>
    /// <param name="obj">
    ///     Object reference to be cloned.
    /// </param>
    /// <returns>
    ///     Cloned <typeparamref name="TObject"/> instance.
    /// </returns>
    public TObject Clone<TObject>(TObject obj);
}
