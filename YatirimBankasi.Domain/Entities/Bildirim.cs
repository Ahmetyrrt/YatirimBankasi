using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class Bildirim
    {
        public int Id { get; set; }
        public int HedefKullaniciId { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public string Durum { get; set; }
        public DateTime OlusturmaTarihi { get; set; }

        public Kullanici HedefKullanici { get; set; }

        public Bildirim()
        {
            Durum = "okunmadi";
            OlusturmaTarihi = DateTime.Now;
        }
    }
}
