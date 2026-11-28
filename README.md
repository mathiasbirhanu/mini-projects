# AddisEats.TopUp

A .NET console app that collects five TeleBirr top-ups, validates each amount, calculates network and threshold bonuses, and prints an aligned summary with the grand total.

## Run

Requires the .NET 11 SDK.

```powershell
dotnet run --project .\AddisEats.TopUp.csproj
```

Enter a customer name, network, and amount in ETB for each top-up. Ethio Telecom earns a 5% bonus, Safaricom earns 3%, and other network names earn no percentage bonus. Top-ups of 1,000 ETB or more also receive 20 ETB. Amounts must be greater than zero and at most 5,000 ETB.

The summary shows each top-up, its total bonus, and the credited amount. The grand total includes both the top-ups and their bonuses.
