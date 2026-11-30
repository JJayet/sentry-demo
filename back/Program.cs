using Lfde.SentryDemo.Api;
using Lfde.SentryDemo.Api.Data;
using Lfde.SentryDemo.Api.Endpoints;
using Microsoft.EntityFrameworkCore;

AppDomain.CurrentDomain.UnhandledException += (_, e) =>
    Console.Error.WriteLine($"Unhandled exception: {e.ExceptionObject}");

DotEnv.Load(Path.Combine(Directory.GetCurrentDirectory(), ".env"));

var builder = WebApplication.CreateBuilder(args);
var isProd = builder.Environment.IsProduction();

builder.WebHost.UseSentry(options =>
{
    // DSN comes from the SENTRY_DSN environment variable (.env in local dev).
    options.Release = Environment.GetEnvironmentVariable("SENTRY_RELEASE") ?? "lfde-sentry-demo@1.0.0";
    options.EnableLogs = true;
    options.SendDefaultPii = true;
    // 100% of traces locally / in the demo so every request shows up; 10% in production.
    options.TracesSampleRate = isProd ? 0.1 : 1.0;
});

builder.Services.AddDbContext<AppDb>(o => o
    .UseSqlite("Data Source=lfde-demo.db")
    .AddInterceptors(new LatencyInterceptor()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    await db.Database.EnsureDeletedAsync();
    await db.Database.EnsureCreatedAsync();
    Seed.Run(db);
}

// No app.UseExceptionHandler(): it re-executes the request in a new scope and the
// Sentry error event would lose the front-end trace. Sentry's middleware captures it instead.
app.UseMiddleware<PartnerContextMiddleware>();

var api = app.MapGroup("/api");
api.MapFundEndpoints();
api.MapSubscriptionEndpoints();
api.MapPartnerEndpoints();

// Serves the Angular production build (npm run build:demo) on the same origin as the API.
var spa = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "../front/dist/front/browser"));
if (Directory.Exists(spa))
{
    var files = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(spa);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = files });
    app.MapFallbackToFile("index.html", new StaticFileOptions { FileProvider = files });
}

app.Run();
