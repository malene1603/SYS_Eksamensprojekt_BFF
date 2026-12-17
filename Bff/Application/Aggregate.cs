namespace Bff.Application;

// Indeholder svaret fra servicen og information om, hvorvidt data kom fra cachen.
public record Aggregate<T>(T Body, bool CacheHit);