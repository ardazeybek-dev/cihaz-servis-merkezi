using CihazServis.Application.Varliklar;
using CihazServis.Infrastructure;
using CihazServis.Infrastructure.Veri;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CihazServis.Tests.Birim;

/// <summary>Ücretsiz demo SQLite ile çalışır; arama orada da SQL Server'daki gibi Türkçe davranmalı.</summary>
public sealed class TurkceAramaTestleri : IDisposable
{
    private readonly string _dosya = Path.Combine(Path.GetTempPath(), $"csm-arama-{Guid.NewGuid():N}.db");

    [Theory]
    [InlineData("ipek", true)]
    [InlineData("İPEK", true)]
    [InlineData("sığmaz", true)]
    [InlineData("SIĞ", true)]
    [InlineData("pek sığ", true)]
    [InlineData("ayşe", false)]
    [InlineData("%", false)]
    public async Task Sqlite_aramasi_buyuk_kucuk_harfe_takilmaz(string aranan, bool bulunur)
    {
        var ayar = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Veritabani:Saglayici"] = "Sqlite",
            ["ConnectionStrings:Veritabani"] = $"Data Source={_dosya};Pooling=False",
        }).Build();
        await using var sp = new ServiceCollection().AddSingleton<IConfiguration>(ayar).AddAltyapi(ayar).BuildServiceProvider();
        await using var kapsam = sp.CreateAsyncScope();
        var db = kapsam.ServiceProvider.GetRequiredService<UygulamaDbContext>();
        await db.Database.EnsureCreatedAsync();
        db.Kullanicilar.Add(new Kullanici { Eposta = "a@ornek.test", AdSoyad = "İpek SIĞMAZ", SifreOzeti = "x" });
        await db.SaveChangesAsync();

        Assert.Equal(bulunur, await db.Kullanicilar.AnyAsync(k => k.AdSoyad.Contains(aranan)));
    }

    public void Dispose() => File.Delete(_dosya);
}
