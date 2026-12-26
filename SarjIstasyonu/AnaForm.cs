using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SarjIstasyonu
{
    public partial class AnaForm : Form
    {
        Istasyon istasyon;
        SarjIslemi sonIslem;

        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            try
            {
                istasyon = KayitDosyasi.Oku();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kayıtlar okunamadı.\n" + hata.Message, "Dosya hatası");
                Close();
                return;
            }

            AraclariListele(istasyon.Araclar.FirstOrDefault());
            UniteleriListele(istasyon.Uniteler.FirstOrDefault());
            GecmisiGoster();
        }

        private void AraclariListele(Arac secilen)
        {
            cmbArac.Items.Clear();
            foreach (Arac arac in istasyon.Araclar)
                cmbArac.Items.Add(arac);

            if (secilen == null)
                cmbArac.Items.Add("Kayıtlı araç yok");

            cmbArac.SelectedIndex = secilen == null ? 0 : cmbArac.Items.IndexOf(secilen);
        }

        private void UniteleriListele(SarjUnitesi secilen)
        {
            cmbUnite.Items.Clear();
            foreach (SarjUnitesi unite in istasyon.Uniteler)
                cmbUnite.Items.Add(unite);

            if (secilen == null)
                cmbUnite.Items.Add("Kayıtlı ünite yok");

            cmbUnite.SelectedIndex = secilen == null ? 0 : cmbUnite.Items.IndexOf(secilen);
        }

        private void btnArac_Click(object sender, EventArgs e)
        {
            using (AracFormu form = new AracFormu(istasyon))
            {
                form.ShowDialog(this);
                if (form.SecilenArac != null)
                    AraclariListele(form.SecilenArac);
            }
        }

        private void btnUnite_Click(object sender, EventArgs e)
        {
            using (UniteFormu form = new UniteFormu(istasyon))
            {
                form.ShowDialog(this);
                if (form.SecilenUnite != null)
                    UniteleriListele(form.SecilenUnite);
            }
        }

        private void DurumGoster(string durum)
        {
            lblDurum.Text = durum;
            btnKaydet.Enabled = sonIslem != null;
            btnKaydet.BackColor = btnKaydet.Enabled
                ? Color.FromArgb(5, 117, 101) : Color.FromArgb(202, 224, 217);
        }

        private void GirisDegisti(object sender, EventArgs e)
        {
            sonIslem = null;
            DurumGoster("Bekliyor");
            lblEnerji.Text = "— kWh";
            lblUcret.Text = "— TL";
            Arac arac = cmbArac.SelectedItem as Arac;
            lblKapasite.Text = arac == null ? "" : "Batarya kapasitesi   " +
                arac.BataryaKapasitesi.ToString("0.##") + " kWh";
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            Arac arac = cmbArac.SelectedItem as Arac;
            SarjUnitesi unite = cmbUnite.SelectedItem as SarjUnitesi;

            if (arac == null || unite == null)
            {
                MessageBox.Show("Önce bir araç ve şarj ünitesi ekleyin.", "Eksik kayıt");
                return;
            }

            numSure.Value = Math.Round(numSure.Value, 0, MidpointRounding.AwayFromZero);
            numFiyat.Value = Math.Round(numFiyat.Value, 2, MidpointRounding.AwayFromZero);

            try
            {
                sonIslem = new SarjIslemi(arac, unite, (int)numSure.Value, numFiyat.Value);
                lblEnerji.Text = sonIslem.TuketilenEnerji.ToString("N2") + " kWh";
                lblUcret.Text = sonIslem.ToplamUcret.ToString("N2") + " TL";
                DurumGoster("Hesaplandı");
                if (sonIslem.TuketilenEnerji == arac.BataryaKapasitesi)
                    lblKapasite.Text = "Batarya sınırına ulaşıldı (" + arac.BataryaKapasitesi.ToString("0.##") + " kWh)";
            }
            catch (ArgumentException hata)
            {
                MessageBox.Show(hata.Message, "Şarj işlemi");
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (sonIslem == null)
                return;

            try
            {
                istasyon.IslemKaydet(sonIslem);
                sonIslem = null;
                DurumGoster("Kaydedildi");
                txtArama.Clear();
                GecmisiGoster();
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "İşlem kaydedilemedi");
            }
        }

        private void GecmisiGoster()
        {
            dgvGecmis.Rows.Clear();

            foreach (SarjIslemi islem in istasyon.IslemAra(txtArama.Text))
            {
                SarjUnitesi unite = islem.SarjUnitesi;
                dgvGecmis.Rows.Add(islem.Tarih.ToString("dd.MM.yyyy HH:mm"),
                    islem.Arac.Plaka, unite.UniteNo + " / " + unite.UniteTuru,
                    unite.MaksimumGuc.ToString("0.##"), islem.SarjSuresi,
                    islem.BirimFiyat.ToString("N2"), islem.TuketilenEnerji.ToString("N2"),
                    islem.ToplamUcret.ToString("N2"));
            }

            dgvGecmis.ClearSelection();
            lblBos.Visible = dgvGecmis.Rows.Count == 0;
            lblBos.Text = istasyon.Islemler.Count == 0 ? "Henüz işlem yok." : "Bu plakayla eşleşen kayıt yok.";
            lblAdet.Text = istasyon.Islemler.Count.ToString();
            lblGelir.Text = istasyon.Islemler.Sum(i => i.ToplamUcret).ToString("N2") + " TL";
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            GecmisiGoster();
        }

        private void pnlLogo_Paint(object sender, PaintEventArgs e)
        {
            Point[] noktalar = { new Point(20, 1), new Point(3, 22), new Point(14, 22),
                new Point(10, 38), new Point(31, 15), new Point(19, 15) };
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (Brush firca = new SolidBrush(Color.FromArgb(91, 235, 188)))
                e.Graphics.FillPolygon(firca, noktalar);
        }
    }
}
