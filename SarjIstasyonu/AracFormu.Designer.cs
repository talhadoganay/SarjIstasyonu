namespace SarjIstasyonu
{
    partial class AracFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlBilgiler = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblPlaka = new System.Windows.Forms.Label();
            this.txtPlaka = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblKapasite = new System.Windows.Forms.Label();
            this.numKapasite = new System.Windows.Forms.NumericUpDown();
            this.btnEkle = new System.Windows.Forms.Button();
            this.pnlKayitlar = new System.Windows.Forms.Panel();
            this.lblKayitlar = new System.Windows.Forms.Label();
            this.sutunPlaka = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sutunModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sutunKapasite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAraclar = new System.Windows.Forms.DataGridView();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnSec = new System.Windows.Forms.Button();
            this.pnlBilgiler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKapasite)).BeginInit();
            this.pnlKayitlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).BeginInit();
            this.SuspendLayout();

            this.pnlBilgiler.Location = new System.Drawing.Point(0, 0);
            this.pnlBilgiler.Name = "pnlBilgiler";
            this.pnlBilgiler.Size = new System.Drawing.Size(756, 138);
            this.pnlBilgiler.TabIndex = 0;
            this.pnlBilgiler.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlBilgiler);

            this.lblBaslik.Location = new System.Drawing.Point(19, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(450, 35);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yeni araç";
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlBilgiler.Controls.Add(this.lblBaslik);

            this.lblPlaka.Location = new System.Drawing.Point(20, 52);
            this.lblPlaka.Name = "lblPlaka";
            this.lblPlaka.Size = new System.Drawing.Size(145, 25);
            this.lblPlaka.TabIndex = 1;
            this.lblPlaka.Text = "Plaka";
            this.lblPlaka.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPlaka.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblPlaka.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlBilgiler.Controls.Add(this.lblPlaka);

            this.txtPlaka.Location = new System.Drawing.Point(21, 82);
            this.txtPlaka.Name = "txtPlaka";
            this.txtPlaka.Size = new System.Drawing.Size(145, 26);
            this.txtPlaka.TabIndex = 2;
            this.txtPlaka.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtPlaka.MaxLength = 14;
            this.txtPlaka.AccessibleName = "Plaka";
            this.pnlBilgiler.Controls.Add(this.txtPlaka);

            this.lblModel.Location = new System.Drawing.Point(179, 52);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(218, 25);
            this.lblModel.TabIndex = 3;
            this.lblModel.Text = "Marka ve model";
            this.lblModel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblModel.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblModel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlBilgiler.Controls.Add(this.lblModel);

            this.txtModel.Location = new System.Drawing.Point(180, 82);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(218, 26);
            this.txtModel.TabIndex = 4;
            this.txtModel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtModel.MaxLength = 42;
            this.txtModel.AccessibleName = "Marka ve model";
            this.pnlBilgiler.Controls.Add(this.txtModel);

            this.lblKapasite.Location = new System.Drawing.Point(410, 52);
            this.lblKapasite.Name = "lblKapasite";
            this.lblKapasite.Size = new System.Drawing.Size(182, 25);
            this.lblKapasite.TabIndex = 5;
            this.lblKapasite.Text = "Batarya (kWh)";
            this.lblKapasite.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKapasite.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblKapasite.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlBilgiler.Controls.Add(this.lblKapasite);

            this.numKapasite.Location = new System.Drawing.Point(411, 82);
            this.numKapasite.Name = "numKapasite";
            this.numKapasite.Size = new System.Drawing.Size(164, 26);
            this.numKapasite.TabIndex = 6;
            this.numKapasite.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.numKapasite.DecimalPlaces = 2;
            this.numKapasite.Maximum = 1000M;
            this.numKapasite.Increment = 1M;
            this.numKapasite.Value = 60M;
            this.numKapasite.AccessibleName = "Batarya kapasitesi";
            this.pnlBilgiler.Controls.Add(this.numKapasite);

            this.btnEkle.Location = new System.Drawing.Point(592, 77);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(143, 36);
            this.btnEkle.TabIndex = 7;
            this.btnEkle.Text = "Araç ekle";
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(5, 117, 101);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            this.pnlBilgiler.Controls.Add(this.btnEkle);

            this.pnlKayitlar.Location = new System.Drawing.Point(0, 150);
            this.pnlKayitlar.Name = "pnlKayitlar";
            this.pnlKayitlar.Size = new System.Drawing.Size(756, 317);
            this.pnlKayitlar.TabIndex = 1;
            this.pnlKayitlar.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlKayitlar);

            this.lblKayitlar.Location = new System.Drawing.Point(20, 10);
            this.lblKayitlar.Name = "lblKayitlar";
            this.lblKayitlar.Size = new System.Drawing.Size(500, 32);
            this.lblKayitlar.TabIndex = 0;
            this.lblKayitlar.Text = "Kayıtlı araçlar";
            this.lblKayitlar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblKayitlar.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblKayitlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlKayitlar.Controls.Add(this.lblKayitlar);

            this.dgvAraclar.Location = new System.Drawing.Point(21, 54);
            this.dgvAraclar.Name = "dgvAraclar";
            this.dgvAraclar.Size = new System.Drawing.Size(714, 188);
            this.dgvAraclar.TabIndex = 1;
            this.dgvAraclar.AllowUserToAddRows = false;
            this.dgvAraclar.AllowUserToDeleteRows = false;
            this.dgvAraclar.AllowUserToResizeRows = false;
            this.dgvAraclar.ReadOnly = true;
            this.dgvAraclar.MultiSelect = false;
            this.dgvAraclar.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvAraclar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAraclar.BackgroundColor = System.Drawing.Color.White;
            this.dgvAraclar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAraclar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAraclar.GridColor = System.Drawing.Color.FromArgb(229, 236, 239);
            this.dgvAraclar.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvAraclar.ColumnHeadersHeight = 35;
            this.dgvAraclar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAraclar.EnableHeadersVisualStyles = false;
            this.dgvAraclar.RowHeadersVisible = false;
            this.dgvAraclar.RowTemplate.Height = 33;
            this.dgvAraclar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAraclar.AccessibleName = "Kayıtlı araçlar";
            this.dgvAraclar.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(234, 240, 244);
            this.dgvAraclar.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(53, 78, 96);
            this.dgvAraclar.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(234, 240, 244);
            this.dgvAraclar.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(53, 78, 96);
            this.dgvAraclar.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvAraclar.ColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAraclar.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvAraclar.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.dgvAraclar.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(214, 244, 233);
            this.dgvAraclar.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(6, 103, 86);
            this.dgvAraclar.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.dgvAraclar.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(246, 249, 251);
            this.dgvAraclar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.sutunPlaka, this.sutunModel, this.sutunKapasite });
            this.dgvAraclar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAraclar_CellDoubleClick);
            this.pnlKayitlar.Controls.Add(this.dgvAraclar);
            this.sutunPlaka.Name = "sutunPlaka";
            this.sutunPlaka.HeaderText = "Plaka";
            this.sutunPlaka.FillWeight = 155F;
            this.sutunPlaka.ReadOnly = true;
            this.sutunPlaka.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sutunModel.Name = "sutunModel";
            this.sutunModel.HeaderText = "Marka ve model";
            this.sutunModel.FillWeight = 340F;
            this.sutunModel.ReadOnly = true;
            this.sutunModel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sutunKapasite.Name = "sutunKapasite";
            this.sutunKapasite.HeaderText = "Batarya (kWh)";
            this.sutunKapasite.FillWeight = 180F;
            this.sutunKapasite.ReadOnly = true;
            this.sutunKapasite.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.btnKapat.Location = new System.Drawing.Point(420, 259);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(113, 38);
            this.btnKapat.TabIndex = 2;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(237, 242, 246);
            this.btnKapat.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.pnlKayitlar.Controls.Add(this.btnKapat);

            this.btnSec.Location = new System.Drawing.Point(545, 259);
            this.btnSec.Name = "btnSec";
            this.btnSec.Size = new System.Drawing.Size(190, 38);
            this.btnSec.TabIndex = 3;
            this.btnSec.Text = "Aracı seç";
            this.btnSec.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSec.BackColor = System.Drawing.Color.FromArgb(218, 228, 233);
            this.btnSec.ForeColor = System.Drawing.Color.White;
            this.btnSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSec.FlatAppearance.BorderSize = 0;
            this.btnSec.UseVisualStyleBackColor = false;
            this.btnSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSec.Enabled = false;
            this.btnSec.Click += new System.EventHandler(this.btnSec_Click);
            this.pnlKayitlar.Controls.Add(this.btnSec);

            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(237, 242, 246);
            this.ClientSize = new System.Drawing.Size(756, 467);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ShowIcon = false;
            this.Name = "AracFormu";
            this.Text = "Araç kaydı";
            this.ShowInTaskbar = false;
            this.MinimizeBox = false;
            this.CancelButton = this.btnKapat;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).EndInit();
            this.pnlKayitlar.ResumeLayout(false);
            this.pnlKayitlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKapasite)).EndInit();
            this.pnlBilgiler.ResumeLayout(false);
            this.pnlBilgiler.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBilgiler;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblPlaka;
        private System.Windows.Forms.TextBox txtPlaka;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblKapasite;
        private System.Windows.Forms.NumericUpDown numKapasite;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Panel pnlKayitlar;
        private System.Windows.Forms.Label lblKayitlar;
        private System.Windows.Forms.DataGridViewTextBoxColumn sutunPlaka;
        private System.Windows.Forms.DataGridViewTextBoxColumn sutunModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn sutunKapasite;
        private System.Windows.Forms.DataGridView dgvAraclar;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Button btnSec;
    }
}
