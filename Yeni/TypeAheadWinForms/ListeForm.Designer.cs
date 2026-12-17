namespace TypeAheadWinForms
{
    partial class ListeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelUst = new System.Windows.Forms.Panel();
            this.chkAksan = new System.Windows.Forms.CheckBox();
            this.cmbKolon = new System.Windows.Forms.ComboBox();
            this.lblKolon = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFiyat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStokta = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colMiktar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblArama = new System.Windows.Forms.Label();
            this.panelUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            //
            // panelUst
            //
            this.panelUst.Controls.Add(this.chkAksan);
            this.panelUst.Controls.Add(this.cmbKolon);
            this.panelUst.Controls.Add(this.lblKolon);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(884, 38);
            this.panelUst.TabIndex = 1;
            //
            // chkAksan
            //
            this.chkAksan.AutoSize = true;
            this.chkAksan.Location = new System.Drawing.Point(270, 10);
            this.chkAksan.Name = "chkAksan";
            this.chkAksan.Size = new System.Drawing.Size(145, 19);
            this.chkAksan.TabIndex = 2;
            this.chkAksan.TabStop = false;
            this.chkAksan.Text = "c=ç, s=ş, i=ı eşleşsin";
            this.chkAksan.UseVisualStyleBackColor = true;
            this.chkAksan.CheckedChanged += new System.EventHandler(this.chkAksan_CheckedChanged);
            //
            // cmbKolon
            //
            this.cmbKolon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKolon.FormattingEnabled = true;
            this.cmbKolon.Location = new System.Drawing.Point(110, 8);
            this.cmbKolon.Name = "cmbKolon";
            this.cmbKolon.Size = new System.Drawing.Size(140, 23);
            this.cmbKolon.TabIndex = 1;
            this.cmbKolon.TabStop = false;
            this.cmbKolon.SelectedIndexChanged += new System.EventHandler(this.cmbKolon_SelectedIndexChanged);
            //
            // lblKolon
            //
            this.lblKolon.AutoSize = true;
            this.lblKolon.Location = new System.Drawing.Point(10, 11);
            this.lblKolon.Name = "lblKolon";
            this.lblKolon.Size = new System.Drawing.Size(94, 15);
            this.lblKolon.TabIndex = 0;
            this.lblKolon.Text = "Aranacak kolon:";
            //
            // grid
            //
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAd,
            this.colKod,
            this.colFiyat,
            this.colTarih,
            this.colDurum,
            this.colStokta,
            this.colMiktar});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 38);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(884, 449);
            this.grid.TabIndex = 0;
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellDoubleClick);
            //
            // colAd
            //
            this.colAd.DataPropertyName = "Ad";
            this.colAd.FillWeight = 200F;
            this.colAd.HeaderText = "Ad";
            this.colAd.Name = "colAd";
            this.colAd.ReadOnly = true;
            //
            // colKod
            //
            this.colKod.DataPropertyName = "Kod";
            this.colKod.HeaderText = "Kod";
            this.colKod.Name = "colKod";
            this.colKod.ReadOnly = true;
            //
            // colFiyat
            //
            this.colFiyat.DataPropertyName = "Fiyat";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N2";
            this.colFiyat.DefaultCellStyle = dataGridViewCellStyle1;
            this.colFiyat.HeaderText = "Fiyat";
            this.colFiyat.Name = "colFiyat";
            this.colFiyat.ReadOnly = true;
            //
            // colTarih
            //
            this.colTarih.DataPropertyName = "Tarih";
            dataGridViewCellStyle2.Format = "dd.MM.yyyy";
            this.colTarih.DefaultCellStyle = dataGridViewCellStyle2;
            this.colTarih.HeaderText = "Tarih";
            this.colTarih.Name = "colTarih";
            this.colTarih.ReadOnly = true;
            //
            // colDurum
            //
            this.colDurum.DataPropertyName = "Durum";
            this.colDurum.HeaderText = "Durum";
            this.colDurum.Name = "colDurum";
            this.colDurum.ReadOnly = true;
            //
            // colStokta
            //
            this.colStokta.DataPropertyName = "Stokta";
            this.colStokta.HeaderText = "Stokta";
            this.colStokta.Name = "colStokta";
            this.colStokta.ReadOnly = true;
            //
            // colMiktar
            //
            this.colMiktar.DataPropertyName = "Miktar";
            this.colMiktar.HeaderText = "Miktar";
            this.colMiktar.Name = "colMiktar";
            this.colMiktar.ReadOnly = true;
            //
            // lblArama
            //
            this.lblArama.BackColor = System.Drawing.Color.LightYellow;
            this.lblArama.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblArama.Location = new System.Drawing.Point(0, 487);
            this.lblArama.Name = "lblArama";
            this.lblArama.Size = new System.Drawing.Size(884, 24);
            this.lblArama.TabIndex = 2;
            this.lblArama.Text = " Aranan: ";
            this.lblArama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ListeForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 511);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelUst);
            this.Controls.Add(this.lblArama);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.Name = "ListeForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Liste - yazmaya başlayın, ilgili satıra gider (Enter = seç, Esc = kapat)";
            this.Load += new System.EventHandler(this.ListeForm_Load);
            this.Shown += new System.EventHandler(this.ListeForm_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListeForm_KeyDown);
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelUst;
        private System.Windows.Forms.Label lblKolon;
        private System.Windows.Forms.ComboBox cmbKolon;
        private System.Windows.Forms.CheckBox chkAksan;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFiyat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTarih;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurum;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colStokta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMiktar;
        private System.Windows.Forms.Label lblArama;
    }
}
