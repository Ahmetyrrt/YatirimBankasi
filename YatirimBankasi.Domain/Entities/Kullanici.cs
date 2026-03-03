using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class Kullanici
    {
        
        
            public int Id { get; set; }
            public string AdSoyad { get; set; }
            public string Eposta { get; set; }
            public string ParolaHash { get; set; }
            public bool Aktif { get; set; }
            public DateTime OlusturmaTarihi { get; set; }

            public ICollection<KullaniciRol> Roller { get; set; }

            public Kullanici()
            {
                Roller = new List<KullaniciRol>();
                Aktif = true;
                OlusturmaTarihi = DateTime.Now;
            }
        
    }
}
