namespace ClientSim.Models;

public record Result(
    long Bytes,
    bool Ok,
    bool Partial);

public class Counter
{
    private long _value;
    public void Add(long n) => Interlocked.Add(ref _value, n);
    public long Value => Interlocked.Read(ref _value);
}