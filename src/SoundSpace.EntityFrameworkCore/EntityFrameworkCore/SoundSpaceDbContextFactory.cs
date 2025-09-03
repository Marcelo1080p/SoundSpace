using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SoundSpace.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class SoundSpaceDbContextFactory : IDesignTimeDbContextFactory<SoundSpaceDbContext>
{
    public SoundSpaceDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        SoundSpaceEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<SoundSpaceDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new SoundSpaceDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../SoundSpace.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
