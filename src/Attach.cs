using System.Diagnostics;

internal static class Attach
{
    private const string Process = "valorant";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}
