namespace CSharp_Extension.Common.Utils.Interfaces;

/// <summary>
///     Contract defining utilities to provide better handling of system / environment matters.
/// </summary>
public interface ISystemUtils {

    /// <summary>
    ///     Gets a system environment variable.
    /// </summary>
    /// <param name="varKey">
    ///     Variable key.
    /// </param>
    /// <param name="target">
    ///     Variable context target.
    /// </param>
    string? GetVar(string varKey, EnvironmentVariableTarget target = EnvironmentVariableTarget.Process);

    /// <summary>
    ///     Gets a variable from all the available environment targets, using the following order: 1. Machine, 2. User, 3. Process.
    ///     If it doesn't get a value will fallback to the next available target, until it gets a value.
    /// </summary>
    /// <param name="varKey">
    ///     Variable key.
    /// </param>
    /// <param name="target">
    ///     Output parameter that will hold the target where the variable if was found.
    /// </param>
    /// <returns>
    ///     The variable and target value if it was found, otherwise null.
    /// </returns>
    string? GetGlobalVar(string varKey, out string? target);

    /// <summary>
    ///     Sets a system environment variable.
    /// </summary>
    /// <param name="varKey">
    ///     Variable key.
    /// </param>
    /// <param name="varValue">
    ///     Variable value.
    /// </param>
    /// <param name="target">
    ///     Environment variable target context.
    /// </param>
    void SetVar(string varKey, string? varValue, EnvironmentVariableTarget target = EnvironmentVariableTarget.Process);

    /// <summary>
    ///     Gets the current system runtime environment.
    /// </summary>
    /// <param name="varKey">
    ///     System environment variable key.
    /// </param>
    /// <returns>
    ///     The current system environment.
    /// </returns>
    /// <exception cref="XSystemUtils">
    ///     Thrown when the given <paramref name="varKey"/> isn't found.
    /// </exception>
    SystemEnvs GetEnv(string varKey = Constants.Framework.ASPNETCORE_ENVIRONEMNT);
}