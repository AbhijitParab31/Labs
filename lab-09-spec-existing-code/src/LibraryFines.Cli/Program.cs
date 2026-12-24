// About this file: the console app. Usage: fine <due yyyy-MM-dd> <returned yyyy-MM-dd>
using System.Globalization;
using LibraryFines.Core;

if (args.Length != 3 || args[0] != "fine" ||
    !DateOnly.TryParseExact(args[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var due) ||
    !DateOnly.TryParseExact(args[2], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var returned))
{
    Console.WriteLine("Usage: fine <due yyyy-MM-dd> <returned yyyy-MM-dd>, for example: fine 2027-01-08 2027-01-11");
    return 1;
}

Console.WriteLine($"Due {due:ddd d MMM yyyy}, returned {returned:ddd d MMM yyyy}: {LateFines.Describe(due, returned)}");
return 0;
