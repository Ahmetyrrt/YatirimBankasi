using MySqlConnector;
using YatirimBankasi.Infrastructure.Database;
using YatirimBankasi.Infrastructure.Repositories;
using YatirimBankasi.VadeServisi;


var builder = Host.CreateApplicationBuilder(args);

// 1. Bu uygulamanýn bir Windows Service olduðunu belirtiyoruz
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "YatirimBankasi Vade Servisi";
});

// 2. Veritabaný Baðlantýsýný Alýyoruz (appsettings.json'dan okuyacak)
// Not: Birazdan appsettings.json dosyasýný da ayarlayacaðýz.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Eðer baðlantý cümlesi boþsa hata vermesin diye varsayýlan bir deðer (güvenlik için)
if (string.IsNullOrEmpty(connectionString))
{
    // Geçici olarak elle de yazabilirsin ama doðrusu appsettings'dir.
    // connectionString = "Server=localhost;Database=YatirimBankasiDb;Uid=root;Pwd=1234;"; 
}

// 3. Servisleri Kaydediyoruz (Dependency Injection)
// Worker servisimiz 'Singleton' (tekil) çalýþtýðý için, içine enjekte edilecekleri de Singleton yapýyoruz.
builder.Services.AddSingleton(new MySqlConnectionFactory(connectionString));
builder.Services.AddSingleton<IHesapRepository, HesapRepository>();

// 4. Asýl Ýþçiyi (Worker) ekliyoruz
builder.Services.AddHostedService<Worker>();
builder.Services.AddHostedService<GunlukBildirimWorker>();

var host = builder.Build();
host.Run();