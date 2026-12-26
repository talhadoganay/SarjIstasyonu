using System;
using System.Windows.Forms;

namespace SarjIstasyonu
{
    public partial class AracFormu : Form
    {
        Istasyon istasyon;
        public Arac SecilenArac { get; private set; }

        public AracFormu(Istasyon istasyon)
        {
            InitializeComponent();
            this.istasyon = istasyon;
            foreach (Arac arac in istasyon.Araclar)
                SatirEkle(arac);
        }

        private void SatirEkle(Arac arac)
        {
            int sira = dgvAraclar.Rows.Add(arac.Plaka, arac.MarkaModel,
                arac.BataryaKapasitesi.ToString("0.##"));
            dgvAraclar.Rows[sira].Tag = arac;
            dgvAraclar.CurrentCell = dgvAraclar.Rows[sira].Cells[0];
            btnSec.Enabled = true;
            btnSec.BackColor = System.Drawing.Color.FromArgb(21, 49, 70);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                numKapasite.Value = Math.Round(numKapasite.Value, 2, MidpointRounding.AwayFromZero);
                Arac arac = new Arac(txtPlaka.Text, txtModel.Text, numKapasite.Value);
                istasyon.AracEkle(arac);
                SatirEkle(arac);
                SecilenArac = arac;
                txtPlaka.Clear();
                txtModel.Clear();
                txtPlaka.Focus();
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Araç eklenemedi");
            }
        }

        private void btnSec_Click(object sender, EventArgs e)
        {
            if (dgvAraclar.CurrentRow == null)
                return;

            SecilenArac = (Arac)dgvAraclar.CurrentRow.Tag;
            Close();
        }

        private void dgvAraclar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnSec.PerformClick();
        }
    }
}
