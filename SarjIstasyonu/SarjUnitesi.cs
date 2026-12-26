using System;

namespace SarjIstasyonu
{
    public abstract class SarjUnitesi : IKayit
    {
        public string UniteNo { get; private set; }
        public decimal MaksimumGuc { get; private set; }
        public abstract string UniteTuru { get; }

        protected SarjUnitesi(string uniteNo, decimal guc)
        {
            if (string.IsNullOrWhiteSpace(uniteNo) || uniteNo.IndexOfAny(new[] { '\t', '\r', '\n' }) >= 0)
                throw new ArgumentException("Ünite adı veya numarası girin.");

            if (guc <= 0)
                throw new ArgumentException("Şarj gücü sıfırdan büyük olmalı.");

            UniteNo = uniteNo.Trim();
            MaksimumGuc = guc;
        }

        public static SarjUnitesi Olustur(string no, string tur, decimal guc)
        {
            if (tur == "AC")
                return new AcUnitesi(no, guc);
            if (tur == "DC")
                return new DcUnitesi(no, guc);

            throw new ArgumentException("Ünite türünü seçin.");
        }

        public override string ToString()
        {
            return UniteNo + " - " + UniteTuru + " (" + MaksimumGuc.ToString("0.##") + " kW)";
        }

        public string DosyaSatiri()
        {
            return string.Join("\t", "Unite", UniteNo, UniteTuru, MaksimumGuc);
        }
    }

    public class AcUnitesi : SarjUnitesi
    {
        public AcUnitesi(string no, decimal guc) : base(no, guc) { }

        public override string UniteTuru
        {
            get { return "AC"; }
        }
    }

    public class DcUnitesi : SarjUnitesi
    {
        public DcUnitesi(string no, decimal guc) : base(no, guc) { }

        public override string UniteTuru
        {
            get { return "DC"; }
        }
    }
}
