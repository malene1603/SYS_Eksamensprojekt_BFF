using System.Globalization;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var options = Options.Parse(args);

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
    default:
        Console.WriteLine("Ukendt suite: " + options.Suite);
        break;
}