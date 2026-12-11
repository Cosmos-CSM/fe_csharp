using CSharp_Extension.Common.Utils.Abstractions.Interfaces;

namespace CSharp_Extension.Common.Utils;

/// <inheritdoc cref="IRandomUtils"/>
public class RandomUtils
    : IRandomUtils {

    private static readonly Random Randomizer = new();

    /// <inheritdoc/>
    public string String(int size) {
        char[] letters = new char[size];
        for (int i = 0; i < size; i++) {
            int code = Randomizer.Next(65, 91);
            letters[i] = (char)code;
        }

        return new string(letters);
    }
}
