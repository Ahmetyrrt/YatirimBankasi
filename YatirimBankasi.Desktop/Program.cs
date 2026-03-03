using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YatirimBankasi.Infrastructure.Database;
using YatirimBankasi.Infrastructure.Repositories;
using YatirimBankasi.Domain.Interfaces;
using System; // STAThread ve IServiceProvider için gerekli
using System.Windows.Forms; // Application için gerekli
using YatirimBankasi.Infrastructure.Services;

namespace YatirimBankasi.Desktop
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var builder = Host.CreateApplicationBuilder();

            // --- VERÝTABANI & REPOSITORY KATMANI (Scoped kalabilir) ---
            // Her iþlem/istek döngüsü için bir tane oluþur.
            // Baðlantý dizesi appsettings.json veya ortam deðiþkeninden alýnýr.
            var connectionString = builder.Configuration["ConnectionStrings:DefaultConnection"]
                                   ?? Environment.GetEnvironmentVariable("DB_CONNECTION");

            // Eðer baðlantý dizesi boþ ise uygulama geliþtirme ortamýnda kullanýcý tarafýndan
            // doldurulmasý beklenir. Burada boþ bir deðer ile factory kaydediyoruz
            // böylece gizli bilgileri (þifre vb.) doðrudan kaynak koduna yazmamýþ oluruz.
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = string.Empty;
            }

            builder.Services.AddScoped(sp => new MySqlConnectionFactory(connectionString));
            builder.Services.AddScoped<IMusteriRepository, MusteriRepository>();
            builder.Services.AddScoped<IKrediKartiRepository, KrediKartiRepository>();
            builder.Services.AddScoped<IHesapRepository, HesapRepository>();
            builder.Services.AddScoped<IYatirimRepository, YatirimRepository>();
            builder.Services.AddScoped<KurServisi>();

            // --- UI KATMANI (Transient OLMALI) ---
            // Kullanýcý formu her açtýðýnda veriler sýfýrdan yüklensin
            builder.Services.AddTransient<LoginForm>();
            builder.Services.AddTransient<Form1>();
            builder.Services.AddTransient<DashboardControl>();
            builder.Services.AddTransient<KrediKartlariControl>();
            builder.Services.AddTransient<ParaTransferiControl>();
            builder.Services.AddTransient<VadeliHesapControl>();
            builder.Services.AddTransient<HesapHareketleriControl>();
            builder.Services.AddTransient<VadeliHesaplarimControl>();
            builder.Services.AddTransient<VadesizHesaplarControl>();
            builder.Services.AddTransient<BorsamControl>();
            builder.Services.AddTransient<KrediKartiHareketleriControl>();
            var host = builder.Build();

            ServiceProvider = host.Services;

            // LoginForm baþlat
            var loginForm = ServiceProvider.GetRequiredService<LoginForm>();
            Application.Run(loginForm);
        }
    }
}