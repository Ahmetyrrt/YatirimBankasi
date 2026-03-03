using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class BankaKarti
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int HesapId { get; set; }   // Kartın bağlı olduğu vadesiz hesap

        public string KartNumarasi { get; set; }
        public string SonKullanmaAy { get; set; }
        public string SonKullanmaYil { get; set; }
        public string Cvv { get; set; }
        public bool Aktif { get; set; } = true;

        public Musteri Musteri { get; set; }
        public Hesap Hesap { get; set; }
    }
}
