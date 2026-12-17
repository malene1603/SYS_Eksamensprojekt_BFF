using System.Globalization;

// Sikrer ensartet formatering af tal og måleresultater.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Læser indstillingerne fra kommandolinjen.
var options = Options.Parse(args);

// Opretter og udskriver et JWT-token til den angivne brugerrolle.
if (args.Length == 2 && args[0] == "token")
{
    Console.WriteLine(TokenFactory.Create(args[1]));
    return;
}

// Vælger den målesuite, der skal køres.
switch (options.Suite)
{
    case "latency":
        await Suites.Run(options);
        break;
    case "failure":
        await Suites.Run(options);
        break;
    case "cache":
        await Suites.Run(options);
        break;
    case "auth":
        await AuthSuite.Run();
        break;
    default:
        Console.WriteLine("Ukendt suite: " + options.Suite);
        break;
}