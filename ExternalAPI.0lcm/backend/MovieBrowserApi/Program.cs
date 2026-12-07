using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MovieBrowserApi.Data;
using MovieBrowserApi.Interfaces.Repository_Interfaces;
using MovieBrowserApi.Interfaces.Service_Interfaces;
using MovieBrowserApi.Models.Seeding_Models;
using MovieBrowserApi.Models.Tmdb_Api_models;
using MovieBrowserApi.Repositories;
using MovieBrowserApi.Services;
using MovieBrowserApi.Services.Import_Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory);

builder.Services.AddDbContext<ApiDbContext>(options =>
{
    options.UseSqlite(Environment.ExpandEnvironmentVariables(builder.Configuration.GetConnectionString("Default")
                                                             ?? throw new InvalidOperationException(
                                                                 "Could not find a connection string")));
});

var options = builder.Services.AddOptions<TmdbApiOptions>()
    .Bind(builder.Configuration.GetSection("TmdbApi"));
if (!args.Contains("--skip-external-api-setup"))
    options.Validate(o => !string.IsNullOrWhiteSpace(o.ApiReadAccessToken),
            "TmdbApi:ApiReadAccessToken has not been set")
        .ValidateOnStart();

builder.Services.AddHttpClient<ITmdbApiService, TmdbApiService>((sp, client) =>
{
    var opts = sp.GetRequiredService<IOptions<TmdbApiOptions>>().Value;
    client.BaseAddress = new Uri(opts.BaseUrl);
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", opts.ApiReadAccessToken);
});

builder.Services.AddScoped<IMovieRepo, MovieRepo>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IXlsxImportService>(_ =>
{
    var seedingDirPath = Environment.ExpandEnvironmentVariables(builder.Configuration["Seeding:DirectoryPath"]
                                                                ?? throw new InvalidOperationException(
                                                                    "Could not find seeding directory path"));
    return new XlsxImportService(seedingDirPath);
});

builder.Services.AddCors(o => o.AddPolicy("dev", p =>
    p.WithOrigins(builder.Configuration["FrontendDev:LocalHostPath"] ??
                  throw new InvalidOperationException("Could not find a value for FrontendDev:LocalHostPath"))
        .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    var importService = scope.ServiceProvider.GetRequiredService<IXlsxImportService>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedingService>>();

    var dbDirectory = Environment.ExpandEnvironmentVariables(builder.Configuration["Database:DatabaseDirectory"]
                                                             ?? throw new InvalidOperationException(
                                                                 "Could not find a database directory in provided file"));
    Directory.CreateDirectory(dbDirectory);

    await db.Database.MigrateAsync();

    var isFirstRun = !await db.Database.CanConnectAsync();
    var shouldSeed = true;
    if (!isFirstRun)
        shouldSeed = !args.Contains("--skip-seeding") && !await db.Movies.AnyAsync();

    if (isFirstRun || shouldSeed)
        await SeedingService.RunSeederAsync(db, importService, logger, new SeedOptions
        {
            SkipSeeding = args.Contains("--skip-seeding")
        });
}

app.UseCors("dev");
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseExceptionHandler(error => error.Run(async context =>
{
    context.Response.StatusCode = 500;
    await context.Response.WriteAsync("An unexpected exception occurred during runtime.");
}));

app.Run();