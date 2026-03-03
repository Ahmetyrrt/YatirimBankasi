using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class KurGunu
    {
        public int Id { get; set; }
        public DateTime Tarih {  get; set; }
        public decimal Usd { get; set; }
        public decimal Eur { get; set; }
        public string Kaynak { get; set; }
        public KurGunu()
        {
            Kaynak = "exchangerate.host";
        }
    }
}
