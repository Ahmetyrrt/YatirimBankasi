using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Infrastructure.Database;

namespace YatirimBankasi.Infrastructure.Repositories
{
    public class HesapRepository : IHesapRepository
    {
        private readonly MySqlConnectionFactory _connectionFactory;

        public HesapRepository(MySqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // 1. Müşterinin SADECE VADESİZ (ID=1) Hesaplarını Getir
        public async Task<IEnumerable<Hesap>> GetByMusteriIdAsync(int musteriId)
        {
            using var connection = _connectionFactory.CreateConnection();

            // DÜZELTME: 'HesapTuru' yerine 'HesapTuruId = 1' yazdık.
            // Veritabanında 1 numara Vadesiz hesabı temsil ediyor.
            var sql = @"
                SELECT * FROM Hesap 
                WHERE MusteriId = @MusteriId 
                  AND HesapTuruId = 1";

            return await connection.QueryAsync<Hesap>(sql, new { MusteriId = musteriId });
        }

        // YENİ METOD: Müşterinin SADECE VADELİ (ID=2) Hesaplarını Getir
        public async Task<IEnumerable<Hesap>> GetVadeliHesaplarByMusteriIdAsync(int musteriId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var sql = @"
                SELECT * FROM Hesap 
                WHERE MusteriId = @MusteriId 
                  AND HesapTuruId = 2
                  AND Aktif = 1
                ORDER BY VadeBaslangicTarihi DESC";

            return await connection.QueryAsync<Hesap>(sql, new { MusteriId = musteriId });
        }

        // 2. IBAN ile Hesap Bul
        public async Task<Hesap> GetByIbanAsync(string iban)
        {
            using var connection = _connectionFactory.CreateConnection();

            // DÜZELTME: Senin tablonda sütun adı 'Iban' olduğu için burayı da düzelttim.
            var sql = "SELECT * FROM Hesap WHERE Iban = @Iban";

            return await connection.QueryFirstOrDefaultAsync<Hesap>(sql, new { Iban = iban });
        }

        // 3. Para Transferi
        // 1. GÜNCELLENMİŞ TRANSFER METODU (Açıklama parametresi eklendi ve Hareket kaydı yapıyor)
        public async Task TransferYapAsync(int gonderenHesapId, int aliciHesapId, decimal tutar, string aciklama)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // A. Gönderenden Parayı Düş
                await connection.ExecuteAsync(
                    "UPDATE Hesap SET Bakiye = Bakiye - @Tutar WHERE Id = @Id",
                    new { Tutar = tutar, Id = gonderenHesapId }, transaction);

                // B. Gönderen için "Giden Para" Kaydı (Tutar Eksi Olarak Kaydedilir)
                await connection.ExecuteAsync(@"
            INSERT INTO HesapHareket (HesapId, IslemTuru, Tutar, Aciklama, Tarih) 
            VALUES (@Id, 'Para Transferi', @Tutar, @Aciklama, NOW())",
                    new { Id = gonderenHesapId, Tutar = -tutar, Aciklama = "Giden: " + aciklama }, transaction);

                // C. Alıcıya Parayı Ekle
                await connection.ExecuteAsync(
                    "UPDATE Hesap SET Bakiye = Bakiye + @Tutar WHERE Id = @Id",
                    new { Tutar = tutar, Id = aliciHesapId }, transaction);

                // D. Alıcı için "Gelen Para" Kaydı (Tutar Artı Olarak Kaydedilir)
                await connection.ExecuteAsync(@"
            INSERT INTO HesapHareket (HesapId, IslemTuru, Tutar, Aciklama, Tarih) 
            VALUES (@Id, 'Para Transferi', @Tutar, @Aciklama, NOW())",
                    new { Id = aliciHesapId, Tutar = tutar, Aciklama = "Gelen: " + aciklama }, transaction);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // 2. YENİ METOD: HAREKETLERİ LİSTELE
        public async Task<IEnumerable<HesapHareket>> GetHareketlerByHesapIdAsync(int hesapId)
        {
            using var connection = _connectionFactory.CreateConnection();

            // En son yapılan işlem en üstte görünsün (DESC)
            var sql = "SELECT * FROM HesapHareket WHERE HesapId = @HesapId ORDER BY Tarih DESC";

            return await connection.QueryAsync<HesapHareket>(sql, new { HesapId = hesapId });
        }
        public async Task VadeliHesapAcAsync(int vadesizHesapId, decimal tutar, int gunSayisi, decimal faizOrani)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // 1. ADIM: Kaynak (Vadesiz) hesaptan parayı düş
                // Tablo adı 'Hesap'
                var sqlDus = "UPDATE Hesap SET Bakiye = Bakiye - @Tutar WHERE Id = @Id";
                await connection.ExecuteAsync(sqlDus, new { Tutar = tutar, Id = vadesizHesapId }, transaction);

                // 2. ADIM: Vadesiz hesabın sahibini (MusteriId) bul
                var musteriId = await connection.QueryFirstAsync<int>(
                    "SELECT MusteriId FROM Hesap WHERE Id = @Id",
                    new { Id = vadesizHesapId }, transaction);

                // 3. ADIM: Yeni Vadeli Hesap Oluştur
                string yeniIban = "TRVADELI" + new Random().Next(100000, 999999);
                var vadeBitis = DateTime.Now.AddDays(gunSayisi);

                // --- DÜZELTME BURADA ---
                // SQL sorgusundan ve parametrelerden 'HesapNo' alanını tamamen çıkardık.
                // Sadece 'Iban' kullanıyoruz.
                var sqlOlustur = @"
            INSERT INTO Hesap 
            (MusteriId, HesapTuruId, Iban, Bakiye, ParaBirimi, VadeBaslangicTarihi, VadeBitisTarihi, Aktif)
            VALUES 
            (@MusteriId, 2, @Iban, @Bakiye, 'TRY', NOW(), @VadeBitis, 1)";

                await connection.ExecuteAsync(sqlOlustur, new
                {
                    MusteriId = musteriId,
                    Iban = yeniIban,
                    Bakiye = tutar,
                    VadeBitis = vadeBitis
                }, transaction);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task VadeyiBozAsync(int vadeliHesapId, int musteriId)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            // İşlemlerin hepsi ya yapılsın ya hiç yapılmasın diye Transaction açıyoruz
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // 1. Bozulacak Vadeli Hesabın Bilgilerini Al
                var vadeliHesap = await connection.QueryFirstOrDefaultAsync<Hesap>(
                    "SELECT * FROM Hesap WHERE Id = @Id",
                    new { Id = vadeliHesapId }, transaction);

                if (vadeliHesap == null) throw new Exception("Hesap bulunamadı.");

                // 2. Paranın Aktarılacağı Vadesiz Hesabı Bul (İlk bulduğunu seçiyoruz)
                var vadesizHesap = await connection.QueryFirstOrDefaultAsync<Hesap>(
                    "SELECT * FROM Hesap WHERE MusteriId = @MusteriId AND HesapTuruId = 1 LIMIT 1",
                    new { MusteriId = musteriId }, transaction);

                if (vadesizHesap == null) throw new Exception("Paranın aktarılacağı vadesiz bir hesap bulunamadı.");

                // 3. Parayı Vadesiz Hesaba Aktar
                await connection.ExecuteAsync(
                    "UPDATE Hesap SET Bakiye = Bakiye + @Tutar WHERE Id = @Id",
                    new { Tutar = vadeliHesap.Bakiye, Id = vadesizHesap.Id }, transaction);

                // 4. Vadeli Hesabı Sil (Veya istersen Durum=Pasif yapabilirsin, şimdilik siliyoruz)
                await connection.ExecuteAsync(
                    "DELETE FROM Hesap WHERE Id = @Id",
                    new { Id = vadeliHesapId }, transaction);

                // İşlemi onayla
                await transaction.CommitAsync();
            }
            catch
            {
                // Hata varsa her şeyi geri al
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Tüm Hesaplarını Getir (Vadeli + Vadesiz)
        public async Task<IEnumerable<Hesap>> GetHesaplarimAsync(int musteriId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var sql = @"
                SELECT * FROM Hesap 
                WHERE MusteriId = @MusteriId 
                  AND Aktif = 1
                ORDER BY VadeBaslangicTarihi DESC";
            return await connection.QueryAsync<Hesap>(sql, new { MusteriId = musteriId });
        }

        // Vadesiz Hesaplarını Getir
        public async Task<IEnumerable<Hesap>> GetVadesizHesaplarimAsync(int musteriId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var sql = @"
                SELECT * FROM Hesap 
                WHERE MusteriId = @MusteriId 
                  AND HesapTuruId = 1
                  AND Aktif = 1
                ORDER BY Id DESC";
            return await connection.QueryAsync<Hesap>(sql, new { MusteriId = musteriId });
        }

        // Vadeli Hesaplarını Getir
        public async Task<IEnumerable<Hesap>> GetVadeliHesaplarimAsync(int musteriId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var sql = @"
                SELECT * FROM Hesap 
                WHERE MusteriId = @MusteriId 
                  AND HesapTuruId = 2
                  AND Aktif = 1
                ORDER BY VadeBaslangicTarihi DESC";
            return await connection.QueryAsync<Hesap>(sql, new { MusteriId = musteriId });
        }

        // Hareketleri Getir (Islem yerine)
      
    }
}