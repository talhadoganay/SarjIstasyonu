using System;

namespace SarjIstasyonu
{
    public class SarjIslemi : IKayit
    {
        public Arac Arac { get; private set; }
        public SarjUnitesi SarjUnitesi { get; private set; }
        public int SarjSuresi { get; private set; }
        public decimal BirimFiyat { get; private set; }
        public DateTime Tarih { get; private set; }

        public decimal TuketilenEnerji
        {
            get { return EnerjiHesapla(); }
        }

        public decimal ToplamUcret
        {
            get { return UcretHesapla(); }
        }

        public SarjIslemi(Arac arac, SarjUnitesi unite, int sure, decimal fiyat)
            : this(arac, unite, sure, fiyat, DateTime.Now) { }

        public SarjIslemi(Arac arac, SarjUnitesi unite, int sure, decimal fiyat, DateTime tarih)
        {
            if (arac == null || unite == null)
                throw new ArgumentException("Araç ve şarj ünitesi seçin.");

            if (sure <= 0 || fiyat <= 0)
                throw new ArgumentException("Süre ve birim fiyat sıfırdan büyük olmalı.");

            Arac = arac;
            SarjUnitesi = unite;
            SarjSuresi = sure;
            BirimFiyat = fiyat;
            Tarih = tarih;
        }

        public decimal EnerjiHesapla()
        {
            decimal enerji = SarjUnitesi.MaksimumGuc * SarjSuresi / 60m;
            return Math.Min(enerji, Arac.BataryaKapasitesi);
        }

        public decimal UcretHesapla()
        {
            return Math.Round(TuketilenEnerji * BirimFiyat, 2, MidpointRounding.AwayFromZero);
        }

        public string DosyaSatiri()
        {
            return string.Join("\t", "Islem", Arac.Plaka, SarjUnitesi.UniteNo,
                SarjSuresi, BirimFiyat, Tarih.ToString("s"));
        }
    }
}
