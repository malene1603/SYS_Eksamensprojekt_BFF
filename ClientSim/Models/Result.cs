namespace ClientSim.Models;

// Indeholder resultatet af et klientkald.
public record Result(
    long Bytes,
    bool Ok,
    bool Partial);

// Tæller det samlede antal modtagne bytes.
public class Counter
{
    private long _value;

    // Tilføjer bytes på en trådsikker måde.
    public void Add(long n) => Interlocked.Add(ref _value, n);

    // Returnerer det samlede antal bytes.
    public long Value => Interlocked.Read(ref _value);
}