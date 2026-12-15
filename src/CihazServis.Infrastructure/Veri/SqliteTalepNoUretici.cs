using CihazServis.Application.Servis;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CihazServis.Infrastructure.Veri;

/// <summary>
/// Demo (SQLite) sürümü: ekleme ya da artırma tek cümlede yapılır ve yeni değer aynı cümlede döner.
/// SQLite yazmaları sıraya koyduğu için iki istek aynı numarayı alamaz.
/// </summary>
public sealed class SqliteTalepNoUretici(UygulamaDbContext db) : ITalepNoUretici
{
    private const string Sql = """
        INSERT INTO "TalepSayaclari" ("Yil", "Son") VALUES (@yil, 1)
        ON CONFLICT ("Yil") DO UPDATE SET "Son" = "Son" + 1
        RETURNING "Son" AS "Value"
        """;

    public async Task<string> SonrakiAsync(int yil, CancellationToken ct = default)
    {
        var son = (await db.Database.SqlQueryRaw<int>(Sql, new SqliteParameter("@yil", yil)).ToListAsync(ct)).Single();
        return TalepNumarasi.Olustur(yil, son);
    }
}
