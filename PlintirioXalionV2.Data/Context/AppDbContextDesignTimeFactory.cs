using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PlintirioXalionV2.Data.Context;

public class AppDbContextDesignTimeFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseSqlServer(
            @"Server=LAPTOP\MSSQLSERVER01;
              Database=PlintirioXalionV2Db;
              Trusted_Connection=True;
              TrustServerCertificate=True;");

        return new AppDbContext(optionsBuilder.Options);
    }
}