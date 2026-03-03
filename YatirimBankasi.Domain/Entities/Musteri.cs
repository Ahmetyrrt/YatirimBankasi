using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class Musteri
    {
        public int Id { get; set; }
        public string TCKN { get; set; }    
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public DateTime KayitTarihi { get; set; }= DateTime.Now;
        public int SubeId { get; set; }
        public string Sifre { get; set; }
        public Sube Sube { get; set; }

        public ICollection<Hesap> Hesaplar { get; set; }
        public Musteri()
        {
            Hesaplar = new List<Hesap>();
            KayitTarihi = DateTime.Now;
        }
    }
}
