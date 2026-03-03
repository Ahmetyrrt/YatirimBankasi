using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Domain.Interfaces;
using YatirimBankasi.Infrastructure.Database;

namespace YatirimBankasi.Infrastructure.Repositories
{
    public class MusteriRepository : IMusteriRepository
    {
        private readonly MySqlConnectionFactory _factory;

        public MusteriRepository(MySqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<IEnumerable<Musteri>> GetAllAsync()
        {
            using var conn = _factory.CreateConnection();
            return await conn.QueryAsync<Musteri>("SELECT * FROM Musteri");
        }

        public async Task<Musteri?> GetByIdAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Musteri>(
                "SELECT * FROM Musteri WHERE Id = @id",
                new { id }
            );
        }

        public async Task<IEnumerable<Musteri>> GetBySubeAsync(int subeId)
        {
            using var conn = _factory.CreateConnection();
            return await conn.QueryAsync<Musteri>(
                "SELECT * FROM Musteri WHERE SubeId = @subeId",
                new { subeId }
            );
        }

        public async Task AddAsync(Musteri musteri)
        {
            using var conn = _factory.CreateConnection();

            // DÜZELTME: Veritabanında 'Parola' sütunu yoksa 'Sifre'dir.
            // SQL sorgusunu 'Sifre' olarak güncelledim.
            string sql = @"INSERT INTO Musteri
                (TCKN, Ad, Soyad, DogumTarihi, Telefon, Email, KayitTarihi, SubeId, Sifre)
                VALUES
                (@TCKN, @Ad, @Soyad, @DogumTarihi, @Telefon, @Email, @KayitTarihi, @SubeId, @Sifre)";

            await conn.ExecuteAsync(sql, musteri);
        }

        public async Task UpdateAsync(Musteri musteri)
        {
            using var conn = _factory.CreateConnection();

            string sql = @"UPDATE Musteri SET
                TCKN = @TCKN,
                Ad = @Ad,
                Soyad = @Soyad,
                Telefon = @Telefon,
                Email = @Email,
                SubeId = @SubeId
                WHERE Id = @Id";

            await conn.ExecuteAsync(sql, musteri);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync("DELETE FROM Musteri WHERE Id = @id", new { id });
        }

        // 🔐 LOGIN METODU
        public async Task<Musteri> LoginAsync(string tckn, string sifre)
        {
            using var conn = _factory.CreateConnection();

            // DÜZELTME: 'Parola' yerine 'Sifre' yazdık.
            // NOT: Parametre olarak '@sifre' gönderiyoruz.
            string sql = @"
                SELECT *
                FROM Musteri
                WHERE TCKN = @tckn
                  AND Sifre = @sifre
                LIMIT 1;
            ";

            return await conn.QueryFirstOrDefaultAsync<Musteri>(
                sql,
                new { tckn, sifre }
            );
        }
    }
}