using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TypeAheadOrnek
{
    // Şirketteki "object -> class" dönüşümünü temsil eden örnek sınıf.
    // Kolon türleri bilerek karışık: string, int, decimal, DateTime, enum, bool, null olabilen.
    public enum Durum { Aktif, Pasif, Beklemede }

    public class Kayit
    {
        public string Ad { get; set; }
        public int Kod { get; set; }
        public decimal Fiyat { get; set; }
        public DateTime Tarih { get; set; }
        public Durum Durum { get; set; }
        public bool Stokta { get; set; }
        public int? Miktar { get; set; }
    }

    /// <summary>"L" butonuyla açılan liste/seçim ekranı örneği.</summary>
    public class ListeForm : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly Label lblArama = new Label();
        private readonly ComboBox cmbKolon = new ComboBox();
        private readonly CheckBox chkSirali = new CheckBox();
        private readonly CheckBox chkAksan = new CheckBox();
        private readonly GridTypeAhead typeAhead;

        public object SecilenKayit { get; private set; }

        public ListeForm(IList<Kayit> veri) : this(veri, "") { }

        /// <param name="baslangicMetni">Ana ekrandaki kutuya yazılan metin; liste o satırda açılır.</param>
        public ListeForm(IList<Kayit> veri, string baslangicMetni)
        {
            Text = "Liste - yazmaya başlayın, ilgili satıra gider (Enter = seç, Esc = kapat)";
            Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterParent;
            KeyPreview = true;

            // ---- Üst panel: kolon seçimi vb. ----
            var ust = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(4) };
            ust.Controls.Add(new Label { Text = "Aranacak kolon:", AutoSize = true, Margin = new Padding(3, 7, 3, 0) });
            cmbKolon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKolon.Width = 140;
            chkSirali.Text = "Sıralanan kolonda ara";
            chkSirali.AutoSize = true;
            chkAksan.Text = "c=ç, s=ş, i=ı eşleşsin";
            chkAksan.AutoSize = true;
            ust.Controls.Add(cmbKolon);
            ust.Controls.Add(chkSirali);
            ust.Controls.Add(chkAksan);

            // ---- Alt: aranan metni göster ----
            lblArama.Dock = DockStyle.Bottom;
            lblArama.Height = 26;
            lblArama.TextAlign = ContentAlignment.MiddleLeft;
            lblArama.BackColor = Color.LightYellow;
            lblArama.Text = " Aranan: ";

            // ---- Grid ----
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;                       // Önemli: düzenleme modu yazılan harfleri yutmasın
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;

            // Not: BindingList başlığa tıklayınca sıralamayı desteklemez; "Sıralanan kolonda ara"
            // seçeneği DataTable / sıralanabilir liste bağlandığında anlam kazanır.
            grid.DataSource = new BindingList<Kayit>(veri);

            Controls.Add(grid);
            Controls.Add(ust);
            Controls.Add(lblArama);

            // ===== ASIL KISIM: tek satırla özelliği bağla =====
            typeAhead = new GridTypeAhead(grid);
            typeAhead.SearchTextChanged += (s, e) => lblArama.Text = " Aranan: " + e.SearchText;

            // Kolon formatları (aramada da EKRANDA GÖRÜNEN metin kullanılır)
            Load += (s, e) =>
            {
                grid.Columns["Fiyat"].DefaultCellStyle.Format = "N2";
                grid.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy";

                cmbKolon.Items.Add("(İlk kolon)");
                foreach (DataGridViewColumn c in grid.Columns) cmbKolon.Items.Add(c.HeaderText);
                cmbKolon.SelectedIndex = 0;
            };
            cmbKolon.SelectedIndexChanged += (s, e) =>
            {
                typeAhead.ColumnIndex = cmbKolon.SelectedIndex - 1;   // 0 -> -1 (ilk görünen kolon)
                grid.Focus();
            };
            chkSirali.CheckedChanged += (s, e) => { typeAhead.UseSortedColumn = chkSirali.Checked; grid.Focus(); };
            chkAksan.CheckedChanged += (s, e) =>
            {
                typeAhead.CompareOptions = chkAksan.Checked
                    ? System.Globalization.CompareOptions.IgnoreCase | System.Globalization.CompareOptions.IgnoreNonSpace
                    : System.Globalization.CompareOptions.IgnoreCase;
                grid.Focus();
            };

            // Çift tıkla seç (Enter için aşağıdaki ProcessCmdKey'e bakın)
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Sec(); };
            KeyDown += (s, e) =>
            {
                // Arama metni boşken Esc formu kapatır (doluysa önce aramayı temizler)
                if (e.KeyCode == Keys.Escape && typeAhead.SearchText.Length == 0) Close();
            };

            Shown += (s, e) =>
            {
                grid.Focus();
                // Ana ekranda kutuya bir şey yazılmışsa liste direkt o satıra gider
                if (!string.IsNullOrEmpty(baslangicMetni))
                    typeAhead.FindAndSelect(baslangicMetni, false);
            };
        }

        // DataGridView Enter'a basınca bir alt satıra geçer; bunu KeyDown'dan önce yakalıyoruz.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && grid.Focused) { Sec(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Sec()
        {
            if (grid.CurrentRow == null) return;
            SecilenKayit = grid.CurrentRow.DataBoundItem;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    /// <summary>
    /// Ana ekran: metin kutusu + yanında "L" (liste) butonu.
    /// Butona basınca liste açılır; kutuda yazı varsa liste o satırda açılır.
    /// Seçilen kaydın diğer değerleri alttaki alanlara doldurulur.
    /// </summary>
    public class AnaForm : Form
    {
        private readonly TextBox txtAra = new TextBox();
        private readonly Button btnListe = new Button();
        private readonly TextBox txtKod = new TextBox();
        private readonly Label lblFiyat = new Label();
        private readonly Label lblTarih = new Label();
        private readonly Label lblDurum = new Label();

        public AnaForm()
        {
            Text = "Ana ekran";
            Size = new Size(460, 260);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            // Satır 1: Ad [ metin kutusu ][L]
            Controls.Add(YeniEtiket("Ad:", 20, 23));
            txtAra.SetBounds(110, 20, 240, 26);
            btnListe.Text = "L";
            btnListe.SetBounds(354, 19, 32, 27);
            Controls.Add(txtAra);
            Controls.Add(btnListe);

            // Diğer değerler (listeden seçilince dolar)
            Controls.Add(YeniEtiket("Kod:", 20, 63));
            txtKod.SetBounds(110, 60, 100, 26);
            txtKod.ReadOnly = true;
            Controls.Add(txtKod);

            Controls.Add(YeniEtiket("Fiyat:", 20, 100));
            lblFiyat.SetBounds(110, 100, 200, 22);
            Controls.Add(lblFiyat);

            Controls.Add(YeniEtiket("Tarih:", 20, 130));
            lblTarih.SetBounds(110, 130, 200, 22);
            Controls.Add(lblTarih);

            Controls.Add(YeniEtiket("Durum:", 20, 160));
            lblDurum.SetBounds(110, 160, 200, 22);
            Controls.Add(lblDurum);

            btnListe.Click += (s, e) => ListeAc();

            // Kutudayken Enter da listeyi açsın (isteğe bağlı)
            txtAra.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ListeAc(); }
            };
        }

        private void ListeAc()
        {
            using (var f = new ListeForm(OrnekVeri(), txtAra.Text.Trim()))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    var k = (Kayit)f.SecilenKayit;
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

        private static Label YeniEtiket(string metin, int x, int y)
        {
            return new Label { Text = metin, Left = x, Top = y, AutoSize = true };
        }

        private static List<Kayit> OrnekVeri()
        {
            string[] adlar =
            {
                "Ahtapot", "Arı", "Aslan", "Ayı", "Balina", "Baykuş", "Bukalemun", "Ceylan", "Çakal", "Çita",
                "Deve", "Domuz", "Eşek", "Fil", "Flamingo", "Geyik", "Goril", "Güvercin", "Hamsi", "Horoz",
                "Istakoz", "İguana", "İnek", "Jaguar", "Kanguru", "Karga", "Kartal", "Kaplumbağa", "Kedi", "Keçi",
                "Kelebek", "Kirpi", "Koala", "Koyun", "Kurbağa", "Kurt", "Lama", "Leopar", "Leylek", "Martı",
                "Maymun", "Midye", "Ördek", "Örümcek", "Panda", "Papağan", "Penguen", "Pelikan", "Pire", "Sincap",
                "Somon", "Su aygırı", "Şahin", "Şempanze", "Tavşan", "Tavuk", "Tilki", "Timsah", "Uğur böceği", "Vaşak",
                "Yarasa", "Yengeç", "Yılan", "Yunus", "Zebra", "Zürafa"
            };
            var rnd = new Random(1);
            return adlar.Select((ad, i) => new Kayit
            {
                Ad = ad,
                Kod = 1000 + i * 7,
                Fiyat = Math.Round((decimal)(rnd.NextDouble() * 5000), 2),
                Tarih = new DateTime(2026, 1, 1).AddDays(rnd.Next(0, 365)),
                Durum = (Durum)(i % 3),
                Stokta = i % 2 == 0,
                Miktar = i % 5 == 0 ? (int?)null : rnd.Next(1, 500)
            }).ToList();
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AnaForm());
        }
    }
}
