using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class YatirimTuru
    {
        public int Id { get; set; }
        public string Kod { get; set; }
        public string Ad {  get; set; }
        public ICollection<Yatirim> Yatırımlar { get; set; }
        public YatirimTuru()
        {
            Yatırımlar = new List<Yatirim>();
        }
    }
}
