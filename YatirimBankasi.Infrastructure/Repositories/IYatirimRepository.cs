using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YatirimBankasi.Domain.Entities;

namespace YatirimBankasi.Infrastructure.Repositories
{
    public interface IYatirimRepository
    {
        Task<IEnumerable<Yatirim>> GetPortfoyAsync(int musteriId);
        Task<IEnumerable<Yatirim>> GetYatirimlarimAsync(int musteriId);
        Task YatirimYapAsync(int musteriId, int yatirimTuruId, decimal miktar, decimal alisFiyati, int vadesizHesapId, decimal toplamTutar);
        Task SatisYapAsync(int musteriId, int yatirimTuruId, decimal miktar, int vadesizHesapId, decimal toplamTutar);
    }
}
