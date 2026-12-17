using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace TypeAheadWinForms
{
    /// <summary>"L" butonuyla açılan liste / seçim ekranı.</summary>
    public partial class ListeForm : Form
    {
        private readonly GridTypeAhead typeAhead;
        private readonly string baslangicMetni = "";

        /// <summary>Listeden seçilen kayıt (object olarak döner).</summary>
        public object SecilenKayit { get; private set; }

        public ListeForm()
        {
            InitializeComponent();

            // Kolonlar Designer'da tanımlı; veriden otomatik kolon üretilmesin
            grid.AutoGenerateColumns = false;

            // ===== ASIL KISIM: tek satırla özelliği bağla =====
            typeAhead = new GridTypeAhead(grid);
            typeAhead.SearchTextChanged += typeAhead_SearchTextChanged;
        }

        /// <param name="veri">Listede gösterilecek kayıtlar.</param>
        /// <param name="baslangicMetni">Ana ekrandaki kutuya yazılan metin; liste o satırda açılır.</param>
        public ListeForm(IList<Kayit> veri, string baslangicMetni)
            : this()
        {
            this.baslangicMetni = baslangicMetni ?? "";
            grid.DataSource = new BindingList<Kayit>(veri);
        }

        private void typeAhead_SearchTextChanged(object sender, SearchTextChangedEventArgs e)
        {
            lblArama.Text = " Aranan: " + e.SearchText;
        }

        private void ListeForm_Load(object sender, EventArgs e)
        {
            cmbKolon.Items.Add("(İlk kolon)");
            foreach (DataGridViewColumn c in grid.Columns)
                cmbKolon.Items.Add(c.HeaderText);
            cmbKolon.SelectedIndex = 0;
        }

        private void ListeForm_Shown(object sender, EventArgs e)
        {
            grid.Focus();
            // Ana ekranda kutuya bir şey yazılmışsa liste direkt o satıra gider
            if (baslangicMetni.Length > 0)
                typeAhead.FindAndSelect(baslangicMetni, false);
        }

        private void cmbKolon_SelectedIndexChanged(object sender, EventArgs e)
        {
            typeAhead.ColumnIndex = cmbKolon.SelectedIndex - 1;   // 0 -> -1 (ilk görünen kolon)
            grid.Focus();
        }

        private void chkAksan_CheckedChanged(object sender, EventArgs e)
        {
            typeAhead.CompareOptions = chkAksan.Checked
                ? CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace
                : CompareOptions.IgnoreCase;
            grid.Focus();
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Sec();
        }

        private void ListeForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Arama metni boşken Esc formu kapatır (doluysa önce aramayı temizler)
            if (e.KeyCode == Keys.Escape && typeAhead.SearchText.Length == 0)
                Close();
        }

        // DataGridView Enter'a basınca bir alt satıra geçer; bunu KeyDown'dan önce yakalıyoruz.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && grid.Focused)
            {
                Sec();
                return true;
            }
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
}
