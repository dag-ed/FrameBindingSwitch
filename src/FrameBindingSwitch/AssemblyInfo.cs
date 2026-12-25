using System.Reflection;

[assembly: AssemblyVersion(AppVersion.Core + ".0")]
[assembly: AssemblyFileVersion(AppVersion.Core + ".0")]
[assembly: AssemblyInformationalVersion(AppVersion.Core)]

internal static class AppVersion
{
    internal const string Core = "0.1.0";
}
