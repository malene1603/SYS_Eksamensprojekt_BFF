using System.Diagnostics;

namespace ClientSim.Measurement;

// Står for at gennemføre målinger og gemme resultaterne.
public static class Runner
{
    public static async Task Measure(Options o, string client, string mode, string scenario)
    {
        var run = Modes.Get(mode);

        // Udfører fem opvarmningskørsler, som ikke tælles med i målingerne.
        for (var i = 0; i < 5; i++) await run(client, o);

        var times = new List<double>();
        var lines = new List<string>();
        long bytes = 0;
        int ok = 0, partial = 0;

        // Gennemfører det valgte antal målinger.
        for (var i = 1; i <= o.Runs; i++)
        {
            var stopwatch = Stopwatch.StartNew();
            var result = await run(client, o);
            stopwatch.Stop();

            var ms = stopwatch.Elapsed.TotalMilliseconds;
            times.Add(ms);
            bytes = result.Bytes;
            if (result.Ok) ok++;
            if (result.Partial) partial++;

            // Gemmer resultatet fra hver enkelt måling.
            lines.Add($"{scenario},{client},{mode},{o.NetDelay},{i},{ms:F1},{result.Bytes},{result.Ok},{result.Partial}");
        }

        // Opretter mappen og gemmer resultaterne i en CSV-fil.
        Directory.CreateDirectory(Path.GetDirectoryName(o.Out) ?? ".");
        if (!File.Exists(o.Out))
            File.AppendAllText(o.Out, "scenario,client,mode,netDelayMs,bytes,ok,partial\n");
        File.AppendAllLines(o.Out, lines);

        // Beregner median og 95-percentil for svartiderne.
        times.Sort();
        var median = times[times.Count / 2];
        var p95 = times[Math.Min(times.Count - 1, (int)Math.Ceiling(times.Count * 0.95) - 1)];

        // Udskriver måleresultaterne.
        Console.WriteLine($"{scenario,-11} {client,-9} {mode,-11} net={o.NetDelay,4}ms  median={median,6:F0} ms  p95={p95,6:F0} ms  bytes={bytes,6}  ok={ok}/{o.Runs}  partial={partial}");
    }
}