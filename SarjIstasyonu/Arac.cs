using System;
using System.Text.RegularExpressions;

namespace SarjIstasyonu
{
    public class Arac : IKayit
    {
        public string Plaka { get; private set; }
        public string MarkaModel { get; private set; }
        public decimal BataryaKapasitesi { get; private set; }

        public Arac(string plaka, string markaModel, decimal kapasite)
        {
            string metin = (plaka ?? "").Replace(" ", "").ToUpperInvariant();
            Match sonuc = Regex.Match(metin, @"^(0[1-9]|[1-7][0-9]|8[01])([A-Z]{1,3})([0-9]{2,5})\z");

            if (!sonuc.Success)
                throw new ArgumentException("Plakayı 17 ABC 123 biçiminde girin.");

            if (string.IsNullOrWhiteSpace(markaModel) || markaModel.IndexOfAny(new[] { '\t', '\r', '\n' }) >= 0)
                throw new ArgumentException("Aracın markasını ve modelini girin.");

            if (kapasite <= 0)
                throw new ArgumentException("Batarya kapasitesi sıfırdan büyük olmalı.");

            Plaka = sonuc.Groups[1].Value + " " + sonuc.Groups[2].Value + " " + sonuc.Groups[3].Value;
            MarkaModel = markaModel.Trim();
            BataryaKapasitesi = kapasite;
        }

        public override string ToString()
        {
            return Plaka + " - " + MarkaModel;
        }

        public string DosyaSatiri()
        {
            return string.Join("\t", "Arac", Plaka, MarkaModel, BataryaKapasitesi);
        }
    }
}
