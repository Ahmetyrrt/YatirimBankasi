using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Threading.Tasks;
using YatirimBankasi.Domain.Entities;

namespace YatirimBankasi.Domain.Interfaces
{
    public interface IMusteriLoginRepository
    {
        Task<Musteri?> LoginAsync(string tckn, string sifre);
    }
}

