using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure.Data;

public static class ApplicationDbContextSchema
{
    public static async Task EnsureAsync(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (context.Database.IsSqlServer())
        {
            await EnsureSqlServerAsync(context);
            return;
        }

        if (context.Database.IsSqlite())
        {
            await EnsureSqliteAsync(context);
        }
    }

    private static async Task EnsureSqlServerAsync(ApplicationDbContext context)
    {
        await context.Database.ExecuteSqlRawAsync(
            """
            IF COL_LENGTH('Usuarios', 'IsDeleted') IS NULL
                ALTER TABLE [Usuarios] ADD [IsDeleted] bit NOT NULL CONSTRAINT [DF_Usuarios_IsDeleted] DEFAULT CAST(0 AS bit);

            IF COL_LENGTH('Usuarios', 'DeletedAt') IS NULL
                ALTER TABLE [Usuarios] ADD [DeletedAt] datetimeoffset NULL;
            """);
    }

    private static async Task EnsureSqliteAsync(ApplicationDbContext context)
    {
        var connection = context.Database.GetDbConnection();

        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync();
        }

        var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        await using (var command = connection.CreateCommand())
        {
            command.CommandText = """PRAGMA table_info("Usuarios");""";

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                columns.Add(reader.GetString(1));
            }
        }

        if (!columns.Contains("IsDeleted"))
        {
            await ExecuteSqliteAsync(connection, """ALTER TABLE "Usuarios" ADD COLUMN "IsDeleted" INTEGER NOT NULL DEFAULT 0;""");
        }

        if (!columns.Contains("DeletedAt"))
        {
            await ExecuteSqliteAsync(connection, """ALTER TABLE "Usuarios" ADD COLUMN "DeletedAt" TEXT NULL;""");
        }
    }

    private static async Task ExecuteSqliteAsync(System.Data.Common.DbConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }
}
