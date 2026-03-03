using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace YatirimBankasi.Infrastructure.Services
{
    public class KurServisi
    {
        public class DovizKuru
        {
            public string Kod { get; set; }
            public string Ad { get; set; }
            public decimal Alis { get; set; }
            public decimal Satis { get; set; }
        }

        public List<DovizKuru> CanliKurlariGetir()
        {
            var kurlar = new List<DovizKuru>();
            string tcmbUrl = "https://www.tcmb.gov.tr/kurlar/today.xml";

            try
            {
                // Güvenlik protokolü (TCMB için gerekli)
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                var xmlDoc = new XmlDocument();
                xmlDoc.Load(tcmbUrl); // İnternetten çekmeye çalış

                // İnternet varsa burası çalışır
                var usd = ParseEt(xmlDoc, "USD");
                var eur = ParseEt(xmlDoc, "EUR");

                if (usd != null) kurlar.Add(usd);
                if (eur != null) kurlar.Add(eur);

                // Altın (Dolar'a endeksli simülasyon)
                if (usd != null)
                {
                    kurlar.Add(new DovizKuru
                    {
                        Kod = "GA",
                        Ad = "Gram Altın",
                        Alis = usd.Alis * 84.5m, // Örnek oran
                        Satis = usd.Satis * 85.0m
                    });
                }
            }
            catch (Exception)
            {
                // 🚨 İŞTE BURASI ÖNEMLİ: İNTERNET YOKSA BU DEVREYE GİRER 🚨
                kurlar.Clear();

                // Sabit Veriler (Safe Mode)
                kurlar.Add(new DovizKuru { Kod = "USD", Ad = "ABD Doları", Alis = 34.20m, Satis = 34.50m });
                kurlar.Add(new DovizKuru { Kod = "EUR", Ad = "Euro", Alis = 37.10m, Satis = 37.50m });
                kurlar.Add(new DovizKuru { Kod = "GA", Ad = "Gram Altın", Alis = 2900m, Satis = 2950m });
            }

            return kurlar;
        }

        private DovizKuru ParseEt(XmlDocument doc, string kod)
        {
            try
            {
                string xpath = $"Tarih_Date/Currency[@Kod='{kod}']";
                var node = doc.SelectSingleNode(xpath);
                if (node == null) return null;

                // Nokta/Virgül sorunu olmasın diye InvariantCulture kullanıyoruz
                var ci = CultureInfo.InvariantCulture;

                return new DovizKuru
                {
                    Kod = kod,
                    Ad = node.SelectSingleNode("Isim").InnerText,
                    Alis = decimal.Parse(node.SelectSingleNode("ForexBuying").InnerText.Replace(',', '.'), ci), // Garanti olsun diye replace
                    Satis = decimal.Parse(node.SelectSingleNode("ForexSelling").InnerText.Replace(',', '.'), ci)
                };
            }
            catch { return null; }
        }
    }
}