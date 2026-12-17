namespace ClientSim.Measurement;

// Vælger den metode, der skal bruges til at hente data.
public static class Modes
{
    public static Func<string, Options, Task<Result>> Get(string name) => name switch
    {
        // Direkte kald, hvor klienten henter data fra services efter hinanden.
        "direct-seq" => (client, o) =>
            client == "mobile" ? DirectClient.MobileAsync(o, false) : DirectClient.DashboardAsync(o, false),

        // Direkte kald, hvor klienten henter data fra services parallelt.
        "direct-par" => (client, o) =>
            client == "mobile" ? DirectClient.MobileAsync(o, true) : DirectClient.DashboardAsync(o, true),

        // Kald gennem BFF'en.
        "bff" => (client, o) => BffClient.RunAsync(client, o),

        _ => throw new ArgumentException("Ukendt mode: " + name)
    };
}