using System.Globalization;

const int topUpCount = 5;
var topUps = new TopUp[topUpCount];

for (var index = 0; index < topUps.Length; index++)
{
    Console.WriteLine($"Top-up {index + 1} of {topUpCount}");

    var customerName = ReadRequiredValue("Customer name");
    if (customerName is null)
    {
        Console.WriteLine("Input ended before all top-ups were entered.");
        return;
    }

    var network = ReadRequiredValue("Network (Ethio Telecom, Safaricom, or other)");
    if (network is null)
    {
        Console.WriteLine("Input ended before all top-ups were entered.");
        return;
    }

    decimal amount;
    while (true)
    {
        Console.Write("Amount in ETB (greater than 0 and no more than 5,000): ");
        var amountInput = Console.ReadLine();
        if (amountInput is null)
        {
            Console.WriteLine("Input ended before all top-ups were entered.");
            return;
        }

        if (decimal.TryParse(amountInput, NumberStyles.Number, CultureInfo.InvariantCulture, out amount)
            && amount > 0m
            && amount <= 5_000m)
        {
            break;
        }

        Console.WriteLine("Enter a valid amount greater than 0 and no more than 5,000 ETB.");
    }

    topUps[index] = new TopUp(customerName, network, amount);
    Console.WriteLine();
}

var summaries = new TopUpSummary[topUps.Length];
for (var index = 0; index < topUps.Length; index++)
{
    var topUp = topUps[index];
    var bonusRate = topUp.Network.Trim().ToUpperInvariant() switch
    {
        "ETHIO TELECOM" => 0.05m,
        "SAFARICOM" => 0.03m,
        _ => 0m
    };
    var bonus = topUp.Amount * bonusRate + (topUp.Amount >= 1_000m ? 20m : 0m);
    summaries[index] = new TopUpSummary(topUp, bonus, topUp.Amount + bonus);
}

var customerWidth = Math.Max("GRAND TOTAL".Length, Math.Max("Customer".Length, summaries.Max(summary => summary.TopUp.CustomerName.Length)));
var networkWidth = Math.Max("Network".Length, summaries.Max(summary => summary.TopUp.Network.Length));
const int amountWidth = 15;

Console.WriteLine($"| {"Customer".PadRight(customerWidth)} | {"Network".PadRight(networkWidth)} | {"Top-up (ETB)".PadLeft(amountWidth)} | {"Bonus (ETB)".PadLeft(amountWidth)} | {"Credited (ETB)".PadLeft(amountWidth)} |");
Console.WriteLine($"|-{new string('-', customerWidth)}-|-{new string('-', networkWidth)}-|{new string('-', amountWidth + 2)}:|{new string('-', amountWidth + 2)}:|{new string('-', amountWidth + 2)}:|");

foreach (var summary in summaries)
{
    Console.WriteLine($"| {summary.TopUp.CustomerName.PadRight(customerWidth)} | {summary.TopUp.Network.PadRight(networkWidth)} | {FormatAmount(summary.TopUp.Amount).PadLeft(amountWidth)} | {FormatAmount(summary.Bonus).PadLeft(amountWidth)} | {FormatAmount(summary.CreditedAmount).PadLeft(amountWidth)} |");
}

var totalTopUp = summaries.Sum(summary => summary.TopUp.Amount);
var totalBonus = summaries.Sum(summary => summary.Bonus);
var totalCredited = summaries.Sum(summary => summary.CreditedAmount);
Console.WriteLine($"| {"GRAND TOTAL".PadRight(customerWidth)} | {string.Empty.PadRight(networkWidth)} | {FormatAmount(totalTopUp).PadLeft(amountWidth)} | {FormatAmount(totalBonus).PadLeft(amountWidth)} | {FormatAmount(totalCredited).PadLeft(amountWidth)} |");

static string? ReadRequiredValue(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        var value = Console.ReadLine();
        if (value is null)
        {
            return null;
        }

        value = value.Trim();
        if (value.Length > 0)
        {
            return value;
        }

        Console.WriteLine("This value cannot be empty.");
    }
}

static string FormatAmount(decimal amount) => amount.ToString("N2", CultureInfo.InvariantCulture);

internal sealed record TopUp(string CustomerName, string Network, decimal Amount);

internal sealed record TopUpSummary(TopUp TopUp, decimal Bonus, decimal CreditedAmount);
