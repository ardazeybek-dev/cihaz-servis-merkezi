using CihazServis.Application.Ortak;
using CihazServis.Application.Varliklar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CihazServis.Infrastructure.Veri;

public class UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : DbContext(options), IUygulamaDbContext
{
    /// <summary>Tüm tablolar bu şemada durur, ana platform veritabanıyla karışmaz.</summary>
    public const string Sema = "servis";

    /// <summary>Büyük-küçük harf ayırmaz, I/ı ve İ/i çiftlerini Türkçe eşler.</summary>
    public const string TurkceKarsilastirma = "Turkish_CI_AS";

    public DbSet<Kurum> Kurumlar => Set<Kurum>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<CihazModeli> CihazModelleri => Set<CihazModeli>();
    public DbSet<Cihaz> Cihazlar => Set<Cihaz>();
    public DbSet<DogrulamaSorgusu> DogrulamaSorgulari => Set<DogrulamaSorgusu>();
    public DbSet<Kurs> Kurslar => Set<Kurs>();
    public DbSet<Ders> Dersler => Set<Ders>();
    public DbSet<QuizSorusu> QuizSorulari => Set<QuizSorusu>();
    public DbSet<QuizSecenegi> QuizSecenekleri => Set<QuizSecenegi>();
    public DbSet<DersIlerlemesi> DersIlerlemeleri => Set<DersIlerlemesi>();
    public DbSet<QuizDenemesi> QuizDenemeleri => Set<QuizDenemesi>();
    public DbSet<Sertifika> Sertifikalar => Set<Sertifika>();
    public DbSet<SertifikaHareketi> SertifikaHareketleri => Set<SertifikaHareketi>();
    public DbSet<ServisTalebi> ServisTalepleri => Set<ServisTalebi>();
    public DbSet<TalepEki> TalepEkleri => Set<TalepEki>();
    public DbSet<TalepHareketi> TalepHareketleri => Set<TalepHareketi>();
    public DbSet<AtamaKurali> AtamaKurallari => Set<AtamaKurali>();
    public DbSet<TalepSayaci> TalepSayaclari => Set<TalepSayaci>();
    public DbSet<DurumSorguKilidi> DurumSorguKilitleri => Set<DurumSorguKilidi>();
    public DbSet<DenetimKaydi> DenetimKayitlari => Set<DenetimKaydi>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        var sqlite = Database.IsSqlite();
        if (!sqlite)
        {
            b.HasDefaultSchema(Sema);
        }

        b.ApplyConfigurationsFromAssembly(typeof(UygulamaDbContext).Assembly);

        if (sqlite)
        {
            // SQLite rowversion üretmez: damga uygulamada yazılır, eşzamanlılık denetimi yine çalışır.
            b.Entity<DersIlerlemesi>().Property(x => x.SurumDamgasi).ValueGeneratedNever().IsConcurrencyToken();
            b.Entity<ServisTalebi>().Property(x => x.SurumDamgasi).ValueGeneratedNever().IsConcurrencyToken();

            // Denetim kısıtları T-SQL yazılı (LEN, [0-9] kalıbı); aynı kurallar uygulamada da denetlenir.
            // Turkish_CI_AS SQLite'ta yoktur; aynı aramayı SqliteTurkceArama sağlar.
            foreach (var tur in b.Model.GetEntityTypes())
            {
                foreach (var ozellik in tur.GetProperties())
                {
                    ozellik.SetCollation(null);
                }

                foreach (var kisit in tur.GetCheckConstraints().ToList())
                {
                    tur.RemoveCheckConstraint(kisit.ModelName);
                }
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder c)
    {
        if (Database.IsSqlite())
        {
            // SQLite DateTimeOffset'i metin tutar, sıralama ve karşılaştırma yanlış olur; sayı olarak saklanır.
            c.Properties<DateTimeOffset>().HaveConversion<DateTimeOffsetToBinaryConverter>();
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        DamgalariYenile();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        DamgalariYenile();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void DamgalariYenile()
    {
        if (!Database.IsSqlite())
        {
            return;
        }

        foreach (var e in ChangeTracker.Entries())
        {
            if (e.State is EntityState.Added or EntityState.Modified && e.Metadata.FindProperty("SurumDamgasi") is not null)
            {
                e.Property("SurumDamgasi").CurrentValue = Guid.NewGuid().ToByteArray();
            }
        }
    }
}
