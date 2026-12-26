using System;
using System.Windows.Forms;

namespace SarjIstasyonu
{
    public partial class UniteFormu : Form
    {
        Istasyon istasyon;
        public SarjUnitesi SecilenUnite { get; private set; }

        public UniteFormu(Istasyon istasyon)
        {
            InitializeComponent();
            this.istasyon = istasyon;
            cmbTur.SelectedIndex = 0;
            foreach (SarjUnitesi unite in istasyon.Uniteler)
                SatirEkle(unite);
        }

        private void SatirEkle(SarjUnitesi unite)
        {
            int sira = dgvUniteler.Rows.Add(unite.UniteNo, unite.UniteTuru,
                unite.MaksimumGuc.ToString("0.##"));
            dgvUniteler.Rows[sira].Tag = unite;
            dgvUniteler.CurrentCell = dgvUniteler.Rows[sira].Cells[0];
            btnSec.Enabled = true;
            btnSec.BackColor = System.Drawing.Color.FromArgb(21, 49, 70);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                numGuc.Value = Math.Round(numGuc.Value, 2, MidpointRounding.AwayFromZero);
                SarjUnitesi unite = SarjUnitesi.Olustur(txtNo.Text, cmbTur.Text, numGuc.Value);
                istasyon.UniteEkle(unite);
                SatirEkle(unite);
                SecilenUnite = unite;
                txtNo.Clear();
                txtNo.Focus();
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Ünite eklenemedi");
            }
        }

        private void btnSec_Click(object sender, EventArgs e)
        {
            if (dgvUniteler.CurrentRow == null)
                return;

            SecilenUnite = (SarjUnitesi)dgvUniteler.CurrentRow.Tag;
            Close();
        }

        private void dgvUniteler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnSec.PerformClick();
        }
    }
}
