namespace ClientSim;

public record Options(
    string Suite,
    string[] Modes,
    string[] Clients,
    int Runs,
    int NetDelay,
    string Out,
    string Scenario,
    int ClientTimeoutMs)
{
    public static Options Parse(string[] args)
    {
        string Arg(string name, string fallback)
        {
            var i = Array.IndexOf(args, "--" + name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : fallback;
        }
        
        return new Options(
            Arg("suite", "latency"),
            Arg("modes", "direct-seq,direct-par").Split(','),
            Arg("client", "mobile,dashboard").Split(','),
            int.Parse(Arg("runs", "100")),
            int.Parse(Arg("net-delay", "100")),
            Arg("out", "results/latency.csv"),
            Arg("scenario", "healthy"),
            int.Parse(Arg("client-timeout-ms", "500")));
    }
    
}