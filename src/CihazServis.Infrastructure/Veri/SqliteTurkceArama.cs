using System.Data.Common;
using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CihazServis.Infrastructure.Veri;

/// <summary>
/// EF, SQLite'ta <c>Contains</c> için <c>instr</c> kullanır ve o harfe duyarlıdır: "ipek" yazan İpek'i bulamaz.
/// Demo da SQL Server'daki Turkish_CI_AS gibi arasın diye işlev bağlantı açılırken değiştirilir.
/// </summary>
internal sealed class SqliteTurkceArama : DbConnectionInterceptor
{
    private static readonly CompareInfo Tr = new CultureInfo("tr-TR").CompareInfo;

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData) => Ekle(connection);

    public override Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        Ekle(connection);
        return Task.CompletedTask;
    }

    private static void Ekle(DbConnection baglanti) =>
        ((SqliteConnection)baglanti).CreateFunction<string?, string?, int?>(
            "instr",
            (metin, aranan) => metin is null || aranan is null ? null : Tr.IndexOf(metin, aranan, CompareOptions.IgnoreCase) + 1,
            isDeterministic: true);
}
