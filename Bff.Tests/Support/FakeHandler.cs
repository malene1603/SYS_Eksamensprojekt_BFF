namespace Bff.Tests.Support;

// Erstatter de rigtige HTTP-kald med svar fra en testfunktion.
public class FakeHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handle) : HttpMessageHandler
{
    // Sender HTTP-kaldet videre til den funktion, der er valgt i testen.
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        handle(request, cancellationToken);
}