using System;
using System.Windows.Forms;

namespace TypeAheadDesigner
{
    /// <summary>
    /// Ana ekran: metin kutusu + yanında "L" (liste) butonu.
    /// Butona basınca liste açılır; kutuda yazı varsa liste o satırda açılır.
    /// Seçilen kaydın diğer değerleri alttaki alanlara doldurulur.
    /// </summary>
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void btnListe_Click(object sender, EventArgs e)
        {
            ListeAc();
        }

        private void txtAra_KeyDown(object sender, KeyEventArgs e)
        {
            // Kutudayken Enter da listeyi açsın
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ListeAc();
            }
        }

        private void ListeAc()
        {
            using (ListeForm f = new ListeForm(Kayit.OrnekVeri(), txtAra.Text.Trim()))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    Kayit k = (Kayit)f.SecilenKayit;
                    txtAra.Text = k.Ad;
                    txtKod.Text = k.Kod.ToString();
                    lblFiyat.Text = k.Fiyat.ToString("N2");
                    lblTarih.Text = k.Tarih.ToString("dd.MM.yyyy");
                    lblDurum.Text = k.Durum.ToString();
                }
            }
            txtAra.Focus();
            txtAra.SelectAll();
        }
    }
}
