using CSharp_Extension.Common.Utils.Interfaces;
using CSharp_Extension.Errors.Abstractions.Bases;

namespace CSharp_Extension.Common.Utils;


/// <summary>
///     Represents the current available system environments.
/// </summary>
public enum SystemEnvs {
    /// <summary>
    ///     Used on development scope.
    /// </summary>
    DEV,
    /// <summary>
    ///     Sensitive production scope.
    /// </summary>
    PROD,
    /// <summary>
    ///     Quality assurance playground.
    /// </summary>
    QA,
    /// <summary>
    ///     Research and complex testing playground.
    /// </summary>
    LAB,
}

/// <summary>
///     Represents the possible exception throwing events for <see cref="XSystemUtils"/>.
/// </summary>
public enum XSystemUtilsEvents {
    /// <summary>
    ///     When a variable key is being tried to be gathered but it doesn't exist.
    /// </summary>
    VAR_KEY_NOT_EXIST,
}

/// <summary>
///     Represents an exception thrown by <see cref="SystemUtils"/> operations.
/// </summary>
public class XSystemUtils
    : ErrorBase<XSystemUtilsEvents> {

    /// <summary>
    ///     Creates a new instance.
    /// </summary>
    /// <param name="event">
    ///     Event that triggered the exception.
    /// </param>
    /// <param name="data">
    ///     Exception research data.
    /// </param>
    public XSystemUtils(XSystemUtilsEvents @event, IDictionary<string, object?>? data = null)
        : base($"System Utilities: {@event}({(int)@event})", @event, data: data) {
    }
}

/// <summary>
///     Represents a system utilities provider, handling runtime system operations.
/// </summary>
public class SystemUtils
    : ISystemUtils {

    /// <inheritdoc/>
    public string? GetVar(string varKey, EnvironmentVariableTarget target = EnvironmentVariableTarget.Process) {
        string? var = Environment.GetEnvironmentVariable(varKey, target);

        return var;
    }

    /// <inheritdoc/>
    public string? GetGlobalVar(string varKey, out string? targetVar) {
        targetVar = null;

        EnvironmentVariableTarget[] targetsSequence = [
                EnvironmentVariableTarget.Machine,
                EnvironmentVariableTarget.User,
                EnvironmentVariableTarget.Process,
            ];

        string? envVarValue = null;
        foreach (EnvironmentVariableTarget target in targetsSequence) {
            if (!string.IsNullOrWhiteSpace(envVarValue)) 
                break;


            envVarValue = GetVar(varKey, target);
            if (!string.IsNullOrWhiteSpace(envVarValue)) {
                targetVar = target.ToString();
                break;  
            }
        }

        return envVarValue;
    }

    /// <inheritdoc/>
    public void SetVar(string varKey, string? varValue, EnvironmentVariableTarget target = EnvironmentVariableTarget.Process) {
        Environment.SetEnvironmentVariable(varKey, varValue, target);
    }

    /// <inheritdoc/>
    public SystemEnvs GetEnv(string varKey = Constants.Framework.ASPNETCORE_ENVIRONEMNT) {

        string? envVarValue = GetVar(varKey);

        return envVarValue == null
            ? throw new XSystemUtils(
                    XSystemUtilsEvents.VAR_KEY_NOT_EXIST,
                    new Dictionary<string, object?> {
                        { "VAR_KEY", varKey },
                    }
                )
            : envVarValue.ToLower() switch {
                var env when env == Constants.Environments.DEV || env == Constants.Environments.DEVELOPMENT => SystemEnvs.DEV,
                var env when env == Constants.Environments.PROD || env == Constants.Environments.PRODUCTION => SystemEnvs.PROD,
                var env when env == Constants.Environments.QA || env == Constants.Environments.QUALITY => SystemEnvs.QA,
                var env when env == Constants.Environments.LAB || env == Constants.Environments.LABORATORY => SystemEnvs.LAB,

                _ => throw new XSystemUtils(XSystemUtilsEvents.VAR_KEY_NOT_EXIST),
            };
    }
}
