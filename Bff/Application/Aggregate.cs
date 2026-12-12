namespace Bff.Application;

public record Aggregate<T>(T Body, bool CacheHit);