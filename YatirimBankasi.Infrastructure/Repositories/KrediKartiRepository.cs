using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Infrastructure.Database;

namespace YatirimBankasi.Infrastructure.Repositories
{
    public class KrediKartiRepository : IKrediKartiRepository
    {
        private readonly MySqlConnectionFactory _connectionFactory;

        public KrediKartiRepository(MySqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // --- 1. MÜÞTERÝNÝN KARTLARINI GETÝR (Control Tarafýndan Kullanýlan Metot) ---
        public async Task<List<KrediKarti>> GetByMusteriIdAsync(int musteriId)
        {
            using var conn = _connectionFactory.CreateConnection();

            // DÝKKAT: Veritabanýnda 'KartLimiti' yazýyor ama C#'ta 'Limit'.
            // Bu yüzden 'AS Limit' diyerek Dapper'a yol gösteriyoruz.
            string sql = @"
                SELECT 
                    Id, MusteriId, KartNumarasi, 
                    SonKullanmaAy, SonKullanmaYil, Cvv, 
                    KartLimiti AS `Limit`,  /* <-- Ýsim Eþleþtirme */
                    KullanilabilirLimit, 
                    GecikmeFaiziOrani, Aktif
                FROM KrediKarti 
                WHERE MusteriId = @musteriId";

            var result = await conn.QueryAsync<KrediKarti>(sql, new { musteriId });
            return result.ToList();
        }

        // DevExpress UI için Alias Metodu
        public async Task<List<KrediKarti>> GetKrediKartlarimimAsync(int musteriId)
        {
            return await GetByMusteriIdAsync(musteriId);
        }

        // --- 2. TEK BÝR KART DETAYI ---
        public async Task<KrediKarti> GetByIdAsync(int id)
        {
            using var conn = _connectionFactory.CreateConnection();

            string sql = @"
                SELECT 
                    Id, MusteriId, KartNumarasi, 
                    SonKullanmaAy, SonKullanmaYil, Cvv, 
                    KartLimiti AS `Limit`, 
                    KullanilabilirLimit, GecikmeFaiziOrani, Aktif
                FROM KrediKarti WHERE Id = @id";

            return await conn.QueryFirstOrDefaultAsync<KrediKarti>(sql, new { id });
        }

        // --- 3. YENÝ KART OLUÞTURMA ---
        public async Task<int> CreateAsync(KrediKarti kart)
        {
            using var conn = _connectionFactory.CreateConnection();

            // Insert yaparken C# tarafýndaki 'Limit' property'sini 'KartLimiti' kolonuna yazýyoruz.
            string sql = @"
                INSERT INTO KrediKarti
                (MusteriId, KartNumarasi, SonKullanmaAy, SonKullanmaYil,
                 Cvv, KartLimiti, KullanilabilirLimit, GecikmeFaiziOrani, Aktif)
                VALUES
                (@MusteriId, @KartNumarasi, @SonKullanmaAy, @SonKullanmaYil,
                 @Cvv, @Limit, @KullanilabilirLimit, @GecikmeFaiziOrani, 1); /* Aktif=1 varsayýlan */

                SELECT LAST_INSERT_ID();
            ";

            return await conn.ExecuteScalarAsync<int>(sql, kart);
        }

        // --- 4. LÝMÝT GÜNCELLEME / BORÇ ÖDEME ---
        public async Task<bool> UpdateKullanilabilirLimitAsync(int kartId, decimal yeniLimit)
        {
            using var conn = _connectionFactory.CreateConnection();

            string sql = @"
                UPDATE KrediKarti
                SET KullanilabilirLimit = @yeniLimit
                WHERE Id = @kartId
            ";

            // Eðer 1 satýr etkilendiyse (baþarýlýysa) true döner
            return await conn.ExecuteAsync(sql, new { yeniLimit, kartId }) > 0;
        }
        // KrediKartiRepository.cs içine, en alta ekle:

        // Bu metodu sýnýfýn içine, en alta ekle:

        public async Task BorcOdeAsync(int kartId, int hesapId, decimal tutar)
        {
            using var conn = _connectionFactory.CreateConnection();
            await conn.OpenAsync();

            // BANKACILIK SIRRI: Transaction (Ya hep ya hiç)
            using var trans = await conn.BeginTransactionAsync();

            try
            {
                // 1. Hesabýn Bakiyesini Kontrol Et (Para var mý?)
                decimal mevcutBakiye = await conn.ExecuteScalarAsync<decimal>(
                    "SELECT Bakiye FROM Hesap WHERE Id = @Id",
                    new { Id = hesapId }, trans);

                if (mevcutBakiye < tutar)
                    throw new Exception("Seçili hesapta yeterli bakiye yok!");

                // 2. Hesaptan Parayý Düþ
                await conn.ExecuteAsync(
                    "UPDATE Hesap SET Bakiye = Bakiye - @Tutar WHERE Id = @Id",
                    new { Tutar = tutar, Id = hesapId }, trans);

                // 3. Kredi Kartý Borcunu Düþ (Kullanýlabilir Limiti Artýr)
                await conn.ExecuteAsync(
                    "UPDATE KrediKarti SET KullanilabilirLimit = KullanilabilirLimit + @Tutar WHERE Id = @Id",
                    new { Tutar = tutar, Id = kartId }, trans);

                // Hata çýkmadýysa onayla
                await trans.CommitAsync();
            }
            catch
            {
                // Hata varsa her þeyi iptal et (Parayý geri koy)
                await trans.RollbackAsync();
                throw; // Hatayý ekrana fýrlat
            }
        }
        // --- 5. KART HAREKETLERÝNÝ GETÝR ---
        public async Task<IEnumerable<KrediKartiHareketleri>> GetHareketlerByKartIdAsync(int kartId)
        {
            using var conn = _connectionFactory.CreateConnection();

            // Ensure the column names here match your Domain.KrediKartiHareket properties
            string sql = @"
        SELECT 
            Id, 
            KrediKartiId, 
            Aciklama, 
            Tutar, 
            Tarih 
        FROM kredikartihareketleri 
        WHERE KrediKartiId = @kartId 
        ORDER BY Tarih DESC";

            return await conn.QueryAsync<KrediKartiHareketleri>(sql, new { kartId });
        }
    }
}