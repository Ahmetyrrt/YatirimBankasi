using System;

namespace YatirimBankasi.Domain.Entities
{
    public class Yatirim
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int YatirimTuruId { get; set; }
        public decimal Miktar { get; set; }
        public decimal OrtalamaMaliyet { get; set; }
        public DateTime GuncellemeTarihi { get; set; }

        public Musteri Musteri { get; set; }
        public YatirimTuru YatirimTuru { get; set; }

        public Yatirim()
        {
            GuncellemeTarihi = DateTime.Now;
        }
    }
}
