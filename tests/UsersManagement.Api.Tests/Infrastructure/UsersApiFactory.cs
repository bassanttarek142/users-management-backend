using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Time.Testing;
using UsersManagement.Api.Data;

namespace UsersManagement.Api.Tests.Infrastructure;

/// <summary>
/// Hosts the API in memory. Every factory gets its own empty database that holds only the seeded roles:
/// <list type="bullet">
/// <item>By default, an in-memory SQLite database created from the model. Fast, and needs nothing installed.</item>
/// <item>When the TEST_SQLSERVER_CONNECTION environment variable holds a SQL Server connection string,
/// a new SQL Server database built with the real migrations, and dropped when the factory is disposed.</item>
/// </list>
/// </summary>
public sealed class UsersApiFactory : WebApplicationFactory<Program>
{
    private static readonly string? _sqlServerConnection = Environment.GetEnvironmentVariable("TEST_SQLSERVER_CONNECTION");

    // An in-memory SQLite database lives only while its connection is open.
    private readonly SqliteConnection? _sqlite;
    private readonly string? _sqlServerDatabase;
    private bool _databaseCreated;

    public UsersApiFactory()
    {
        if (string.IsNullOrWhiteSpace(_sqlServerConnection))
        {
            _sqlite = new SqliteConnection("DataSource=:memory:");
            _sqlite.Open();
        }
        else
        {
            _sqlServerDatabase = new SqlConnectionStringBuilder(_sqlServerConnection)
            {
                InitialCatalog = $"UsersManagementTests_{Guid.NewGuid():N}",
            }.ConnectionString;
        }
    }

    /// <summary>The API's clock. It stands still at a known time unless a test moves it.</summary>
    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 1, 15, 9, 30, 0, TimeSpan.Zero));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Clock);

            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                if (_sqlite is not null)
                {
                    options.UseSqlite(_sqlite);
                }
                else
                {
                    options.UseSqlServer(_sqlServerDatabase);
                }
            });
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database;
        if (_sqlite is not null)
        {
            // The migrations are written for SQL Server, so SQLite gets its schema straight from the model.
            database.EnsureCreated();
        }
        else
        {
            database.Migrate();
        }

        _databaseCreated = true;
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        // Stops the host first. WebApplicationFactory calls Dispose(true) more than once along the way.
        base.Dispose(disposing);

        if (!disposing)
        {
            return;
        }

        _sqlite?.Dispose();

        if (_sqlServerDatabase is not null && _databaseCreated)
        {
            _databaseCreated = false;

            // The host's services are gone by now, so drop the database through a context of our own.
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(_sqlServerDatabase).Options;
            using var db = new ApplicationDbContext(options);
            db.Database.EnsureDeleted();
        }
    }
}
