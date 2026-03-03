using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class HesapTuru
    {
        public int Id { get; set; }
        public string Kod { get; set; }
        public string Ad {  get; set; }
        public decimal? YillikFaizOranı { get; set; }

        public ICollection <Hesap> Hesaplar { get; set; }
        public HesapTuru()
        {
            Hesaplar = new List<Hesap>();
        }
    }
}
