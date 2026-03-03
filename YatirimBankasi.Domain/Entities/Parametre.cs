using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class Parametre
    {
        public int Id { get; set; }
        public string Anahtar { get; set; }
        public string Deger { get; set; }
        public string Aciklama { get; set; }
    }
}
