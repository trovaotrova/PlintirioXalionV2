using Microsoft.EntityFrameworkCore;
using PlintirioXalionV2.Data.Context;

namespace PlintirioXalionV2.Services.Helpers;

public static class DatabaseConnectionTest
{
    public static bool CanConnect()
    {
        using var db = DbContextFactory.Create();

        return db.Database.CanConnect();
    }

    public static int GetPelatesCount()
    {
        using var db = DbContextFactory.Create();

        return db.Pelates.Count();
    }
}