namespace ClientSim.Measurement;

public static class Modes
{
    public static Func<string, Options, Task<Result>> Get(string name) => name switch
    {
        "direct-seq" => (client, o) =>
            client == "mobile" ? DirectClient.MobileAsync(o, false) : DirectClient.DashboardAsync(o, false),
        "direct-par" => (client, o) =>
            client == "mobile" ? DirectClient.MobileAsync(o, true) : DirectClient.DashboardAsync(o, true),

        _ => throw new ArgumentException("Ukendt mode: " + name)
    };
}