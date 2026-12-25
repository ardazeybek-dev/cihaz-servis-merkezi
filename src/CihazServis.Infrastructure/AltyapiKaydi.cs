using CihazServis.Application.Ortak;
using CihazServis.Application.Varliklar;
using CihazServis.Application.Egitim;
using CihazServis.Application.Servis;
using CihazServis.Infrastructure.Bildirim;
using CihazServis.Infrastructure.Depolama;
using CihazServis.Infrastructure.Belgeler;
using CihazServis.Infrastructure.Guvenlik;
using CihazServis.Infrastructure.Veri;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CihazServis.Infrastructure;

public static class AltyapiKaydi
{
    public static IServiceCollection AddAltyapi(this IServiceCollection services, IConfiguration config)
    {
        // Bağlantı dizesi çözümleme anında okunur: ortam değişkeni ve test ayarları da geçerli olur.
        // Varsayılan SQL Server. "Sqlite" yalnız tek kapsayıcılık ücretsiz demo içindir: veritabanı her açılışta sıfırdan kurulur.
        var sqlite = SqliteMi(config);
        services.AddDbContext<UygulamaDbContext>((sp, o) =>
        {
            var baglanti = sp.GetRequiredService<IConfiguration>().GetConnectionString("Veritabani") is { Length: > 0 } b
                ? b
                : throw new InvalidOperationException("ConnectionStrings__Veritabani tanımlı değil.");
            if (sqlite)
            {
                o.UseSqlite(baglanti).AddInterceptors(new SqliteTurkceArama());
            }
            else
            {
                o.UseSqlServer(baglanti, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", UygulamaDbContext.Sema));
            }
        });
        services.AddScoped<IUygulamaDbContext>(sp => sp.GetRequiredService<UygulamaDbContext>());
        services.AddScoped<IPasswordHasher<Kullanici>, PasswordHasher<Kullanici>>();
        services.AddScoped<DemoVeriTohumlayici>();
        services.AddSingleton<IIpOzetleyici, HmacIpOzetleyici>();
        services.AddSingleton<IMedyaImzalayici, HmacMedyaImzalayici>();
        services.AddSingleton<ISertifikaPdfUretici, QuestPdfSertifikaUretici>();
        if (sqlite)
        {
            services.AddScoped<ITalepNoUretici, SqliteTalepNoUretici>();
        }
        else
        {
            services.AddScoped<ITalepNoUretici, SqlTalepNoUretici>();
        }
        services.AddSingleton<IDosyaDeposu, YerelDosyaDeposu>();
        services.AddSingleton<IEpostaGonderici, MailKitEpostaGonderici>();
        services.AddScoped<ServisBildirimIsleri>();
        return services;
    }

    public static bool SqliteMi(IConfiguration config)
        => string.Equals(config["Veritabani:Saglayici"], "Sqlite", StringComparison.OrdinalIgnoreCase);
}
