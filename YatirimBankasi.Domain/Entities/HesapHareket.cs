using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace YatirimBankasi.Domain.Entities
{
    public class HesapHareket
    {
        public int Id { get; set; }
        public int HesapId { get; set; }
        public string IslemTuru { get; set; }
        public decimal Tutar { get; set; }
        public string Aciklama { get; set; }
        public DateTime Tarih { get; set; }
    }
}
