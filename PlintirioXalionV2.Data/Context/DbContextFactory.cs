using Microsoft.EntityFrameworkCore;

namespace PlintirioXalionV2.Data.Context;

public static class DbContextFactory
{
    private const string ConnectionString =
        """
        Server=LAPTOP\MSSQLSERVER01;
        Database=PlintirioXalionV2;
        Trusted_Connection=True;
        TrustServerCertificate=True;
        """;

    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new AppDbContext(options);
    }
}