namespace TypeAheadWinForms
{
    partial class AnaForm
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
            this.lblAdBaslik = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnListe = new System.Windows.Forms.Button();
            this.lblKodBaslik = new System.Windows.Forms.Label();
            this.txtKod = new System.Windows.Forms.TextBox();
            this.lblFiyatBaslik = new System.Windows.Forms.Label();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.lblTarihBaslik = new System.Windows.Forms.Label();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblDurumBaslik = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblAdBaslik
            //
            this.lblAdBaslik.AutoSize = true;
            this.lblAdBaslik.Location = new System.Drawing.Point(20, 23);
            this.lblAdBaslik.Name = "lblAdBaslik";
            this.lblAdBaslik.Size = new System.Drawing.Size(25, 15);
            this.lblAdBaslik.TabIndex = 0;
            this.lblAdBaslik.Text = "Ad:";
            //
            // txtAra
            //
            this.txtAra.Location = new System.Drawing.Point(90, 20);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(240, 23);
            this.txtAra.TabIndex = 1;
            this.txtAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAra_KeyDown);
            //
            // btnListe
            //
            this.btnListe.Location = new System.Drawing.Point(334, 19);
            this.btnListe.Name = "btnListe";
            this.btnListe.Size = new System.Drawing.Size(32, 25);
            this.btnListe.TabIndex = 2;
            this.btnListe.Text = "L";
            this.btnListe.UseVisualStyleBackColor = true;
            this.btnListe.Click += new System.EventHandler(this.btnListe_Click);
            //
            // lblKodBaslik
            //
            this.lblKodBaslik.AutoSize = true;
            this.lblKodBaslik.Location = new System.Drawing.Point(20, 63);
            this.lblKodBaslik.Name = "lblKodBaslik";
            this.lblKodBaslik.Size = new System.Drawing.Size(31, 15);
            this.lblKodBaslik.TabIndex = 3;
            this.lblKodBaslik.Text = "Kod:";
            //
            // txtKod
            //
            this.txtKod.Location = new System.Drawing.Point(90, 60);
            this.txtKod.Name = "txtKod";
            this.txtKod.ReadOnly = true;
            this.txtKod.Size = new System.Drawing.Size(100, 23);
            this.txtKod.TabIndex = 4;
            this.txtKod.TabStop = false;
            //
            // lblFiyatBaslik
            //
            this.lblFiyatBaslik.AutoSize = true;
            this.lblFiyatBaslik.Location = new System.Drawing.Point(20, 100);
            this.lblFiyatBaslik.Name = "lblFiyatBaslik";
            this.lblFiyatBaslik.Size = new System.Drawing.Size(36, 15);
            this.lblFiyatBaslik.TabIndex = 5;
            this.lblFiyatBaslik.Text = "Fiyat:";
            //
            // lblFiyat
            //
            this.lblFiyat.Location = new System.Drawing.Point(90, 100);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(200, 18);
            this.lblFiyat.TabIndex = 6;
            this.lblFiyat.Text = "-";
            //
            // lblTarihBaslik
            //
            this.lblTarihBaslik.AutoSize = true;
            this.lblTarihBaslik.Location = new System.Drawing.Point(20, 128);
            this.lblTarihBaslik.Name = "lblTarihBaslik";
            this.lblTarihBaslik.Size = new System.Drawing.Size(35, 15);
            this.lblTarihBaslik.TabIndex = 7;
            this.lblTarihBaslik.Text = "Tarih:";
            //
            // lblTarih
            //
            this.lblTarih.Location = new System.Drawing.Point(90, 128);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(200, 18);
            this.lblTarih.TabIndex = 8;
            this.lblTarih.Text = "-";
            //
            // lblDurumBaslik
            //
            this.lblDurumBaslik.AutoSize = true;
            this.lblDurumBaslik.Location = new System.Drawing.Point(20, 156);
            this.lblDurumBaslik.Name = "lblDurumBaslik";
            this.lblDurumBaslik.Size = new System.Drawing.Size(45, 15);
            this.lblDurumBaslik.TabIndex = 9;
            this.lblDurumBaslik.Text = "Durum:";
            //
            // lblDurum
            //
            this.lblDurum.Location = new System.Drawing.Point(90, 156);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(200, 18);
            this.lblDurum.TabIndex = 10;
            this.lblDurum.Text = "-";
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 201);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblDurumBaslik);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.lblTarihBaslik);
            this.Controls.Add(this.lblFiyat);
            this.Controls.Add(this.lblFiyatBaslik);
            this.Controls.Add(this.txtKod);
            this.Controls.Add(this.lblKodBaslik);
            this.Controls.Add(this.btnListe);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblAdBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana ekran";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAdBaslik;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnListe;
        private System.Windows.Forms.Label lblKodBaslik;
        private System.Windows.Forms.TextBox txtKod;
        private System.Windows.Forms.Label lblFiyatBaslik;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.Label lblTarihBaslik;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Label lblDurumBaslik;
        private System.Windows.Forms.Label lblDurum;
    }
}
