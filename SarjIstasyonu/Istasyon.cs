using System;
using System.Collections.Generic;
using System.Linq;

namespace SarjIstasyonu
{
    public class Istasyon
    {
        public List<Arac> Araclar { get; private set; }
        public List<SarjUnitesi> Uniteler { get; private set; }
        public List<SarjIslemi> Islemler { get; private set; }

        public Istasyon()
        {
            Araclar = new List<Arac>();
            Uniteler = new List<SarjUnitesi>();
            Islemler = new List<SarjIslemi>();
        }

        public void AracEkle(Arac arac)
        {
            if (Araclar.Any(a => a.Plaka == arac.Plaka))
                throw new ArgumentException("Bu plaka zaten kayıtlı.");

            KayitDosyasi.Yaz(arac);
            Araclar.Add(arac);
        }

        private string UniteKodu(string no)
        {
            return no.Replace(" ", "").Replace('İ', 'I').Replace('ı', 'I').ToUpperInvariant();
        }

        public void UniteEkle(SarjUnitesi unite)
        {
            string no = UniteKodu(unite.UniteNo);
            if (Uniteler.Any(u => UniteKodu(u.UniteNo) == no))
                throw new ArgumentException("Bu ünite zaten kayıtlı.");

            KayitDosyasi.Yaz(unite);
            Uniteler.Add(unite);
        }

        public void IslemKaydet(SarjIslemi islem)
        {
            if (Islemler.Contains(islem))
                throw new ArgumentException("Bu işlem daha önce kaydedildi.");

            KayitDosyasi.Yaz(islem);
            Islemler.Add(islem);
        }

        public List<SarjIslemi> IslemAra(string plaka)
        {
            string aranan = plaka.Replace(" ", "").ToUpperInvariant();
            return Islemler.Where(i => i.Arac.Plaka.Replace(" ", "").Contains(aranan))
                           .OrderByDescending(i => i.Tarih).ToList();
        }
    }
}
