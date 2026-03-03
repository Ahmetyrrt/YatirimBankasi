using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using YatirimBankasi.Domain.Entities;

namespace YatirimBankasi.Infrastructure.Repositories
{
    public interface IMusteriRepository
    {
        Task<Musteri> GetByIdAsync(int id);
        Task<IEnumerable<Musteri>> GetAllAsync();
        Task<Musteri?> LoginAsync(string tckn, string parola);
        Task AddAsync(Musteri musteri);
        Task UpdateAsync(Musteri musteri);
        Task DeleteAsync(int id);

        // Şubeye göre müşteri listeleme
        Task<IEnumerable<Musteri>> GetBySubeAsync(int subeId);
    }
}

