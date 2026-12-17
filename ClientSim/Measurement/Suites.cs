namespace ClientSim.Measurement;

public static class Suites
{
    // Gennemfører målinger for alle kombinationer af klienter og kaldemetoder.
    public static async Task Run(Options o)
    {
        foreach (var client in o.Clients)
        foreach (var mode in o.Modes)
            await Runner.Measure(o, client, mode, o.Scenario);
    }
}