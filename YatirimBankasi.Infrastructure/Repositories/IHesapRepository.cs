using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YatirimBankasi.Domain.Entities;

namespace YatirimBankasi.Infrastructure.Repositories
{
    public interface IHesapRepository
    {
        Task<IEnumerable<Hesap>> GetByMusteriIdAsync(int musteriId);
        Task<IEnumerable<Hesap>> GetVadeliHesaplarByMusteriIdAsync(int musteriId);
        Task<IEnumerable<Hesap>> GetHesaplarimAsync(int musteriId);
        Task<IEnumerable<Hesap>> GetVadeliHesaplarimAsync(int musteriId);
        Task<IEnumerable<Hesap>> GetVadesizHesaplarimAsync(int musteriId);
        Task TransferYapAsync(int gonderenHesapId, int aliciHesapId, decimal tutar, string aciklama);
        Task<Hesap> GetByIbanAsync(string iban);
        Task VadeliHesapAcAsync(int vadesizHesapId, decimal tutar, int gunSayisi, decimal faizOrani);
        Task VadeyiBozAsync(int vadeliHesapId, int musteriId);
        //Task<IEnumerable<Islem>> GetHareketlerByHesapIdAsync(int hesapId);
        Task<IEnumerable<HesapHareket>> GetHareketlerByHesapIdAsync(int hesapId);
    }
}