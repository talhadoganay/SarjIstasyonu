using System;
using System.IO;
using System.Linq;
using System.Text;

namespace SarjIstasyonu
{
    static class KayitDosyasi
    {
        static readonly string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SarjIstasyonu");

        static readonly string dosya = Path.Combine(klasor, "Kayitlar.txt");

        public static void Yaz(IKayit kayit)
        {
            Directory.CreateDirectory(klasor);
            File.AppendAllText(dosya, kayit.DosyaSatiri() + Environment.NewLine, Encoding.UTF8);
        }

        public static Istasyon Oku()
        {
            Istasyon istasyon = new Istasyon();

            if (!File.Exists(dosya))
                return istasyon;

            foreach (string satir in File.ReadLines(dosya, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(satir))
                    continue;

                string[] alan = satir.Split('\t');

                if (alan[0] == "Arac" && alan.Length == 4)
                {
                    Arac arac = new Arac(alan[1], alan[2], decimal.Parse(alan[3]));
                    istasyon.Araclar.Add(arac);
                }
                else if (alan[0] == "Unite" && alan.Length == 4)
                {
                    SarjUnitesi unite = SarjUnitesi.Olustur(alan[1], alan[2], decimal.Parse(alan[3]));
                    istasyon.Uniteler.Add(unite);
                }
                else if (alan[0] == "Islem" && alan.Length == 6)
                {
                    Arac arac = istasyon.Araclar.First(a => a.Plaka == alan[1]);
                    SarjUnitesi unite = istasyon.Uniteler.First(u => u.UniteNo == alan[2]);
                    SarjIslemi islem = new SarjIslemi(arac, unite, int.Parse(alan[3]),
                        decimal.Parse(alan[4]), DateTime.Parse(alan[5]));
                    istasyon.Islemler.Add(islem);
                }
                else
                {
                    throw new InvalidDataException("Geçersiz kayıt satırı bulundu.");
                }
            }
            return istasyon;
        }
    }
}
