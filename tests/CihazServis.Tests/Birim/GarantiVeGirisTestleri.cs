using CihazServis.Application.Dogrulama;
using CihazServis.Application.Ortak;
using CihazServis.Application.Varliklar;
using CihazServis.Infrastructure;
using CihazServis.Infrastructure.Veri;
using CihazServis.Web.Pages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Time.Testing;

namespace CihazServis.Tests.Birim;

/// <summary>SQL Server gerektirmeyen, gerçek veritabanı (SQLite) üzerinde koşan denetimler.</summary>
public sealed class GarantiVeGirisTestleri : IAsyncLifetime
{
    private readonly string _dosya = Path.Combine(Path.GetTempPath(), $"csm-garanti-{Guid.NewGuid():N}.db");
    private ServiceProvider _sp = null!;
    private AsyncServiceScope _kapsam;
    private UygulamaDbContext _db = null!;

    public async Task InitializeAsync()
    {
        var ayar = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Veritabani:Saglayici"] = "Sqlite",
            ["ConnectionStrings:Veritabani"] = $"Data Source={_dosya};Pooling=False",
        }).Build();
        _sp = new ServiceCollection().AddSingleton<IConfiguration>(ayar).AddAltyapi(ayar).BuildServiceProvider();
        _kapsam = _sp.CreateAsyncScope();
        _db = _kapsam.ServiceProvider.GetRequiredService<UygulamaDbContext>();
        await _db.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await _kapsam.DisposeAsync();
        await _sp.DisposeAsync();
        File.Delete(_dosya);
    }

    [Theory]
    [InlineData("2026-12-25T20:59:00Z", GarantiDurumu.YakindaBitiyor)] // Türkiye'de 23:59, son gün
    [InlineData("2026-12-25T21:01:00Z", GarantiDurumu.Bitti)] // Türkiye'de ertesi gün 00:01
    public async Task Garanti_Turkiye_saatiyle_gece_yarisi_biter(string an, GarantiDurumu beklenen)
    {
        _db.Cihazlar.Add(new Cihaz
        {
            SeriNo = "TSTX1000001",
            Model = new CihazModeli { Kod = "X100", Ad = "Deneme", SeriNoDeseni = "^TSTX100[0-9]{4}$", VarsayilanGarantiAy = 24 },
            KurulumTarihi = new DateOnly(2024, 12, 25),
            GarantiBitis = new DateOnly(2026, 12, 25),
        });
        await _db.SaveChangesAsync();
        var saat = new FakeTimeProvider(DateTimeOffset.Parse(an, System.Globalization.CultureInfo.InvariantCulture));

        var yanit = await new DogrulamaServisi(_db, saat, new SahteOzetleyici()).SorgulaAsync("TST-X100-0001", null, null);

        Assert.Equal(beklenen, yanit.Garanti!.Durum);
    }

    [Theory]
    [InlineData("var@ornek.test")]
    [InlineData("yok@ornek.test")]
    public async Task Giris_hesap_olmasa_da_sifre_ozetiyle_karsilastirir(string eposta)
    {
        var sayan = new SayanHasher();
        _db.Kullanicilar.Add(new Kullanici { Eposta = "var@ornek.test", AdSoyad = "Deneme", SifreOzeti = sayan.HashPassword(new Kullanici(), "dogru") });
        await _db.SaveChangesAsync();
        var model = new GirisModel(_db, sayan) { Eposta = eposta, Sifre = "yanlis" };

        await model.OnPostAsync(CancellationToken.None);

        Assert.True(model.Hatali);
        Assert.Equal(1, sayan.Karsilastirma);
    }

    private sealed class SahteOzetleyici : IIpOzetleyici
    {
        public string Ozetle(string? ip) => "";
    }

    private sealed class SayanHasher : IPasswordHasher<Kullanici>
    {
        private readonly PasswordHasher<Kullanici> _asil = new();

        public int Karsilastirma { get; private set; }

        public string HashPassword(Kullanici user, string password) => _asil.HashPassword(user, password);

        public PasswordVerificationResult VerifyHashedPassword(Kullanici user, string hashedPassword, string providedPassword)
        {
            Karsilastirma++;
            return _asil.VerifyHashedPassword(user, hashedPassword, providedPassword);
        }
    }
}
