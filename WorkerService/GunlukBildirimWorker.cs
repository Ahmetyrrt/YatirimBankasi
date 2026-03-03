using Dapper;
using MySqlConnector;
using System.Net;
using System.Net.Mail;

namespace YatirimBankasi.VadeServisi
{
    public class GunlukBildirimWorker : BackgroundService
    {
        private readonly ILogger<GunlukBildirimWorker> _logger;
        private readonly string _connectionString;

        public GunlukBildirimWorker(ILogger<GunlukBildirimWorker> logger)
        {
            _logger = logger;
            _connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                _logger.LogWarning("DB_CONNECTION environment variable is not set. Database operations will fail until configured.");
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Günlük bildirim servisi başlatıldı: {time}", DateTimeOffset.Now);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Şu anki saat
                    var now = DateTime.Now;

                    // Hedef saat: Bugün saat 23:00
                    var targetTime = new DateTime(now.Year, now.Month, now.Day, 23, 0, 0);

                    // Eğer 23:00 geçtiyse, yarının 23:00'ına ayarla
                    if (now > targetTime)
                    {
                        targetTime = targetTime.AddDays(1);
                    }

                    // Ne kadar bekleyeceğini hesapla
                    var delay = targetTime - now;

                    _logger.LogInformation("Sonraki günlük rapor zamanı: {targetTime}", targetTime);
                    _logger.LogInformation("Bekleme süresi: {delay}", delay);

                    // Hedef zamana kadar bekle
                    await Task.Delay(delay, stoppingToken);

                    // Günlük raporu gönder
                    await GunlukRaporGonder();

                    // 1 dakika bekle (aynı gün tekrar çalışmasın diye)
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Günlük bildirim hatası: {message}", ex.Message);
                    // Hata olursa 1 saat sonra tekrar dene
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
            }
        }

        private async Task GunlukRaporGonder()
        {
            try
            {
                _logger.LogInformation("Günlük rapor hazırlanıyor...");

                using var connection = new MySqlConnection(_connectionString);

                // Bugün işlem yapan müşterileri bul
                var sql = @"
                    SELECT DISTINCT 
                        m.Id,
                        m.Ad,
                        m.Soyad,
                        m.Email,
                        COUNT(hh.Id) as IslemSayisi,
                        SUM(CASE WHEN hh.Tutar > 0 THEN hh.Tutar ELSE 0 END) as ToplamGelen,
                        SUM(CASE WHEN hh.Tutar < 0 THEN ABS(hh.Tutar) ELSE 0 END) as ToplamGiden
                    FROM Musteri m
                    INNER JOIN Hesap h ON m.Id = h.MusteriId
                    INNER JOIN HesapHareket hh ON h.Id = hh.HesapId
                    WHERE DATE(hh.Tarih) = CURDATE()
                    GROUP BY m.Id, m.Ad, m.Soyad, m.Email
                    HAVING IslemSayisi > 0";

                var musteriler = await connection.QueryAsync<dynamic>(sql);

                int gonderilen = 0;

                foreach (var musteri in musteriler)
                {
                    GunlukMailGonder(
                        musteri.Email,
                        musteri.Ad,
                        musteri.Soyad,
                        (int)musteri.IslemSayisi,
                        (decimal)musteri.ToplamGelen,
                        (decimal)musteri.ToplamGiden
                    );
                    gonderilen++;
                }

                _logger.LogInformation("Günlük rapor tamamlandı. {count} müşteriye mail gönderildi.", gonderilen);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Günlük rapor hatası: {message}", ex.Message);
            }
        }

        private void GunlukMailGonder(string email, string ad, string soyad, int islemSayisi, decimal toplamGelen, decimal toplamGiden)
        {
            try
            {
                var gonderenMail = Environment.GetEnvironmentVariable("SMTP_USER") ?? string.Empty;
                var gonderenSifre = Environment.GetEnvironmentVariable("SMTP_PASS") ?? string.Empty;

                if (string.IsNullOrWhiteSpace(gonderenMail) || string.IsNullOrWhiteSpace(gonderenSifre))
                {
                    _logger.LogWarning("SMTP credentials are not configured (SMTP_USER / SMTP_PASS). Skipping email.");
                    return;
                }

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential(gonderenMail, gonderenSifre);

                string konu = $"Günlük İşlem Özeti - {DateTime.Now:dd.MM.yyyy}";
                string icerik = $@"
Sayın {ad} {soyad},

Bugün ({DateTime.Now:dd.MM.yyyy}) hesaplarınızda gerçekleşen işlemler:

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
📊 İŞLEM ÖZETİ
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✅ Toplam İşlem Sayısı: {islemSayisi}

💰 Gelen Para: +{toplamGelen:N2} TL
💸 Giden Para: -{toplamGiden:N2} TL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Detaylı bilgi için lütfen internet bankacılığımızı ziyaret edin.

İyi günler dileriz.
Yatırım Bankası

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Bu otomatik bir bildirimdir, lütfen yanıtlamayın.
                ";

                smtp.Send(gonderenMail, email, konu, icerik);
                _logger.LogInformation($"Günlük rapor maili gönderildi: {email}");
            }
            catch (Exception ex)
            {
                _logger.LogError("Mail gönderilemedi: " + ex.Message);
            }
        }
    }
}