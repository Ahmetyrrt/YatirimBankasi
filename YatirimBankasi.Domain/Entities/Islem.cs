using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class Islem
    {
        public int Id { get; set; }
        public int HesapId { get; set; }
        public int IslemTuruId { get; set; }
        public decimal Tutar { get; set; }
        public string ParaBirimi { get; set; }
        public DateTime IslemZamani { get; set; }
        public string Acıklama { get; set; }
        public Hesap Hesap { get; set; }
        public IslemTuru Islemturu { get; set; }
        public Islem()
        {
            ParaBirimi = "TRY";
            IslemZamani = DateTime.Now;
        }
    }
}
