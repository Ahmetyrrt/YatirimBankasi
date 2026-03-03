using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class Hesap
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int HesapTuruId { get; set; }    
        public string Iban {  get; set; }=string.Empty;
        public string ParaBirimi { get; set; } = "TRY";
        public decimal Bakiye { get; set; } = 0;
        public bool Aktif {  get; set; } = true;
        public DateTime? VadeBaslangıcTarihi { get; set; }
        public DateTime? VadeBitisTarihi { get; set; }
      
        public Musteri Musteri { get; set; }
        public HesapTuru HesapTuru { get; set; }
        public ICollection<Islem> Islemler { get; set; }

        public Hesap()
        {
            Islemler = new List<Islem>();  // Null referans hatasını önlemek amacıyla
        }
    }
}
