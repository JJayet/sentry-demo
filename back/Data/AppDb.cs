using Microsoft.EntityFrameworkCore;

namespace Lfde.SentryDemo.Api.Data;

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<Fund> Funds => Set<Fund>();
    public DbSet<NavPoint> NavPoints => Set<NavPoint>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<Holding> Holdings => Set<Holding>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
}

public class Fund
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Isin { get; set; }
    public required string AssetClass { get; set; }
    public int Sri { get; set; }
    /// <summary>Latest net asset value. 0 = fund suspended (the demo bug).</summary>
    public decimal Nav { get; set; }
    public List<NavPoint> History { get; set; } = [];
}

public class NavPoint
{
    public int Id { get; set; }
    public int FundId { get; set; }
    public DateOnly Date { get; set; }
    public decimal Value { get; set; }
}

public class Partner
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Segment { get; set; }
    public List<Holding> Holdings { get; set; } = [];
}

public class Holding
{
    public int Id { get; set; }
    public required string PartnerId { get; set; }
    public int? FundId { get; set; }
    public Fund? Fund { get; set; }
    public decimal Shares { get; set; }
}

public class Subscription
{
    public int Id { get; set; }
    public required string PartnerId { get; set; }
    public int FundId { get; set; }
    public decimal Amount { get; set; }
    public decimal Shares { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
