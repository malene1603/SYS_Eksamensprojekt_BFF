using System.Globalization;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var options = Options.Parse(args);
if (args.Length == 2 && args[0] == "token")
{
    Console.WriteLine(TokenFactory.Create(args[1]));
    return;
}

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