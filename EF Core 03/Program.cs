using EF_Core_03;
using EF_Core_03.Context;
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

using var context = new BankContext();

if (!context.Database.CanConnect())
{
    Console.WriteLine("Cannot connect to the database. Did you run Update-Database?");
    return;
}

new BankApp(context).Run();