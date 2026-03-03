using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class KrediKarti
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }

        public string KartNumarasi { get; set; }
        public string SonKullanmaAy { get; set; }
        public string SonKullanmaYil { get; set; }
        public string Cvv { get; set; }
        public decimal GuncelBorc { get; set; }
        public decimal Limit { get; set; }
        public decimal KullanilabilirLimit { get; set; }
        public decimal GecikmeFaiziOrani { get; set; } = 2.4m;

        public bool Aktif { get; set; } = true;

        public Musteri Musteri { get; set; }

        public ICollection<KrediKartiHareketleri> Hareketler { get; set; } 


    }
}
