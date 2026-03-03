using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using YatirimBankasi.Domain; // KrediKartiHareket burada
using YatirimBankasi.Domain.Entities;

namespace YatirimBankasi.Infrastructure.Repositories
{
    public interface IKrediKartiRepository
    {
        Task<List<KrediKarti>> GetByMusteriIdAsync(int musteriId);
        Task<List<KrediKarti>> GetKrediKartlarimimAsync(int musteriId);
        Task<KrediKarti> GetByIdAsync(int id);
        Task<int> CreateAsync(KrediKarti kart);
        Task<bool> UpdateKullanilabilirLimitAsync(int kartId, decimal yeniLimit);
        Task BorcOdeAsync(int kartId, int hesapId, decimal tutar);

        // ---> DOĞRU OLAN SATIR BU (KrediKarti -> KrediKartiHareket OLMALI): <---
        Task<IEnumerable<KrediKartiHareketleri>> GetHareketlerByKartIdAsync(int kartId);
    }
}