using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class KrediKartiHareketleri
    {
        public int Id { get; set; }
        public int KrediKartiId { get; set; }

        public string Aciklama { get; set; }
        public decimal Tutar { get; set; }
        public DateTime Tarih { get; set; }

        public KrediKarti KrediKarti { get; set; }
    }
}
