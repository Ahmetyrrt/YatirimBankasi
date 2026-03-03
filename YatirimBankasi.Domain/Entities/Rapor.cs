using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class Rapor
    {
        public int Id { get; set; }
        public string Tip { get; set; }
        public DateTime Tarih { get; set; }
        public string VeriJson { get; set; }
        public DateTime OlusturmaTarihi { get; set; }

        public Rapor()
        {
            OlusturmaTarihi = DateTime.Now;
        }
    }
}
