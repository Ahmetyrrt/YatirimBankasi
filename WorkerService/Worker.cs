using Dapper;
using MySqlConnector;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;

namespace YatirimBankasi.VadeServisi
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly string _connectionString;

        public Worker(ILogger<Worker> logger)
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
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Vade kontrol robotu çalýþtý: {time}", DateTimeOffset.Now);

                try
                {
                    // Asýl iþi yapan metodu çaðýrýyoruz
                    await VadesiDolaniOdeAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Kontrol sýrasýnda bir hata oluþtu!");
                }

                // 1 Dakika (60.000 ms) bekle, sonra tekrar kontrol et
                await Task.Delay(60000, stoppingToken);
            }
        }

        private async Task VadesiDolaniOdeAsync()
        {
            using var connection = new MySqlConnection(_connectionString);

            // 1. ADIM: Vadesi dolmuþ (Tarihi bugün veya geçmiþ) ve hala Vadeli (Id=2) olanlarý bul
            // Ayrýca müþterinin mailini ve adýný da çekiyoruz
            var sqlBul = @"
                SELECT h.*, m.Email, m.Ad, m.Soyad 
                FROM Hesap h
                JOIN Musteri m ON h.MusteriId = m.Id
                WHERE h.HesapTuruId = 2 
                  AND h.VadeBitisTarihi <= NOW()";

            var dolanHesaplar = await connection.QueryAsync<dynamic>(sqlBul);

            foreach (var hesap in dolanHesaplar)
            {
                _logger.LogInformation($"BULUNDU! Hesap: {hesap.Iban}, Sahibi: {hesap.Ad} {hesap.Soyad}");

                // 2. ADIM: Faizi Hesapla ve Bakiyeye Ekle
                // Hocana göstermek için basitçe %5 kar ekliyoruz.
                decimal eskiBakiye = (decimal)hesap.Bakiye;
                decimal yeniBakiye = eskiBakiye + (eskiBakiye * 0.05m); // %5 Faiz eklendi

                // 3. ADIM: Hesabý güncelle (Parayý yatýr, Vadesize (Id=1) çevir, Tarihi sil)
                var sqlGuncelle = @"
                    UPDATE Hesap 
                    SET Bakiye = @YeniBakiye, 
                        HesapTuruId = 1, 
                        VadeBitisTarihi = NULL 
                    WHERE Id = @Id";

                await connection.ExecuteAsync(sqlGuncelle, new { YeniBakiye = yeniBakiye, Id = hesap.Id });

                _logger.LogInformation($"ÝÞLEM TAMAM: {yeniBakiye} TL olarak güncellendi.");

                // 4. ADIM: Müþteriye Mail At
                MailGonder(hesap.Email, hesap.Ad, hesap.Soyad, eskiBakiye, yeniBakiye);
            }
        }

        private void MailGonder(string aliciEmail, string ad, string soyad, decimal eskiTutar, decimal yeniTutar)
        {
            try
            {
                // --- GMAIL AYARLARI ---
                // Buraya kendi gmail adresini ve aldýðýn 16 haneli uygulama þifresini yaz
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

                string konu = "Vade Süreniz Doldu - Kazancýnýz Hesabýnýza Yattý!";
                string icerik = $@"
                    Sayýn {ad} {soyad},
                    
                    Yatýrým Bankasý'ndaki vadeli hesabýnýzýn süresi dolmuþtur.
                    
                    Yatýrýlan Ana Para: {eskiTutar:N2} TL
                    Faizli Toplam Tutar: {yeniTutar:N2} TL
                    
                    Paranýz vadesiz hesabýnýza aktarýlmýþtýr. Güle güle harcayýn!
                    
                    Ýyi günler dileriz.";

                smtp.Send(gonderenMail, aliciEmail, konu, icerik);
                _logger.LogInformation($"{aliciEmail} adresine bilgilendirme maili atýldý.");
            }
            catch (Exception ex)
            {
                // Mail atamazsa bile program durmasýn, sadece loga yazsýn
                _logger.LogError("Mail gönderilemedi: " + ex.Message);
            }
        }
    }
}