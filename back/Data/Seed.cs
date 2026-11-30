namespace Lfde.SentryDemo.Api.Data;

/// <summary>Fictitious demo data. No real funds, ISINs or partners.</summary>
public static class Seed
{
    public static void Run(AppDb db)
    {
        var funds = new List<Fund>
        {
            new() { Name = "Démo Actions Europe", Isin = "FR00DEMO0001", AssetClass = "Actions", Sri = 4, Nav = 182.40m },
            new() { Name = "Démo Crédit Court Terme", Isin = "FR00DEMO0002", AssetClass = "Obligations", Sri = 2, Nav = 1043.12m },
            new() { Name = "Démo Patrimoine Flexible", Isin = "FR00DEMO0003", AssetClass = "Diversifié", Sri = 3, Nav = 256.78m },
            new() { Name = "Démo Tech Monde", Isin = "FR00DEMO0004", AssetClass = "Actions", Sri = 5, Nav = 312.05m },
            new() { Name = "Démo Climat Impact", Isin = "FR00DEMO0005", AssetClass = "Actions", Sri = 4, Nav = 98.66m },
            // Suspended fund: NAV = 0 → subscribing to it crashes the backend.
            new() { Name = "Démo Small Caps (suspendu)", Isin = "FR00DEMO0006", AssetClass = "Actions", Sri = 6, Nav = 0m },
        };

        var today = DateOnly.FromDateTime(DateTime.Today);
        foreach (var fund in funds)
        {
            for (var d = 0; d < 30; d++)
            {
                var drift = 1m + (decimal)Math.Sin(d / 4.0 + fund.Sri) * 0.03m;
                fund.History.Add(new NavPoint { Date = today.AddDays(-d), Value = Math.Round(fund.Nav * drift, 2) });
            }
        }
        db.Funds.AddRange(funds);

        db.Partners.AddRange(
            new Partner { Id = "CGP-0042", Name = "Cabinet Démo Conseil", Segment = "cgp" },
            new Partner { Id = "BANK-0007", Name = "Banque Privée Démo", Segment = "private-bank" });
        db.SaveChanges();

        db.Holdings.AddRange(
            new Holding { PartnerId = "CGP-0042", FundId = funds[0].Id, Shares = 120 },
            new Holding { PartnerId = "CGP-0042", FundId = funds[2].Id, Shares = 45 },
            // Orphan holding (fund deleted) → null reference when valuing the portfolio.
            new Holding { PartnerId = "BANK-0007", FundId = null, Shares = 300 },
            new Holding { PartnerId = "BANK-0007", FundId = funds[1].Id, Shares = 12 });
        db.SaveChanges();
    }
}
