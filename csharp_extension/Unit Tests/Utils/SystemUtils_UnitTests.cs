using CSharp_Extension.Common;
using CSharp_Extension.Common.Utils;
using CSharp_Extension.Common.Utils.Abstractions.Interfaces;

namespace Unit_Tests.Utils;


/// <summary>
///     Tests class for <see cref="SystemUtils"/>.
/// </summary>
public class SystemUtils_UnitTests {

    const string _varKey = "randomVarKey";
    const string _varValue = "randomVarValue";
    
    readonly ISystemUtils _systemUtils;

    public SystemUtils_UnitTests() {
        _systemUtils = new SystemUtils();
    }
    [Fact(DisplayName = "[GetVar(varKey)]: Correctly gets a previous store variable")]
    public void GetPreviousStoredVar() {

        Environment.SetEnvironmentVariable(_varKey, _varValue);

        Assert.Equal(_varValue, _systemUtils.GetVar(_varKey));
    }

    [Fact(DisplayName = "[SetVar(varKey, varValue)]: Correctly sets a variable and can be gathered by the system")]
    public void SetsVar() {

        _systemUtils.SetVar(_varKey, _varValue);

        Assert.Equal(_varValue, Environment.GetEnvironmentVariable(_varKey));
    }

    [Fact(DisplayName = "[GetEnv(varKey)]: Correctly gets the environment (DEVELOPMENT | DEV)")]
    public void GetsVarFromDevelopment() {
        _systemUtils.SetVar(Constants.Framework.ASPNETCORE_ENVIRONEMNT, Constants.Environments.DEVELOPMENT);

        SystemEnvs developmentEnv = _systemUtils.GetEnv();

        Assert.Equal(SystemEnvs.DEV, developmentEnv);

        _systemUtils.SetVar(Constants.Framework.ASPNETCORE_ENVIRONEMNT, Constants.Environments.DEV);
        SystemEnvs devEnv = _systemUtils.GetEnv();

        Assert.Equal(SystemEnvs.DEV, developmentEnv);
    }

    [Fact(DisplayName = "[GetEnv(varKey)]: Correctly gets the environment (PRODUCTION | PROD)")]
    public void GetsVarFromProd() {
        _systemUtils.SetVar(Constants.Framework.ASPNETCORE_ENVIRONEMNT, Constants.Environments.PRODUCTION);

        SystemEnvs productionEnv = _systemUtils.GetEnv();

        Assert.Equal(SystemEnvs.PROD, productionEnv);

        _systemUtils.SetVar(Constants.Framework.ASPNETCORE_ENVIRONEMNT, Constants.Environments.PROD);
        SystemEnvs prodEnv = _systemUtils.GetEnv();

        Assert.Equal(SystemEnvs.PROD, productionEnv);
    }

    [Fact(DisplayName = "[GetEnv(varKey)]: Correctly gets the environment (QUALITY | QA)")]
    public void GetsVarFromQuality() {
        _systemUtils.SetVar(Constants.Framework.ASPNETCORE_ENVIRONEMNT, Constants.Environments.QUALITY);

        SystemEnvs qualityEnv = _systemUtils.GetEnv();

        Assert.Equal(SystemEnvs.QA, qualityEnv);

        _systemUtils.SetVar(Constants.Framework.ASPNETCORE_ENVIRONEMNT, Constants.Environments.QA);
        SystemEnvs qaEnv = _systemUtils.GetEnv();

        Assert.Equal(SystemEnvs.QA, qualityEnv);
    }

    [Fact(DisplayName = "[GetEnv(varKey)]: Correctly gets the environment (LABORATORY | LAB)")]
    public void GetsVarFromLab() {
        _systemUtils.SetVar(Constants.Framework.ASPNETCORE_ENVIRONEMNT, Constants.Environments.LABORATORY);

        SystemEnvs laboratoryEnv = _systemUtils.GetEnv();

        Assert.Equal(SystemEnvs.LAB, laboratoryEnv);

        _systemUtils.SetVar(Constants.Framework.ASPNETCORE_ENVIRONEMNT, Constants.Environments.LAB);
        SystemEnvs labEnv = _systemUtils.GetEnv();

        Assert.Equal(SystemEnvs.LAB, laboratoryEnv);
    }

    [Fact(DisplayName = "[GetVar(varKey)]: Correctly gets the expected variable value from the target")]
    public void GetsGlobalVarMapped() {
        if (!OperatingSystem.IsWindows())
            return;

        string expectedValue = "USER_VAR";
        string expectedTarget = EnvironmentVariableTarget.User.ToString();
        // --> First we want to get from User not Process
        _systemUtils.SetVar(_varKey, expectedValue, EnvironmentVariableTarget.User);
        _systemUtils.SetVar(_varKey, "PROCESS_VAR", EnvironmentVariableTarget.Process);

        string? value = _systemUtils.GetVar(_varKey, out string? targetVar);

        Assert.Equal(expectedValue, value);
        Assert.Equal(expectedTarget, targetVar);

    }
}
