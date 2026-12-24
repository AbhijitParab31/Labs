// About this file: the console app. Usage: fee 09:00 10:10
using System.Globalization;
using ParkingFees.Core;

if (args.Length != 3 || args[0] != "fee" ||
    !TimeOnly.TryParseExact(args[1], "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var entry) ||
    !TimeOnly.TryParseExact(args[2], "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var exit))
{
    Console.WriteLine("Usage: fee <entry HH:mm> <exit HH:mm>, for example: fee 09:00 10:10");
    return 1;
}

try
{
    Console.WriteLine(FeeCalculator.Describe(entry, exit));
    return 0;
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
    return 1;
}
