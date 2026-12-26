namespace SarjIstasyonu
{
    partial class UniteFormu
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
            this.lblNo = new System.Windows.Forms.Label();
            this.txtNo = new System.Windows.Forms.TextBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblGuc = new System.Windows.Forms.Label();
            this.numGuc = new System.Windows.Forms.NumericUpDown();
            this.btnEkle = new System.Windows.Forms.Button();
            this.pnlKayitlar = new System.Windows.Forms.Panel();
            this.lblKayitlar = new System.Windows.Forms.Label();
            this.sutunNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sutunTur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sutunGuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUniteler = new System.Windows.Forms.DataGridView();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnSec = new System.Windows.Forms.Button();
            this.pnlBilgiler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuc)).BeginInit();
            this.pnlKayitlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUniteler)).BeginInit();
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
            this.lblBaslik.Text = "Yeni şarj ünitesi";
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlBilgiler.Controls.Add(this.lblBaslik);

            this.lblNo.Location = new System.Drawing.Point(20, 52);
            this.lblNo.Name = "lblNo";
            this.lblNo.Size = new System.Drawing.Size(210, 25);
            this.lblNo.TabIndex = 1;
            this.lblNo.Text = "Ünite adı veya no.";
            this.lblNo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNo.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlBilgiler.Controls.Add(this.lblNo);

            this.txtNo.Location = new System.Drawing.Point(21, 82);
            this.txtNo.Name = "txtNo";
            this.txtNo.Size = new System.Drawing.Size(208, 26);
            this.txtNo.TabIndex = 2;
            this.txtNo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtNo.MaxLength = 20;
            this.txtNo.AccessibleName = "Ünite adı veya numarası";
            this.pnlBilgiler.Controls.Add(this.txtNo);

            this.lblTur.Location = new System.Drawing.Point(243, 52);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(120, 25);
            this.lblTur.TabIndex = 3;
            this.lblTur.Text = "Tür";
            this.lblTur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTur.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblTur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlBilgiler.Controls.Add(this.lblTur);

            this.cmbTur.Location = new System.Drawing.Point(244, 82);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(121, 27);
            this.cmbTur.TabIndex = 4;
            this.cmbTur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.FormattingEnabled = true;
            this.cmbTur.AccessibleName = "Ünite türü";
            this.cmbTur.Items.AddRange(new object[] { "AC", "DC" });
            this.pnlBilgiler.Controls.Add(this.cmbTur);

            this.lblGuc.Location = new System.Drawing.Point(379, 52);
            this.lblGuc.Name = "lblGuc";
            this.lblGuc.Size = new System.Drawing.Size(220, 25);
            this.lblGuc.TabIndex = 5;
            this.lblGuc.Text = "Maksimum güç (kW)";
            this.lblGuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGuc.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblGuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlBilgiler.Controls.Add(this.lblGuc);

            this.numGuc.Location = new System.Drawing.Point(380, 82);
            this.numGuc.Name = "numGuc";
            this.numGuc.Size = new System.Drawing.Size(195, 26);
            this.numGuc.TabIndex = 6;
            this.numGuc.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.numGuc.DecimalPlaces = 2;
            this.numGuc.Maximum = 5000M;
            this.numGuc.Increment = 1M;
            this.numGuc.Value = 22M;
            this.numGuc.AccessibleName = "Maksimum güç";
            this.pnlBilgiler.Controls.Add(this.numGuc);

            this.btnEkle.Location = new System.Drawing.Point(592, 77);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(143, 36);
            this.btnEkle.TabIndex = 7;
            this.btnEkle.Text = "Ünite ekle";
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
            this.lblKayitlar.Text = "Kayıtlı üniteler";
            this.lblKayitlar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblKayitlar.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.lblKayitlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlKayitlar.Controls.Add(this.lblKayitlar);

            this.dgvUniteler.Location = new System.Drawing.Point(21, 54);
            this.dgvUniteler.Name = "dgvUniteler";
            this.dgvUniteler.Size = new System.Drawing.Size(714, 188);
            this.dgvUniteler.TabIndex = 1;
            this.dgvUniteler.AllowUserToAddRows = false;
            this.dgvUniteler.AllowUserToDeleteRows = false;
            this.dgvUniteler.AllowUserToResizeRows = false;
            this.dgvUniteler.ReadOnly = true;
            this.dgvUniteler.MultiSelect = false;
            this.dgvUniteler.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvUniteler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUniteler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUniteler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUniteler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUniteler.GridColor = System.Drawing.Color.FromArgb(229, 236, 239);
            this.dgvUniteler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvUniteler.ColumnHeadersHeight = 35;
            this.dgvUniteler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUniteler.EnableHeadersVisualStyles = false;
            this.dgvUniteler.RowHeadersVisible = false;
            this.dgvUniteler.RowTemplate.Height = 33;
            this.dgvUniteler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUniteler.AccessibleName = "Kayıtlı üniteler";
            this.dgvUniteler.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(234, 240, 244);
            this.dgvUniteler.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(53, 78, 96);
            this.dgvUniteler.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(234, 240, 244);
            this.dgvUniteler.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(53, 78, 96);
            this.dgvUniteler.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvUniteler.ColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUniteler.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvUniteler.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(21, 52, 71);
            this.dgvUniteler.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(214, 244, 233);
            this.dgvUniteler.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(6, 103, 86);
            this.dgvUniteler.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.dgvUniteler.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(246, 249, 251);
            this.dgvUniteler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.sutunNo, this.sutunTur, this.sutunGuc });
            this.dgvUniteler.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUniteler_CellDoubleClick);
            this.pnlKayitlar.Controls.Add(this.dgvUniteler);
            this.sutunNo.Name = "sutunNo";
            this.sutunNo.HeaderText = "Ünite adı veya no.";
            this.sutunNo.FillWeight = 260F;
            this.sutunNo.ReadOnly = true;
            this.sutunNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sutunTur.Name = "sutunTur";
            this.sutunTur.HeaderText = "Tür";
            this.sutunTur.FillWeight = 120F;
            this.sutunTur.ReadOnly = true;
            this.sutunTur.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sutunGuc.Name = "sutunGuc";
            this.sutunGuc.HeaderText = "Maksimum güç (kW)";
            this.sutunGuc.FillWeight = 230F;
            this.sutunGuc.ReadOnly = true;
            this.sutunGuc.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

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
            this.btnSec.Text = "Üniteyi seç";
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
            this.Name = "UniteFormu";
            this.Text = "Ünite kaydı";
            this.ShowInTaskbar = false;
            this.MinimizeBox = false;
            this.CancelButton = this.btnKapat;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.dgvUniteler)).EndInit();
            this.pnlKayitlar.ResumeLayout(false);
            this.pnlKayitlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuc)).EndInit();
            this.pnlBilgiler.ResumeLayout(false);
            this.pnlBilgiler.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBilgiler;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblNo;
        private System.Windows.Forms.TextBox txtNo;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblGuc;
        private System.Windows.Forms.NumericUpDown numGuc;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Panel pnlKayitlar;
        private System.Windows.Forms.Label lblKayitlar;
        private System.Windows.Forms.DataGridViewTextBoxColumn sutunNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn sutunTur;
        private System.Windows.Forms.DataGridViewTextBoxColumn sutunGuc;
        private System.Windows.Forms.DataGridView dgvUniteler;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Button btnSec;
    }
}
