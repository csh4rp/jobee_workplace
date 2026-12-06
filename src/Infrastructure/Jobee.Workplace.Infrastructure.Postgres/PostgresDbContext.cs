using Jobee.Workplace.Shared.Infrastructure;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Jobee.Workplace.Infrastructure.Postgres;

public class PostgresDbContext : DbContext, IDataProtectionKeyContext
{
    private readonly InfrastructureAssemblyCollection _configurationAssemblies;

    public DbSet<DataProtectionKey> DataProtectionKeys { get; } = null!;
    
    public PostgresDbContext(InfrastructureAssemblyCollection configurationAssemblies,
        DbContextOptions<PostgresDbContext> options) : base(options)
    {
        _configurationAssemblies = configurationAssemblies;
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        foreach (var assembly in _configurationAssemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }
    }

}