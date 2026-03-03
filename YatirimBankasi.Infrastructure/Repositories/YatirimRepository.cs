using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Infrastructure.Database;

namespace YatirimBankasi.Infrastructure.Repositories
{
    public class YatirimRepository : IYatirimRepository
    {
        private readonly MySqlConnectionFactory _connectionFactory;

        public YatirimRepository(MySqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Yatirim>> GetPortfoyAsync(int musteriId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var sql = @"SELECT y.*, t.Kod as YatirimAdi 
                        FROM Yatirim y
                        JOIN YatirimTuru t ON y.YatirimTuruId = t.Id
                        WHERE y.MusteriId = @MusteriId";
            return await connection.QueryAsync<Yatirim>(sql, new { MusteriId = musteriId });
        }

        public async Task YatirimYapAsync(int musteriId, int yatirimTuruId, decimal miktar, decimal alisFiyati, int vadesizHesapId, decimal toplamTutar)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // 1. TL Hesabından Parayı Düş
                await connection.ExecuteAsync("UPDATE Hesap SET Bakiye = Bakiye - @Tutar WHERE Id = @Id",
                    new { Tutar = toplamTutar, Id = vadesizHesapId }, transaction);

                // 2. Yatırımı Ekle veya Güncelle
                var mevcut = await connection.QueryFirstOrDefaultAsync<Yatirim>(
                    "SELECT * FROM Yatirim WHERE MusteriId = @MusteriId AND YatirimTuruId = @TurId",
                    new { MusteriId = musteriId, TurId = yatirimTuruId }, transaction);

                if (mevcut == null)
                {
                    await connection.ExecuteAsync(
                        "INSERT INTO Yatirim (MusteriId, YatirimTuruId, Miktar, OrtalamaMaliyet, GuncellemeTarihi) VALUES (@MusteriId, @TurId, @Miktar, @Maliyet, NOW())",
                        new { MusteriId = musteriId, TurId = yatirimTuruId, Miktar = miktar, Maliyet = alisFiyati }, transaction);
                }
                else
                {
                    // Ortalama Maliyet Hesabı
                    decimal yeniOrt = ((mevcut.Miktar * mevcut.OrtalamaMaliyet) + (miktar * alisFiyati)) / (mevcut.Miktar + miktar);
                    await connection.ExecuteAsync(
                        "UPDATE Yatirim SET Miktar = Miktar + @EkMiktar, OrtalamaMaliyet = @YeniOrt, GuncellemeTarihi = NOW() WHERE Id = @Id",
                        new { EkMiktar = miktar, YeniOrt = yeniOrt, Id = mevcut.Id }, transaction);
                }
                await transaction.CommitAsync();
            }
            catch { await transaction.RollbackAsync(); throw; }
        }
        public async Task SatisYapAsync(int musteriId, int yatirimTuruId, decimal miktar, int vadesizHesapId, decimal toplamTutar)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // 1. Önce müşterinin elinde bu kadar döviz/altın var mı kontrol et
                var mevcutYatirim = await connection.QueryFirstOrDefaultAsync<Yatirim>(
                    "SELECT * FROM Yatirim WHERE MusteriId = @MusteriId AND YatirimTuruId = @TurId",
                    new { MusteriId = musteriId, TurId = yatirimTuruId }, transaction);

                if (mevcutYatirim == null || mevcutYatirim.Miktar < miktar)
                {
                    throw new Exception("Satış işlemi için yeterli bakiyeniz (Döviz/Altın) yok!");
                }

                // 2. Yatırım Miktarını Düş (Ortalama maliyet değişmez, sadece miktar azalır)
                await connection.ExecuteAsync(
                    "UPDATE Yatirim SET Miktar = Miktar - @SatilanMiktar, GuncellemeTarihi = NOW() WHERE Id = @Id",
                    new { SatilanMiktar = miktar, Id = mevcutYatirim.Id }, transaction);

                // 3. Vadesiz Hesaba Parayı Ekle (TL Geldi)
                await connection.ExecuteAsync(
                    "UPDATE Hesap SET Bakiye = Bakiye + @Tutar WHERE Id = @HesapId",
                    new { Tutar = toplamTutar, HesapId = vadesizHesapId }, transaction);

                // Eğer miktar 0'a indiyse satırı silebilirsin (İsteğe bağlı, şimdilik dursun 0 gözüksün)

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw; // Hatayı yukarı fırlat ki ekranda mesaj gösterelim
            }
        }

        public async Task<IEnumerable<Yatirim>> GetYatirimlarimAsync(int musteriId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var sql = @"
                SELECT y.*, t.Kod as YatirimAdi 
                FROM Yatirim y
                JOIN YatirimTuru t ON y.YatirimTuruId = t.Id
                WHERE y.MusteriId = @MusteriId 
                  AND y.Miktar > 0
                ORDER BY y.GuncellemeTarihi DESC";
            return await connection.QueryAsync<Yatirim>(sql, new { MusteriId = musteriId });
        }
    }
}
