using System;
using System.Globalization;
using System.Windows.Forms;

namespace TypeAheadWinForms
{
    /// <summary>
    /// .NET 4.0'da EventHandler&lt;T&gt; için T'nin EventArgs'tan türemesi ZORUNLU
    /// (EventHandler&lt;string&gt; 4.0'da derlenmez, 4.5+ ile serbest kaldı). Bu yüzden kendi sınıfımız.
    /// </summary>
    public class SearchTextChangedEventArgs : EventArgs
    {
        private readonly string _searchText;
        public SearchTextChangedEventArgs(string searchText) { _searchText = searchText; }
        public string SearchText { get { return _searchText; } }
    }

    /// <summary>
    /// DataGridView için "yazdıkça satıra git" (type-ahead / incremental search).
    /// Filtreleme YAPMAZ; listede, yazılan metinle başlayan ilk satıra gider.
    ///
    /// Kullanım (tek satır):
    ///     new GridTypeAhead(dataGridView1);
    ///
    /// - Varsayılan olarak ilk görünen kolonda arar (ColumnIndex = -1).
    /// - string ve int değerlerde çalışır; başka türdeki hücreler aramada atlanır (hata vermez).
    /// - Harfler arka arkaya hızlı yazılırsa birleşir: "K" -> "KE" -> "KED".
    /// - ResetDelayMs kadar beklenirse arama metni sıfırlanır.
    /// - Aynı harfe tekrar tekrar basılırsa o harfle başlayan satırlar arasında döner (K, K, K...).
    /// - Backspace son harfi siler, Escape aramayı temizler.
    /// </summary>
    public class GridTypeAhead
    {
        private readonly DataGridView _grid;
        private readonly System.Windows.Forms.Timer _resetTimer;
        private string _searchText = "";

        /// <summary>Aranacak kolon. -1 = ilk görünen kolon.</summary>
        public int ColumnIndex { get; set; }

        /// <summary>true ise kullanıcı başka bir kolona göre sıraladıysa o kolonda arar.</summary>
        public bool UseSortedColumn { get; set; }

        /// <summary>Bu kadar ms tuşa basılmazsa arama metni sıfırlanır.</summary>
        public int ResetDelayMs
        {
            get { return _resetTimer.Interval; }
            set { _resetTimer.Interval = value; }
        }

        /// <summary>Karşılaştırma kültürü. Türkçe için tr-TR (i/İ, ı/I doğru eşleşsin).</summary>
        public CultureInfo Culture { get; set; }

        /// <summary>
        /// Karşılaştırma seçenekleri. IgnoreNonSpace eklenirse "c" ile "ç", "s" ile "ş" de eşleşir.
        /// </summary>
        public CompareOptions CompareOptions { get; set; }

        /// <summary>Başta eşleşme yoksa "içinde geçen" ilk satıra gitsin mi?</summary>
        public bool FallbackToContains { get; set; }

        /// <summary>Arama metni değiştiğinde tetiklenir (ekranda göstermek için).</summary>
        public event EventHandler<SearchTextChangedEventArgs> SearchTextChanged;

        public string SearchText { get { return _searchText; } }

        public GridTypeAhead(DataGridView grid)
        {
            if (grid == null) throw new ArgumentNullException("grid");
            _grid = grid;

            ColumnIndex = -1;
            UseSortedColumn = false;
            Culture = new CultureInfo("tr-TR");
            CompareOptions = CompareOptions.IgnoreCase;
            FallbackToContains = false;

            _resetTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _resetTimer.Tick += delegate { _resetTimer.Stop(); SetSearchText(""); };

            _grid.KeyPress += Grid_KeyPress;
            _grid.KeyDown += Grid_KeyDown;
            _grid.Disposed += delegate { _resetTimer.Dispose(); };
        }

        private void Grid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back && _searchText.Length > 0)
            {
                SetSearchText(_searchText.Substring(0, _searchText.Length - 1));
                RestartTimer();
                if (_searchText.Length > 0) FindAndSelect(_searchText, false);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape && _searchText.Length > 0)
            {
                SetSearchText("");
                e.Handled = true;
            }
        }

        private void Grid_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Kontrol karakterleri (Enter, Tab, Backspace...) bizim işimiz değil.
            if (char.IsControl(e.KeyChar)) return;
            // Hücre düzenleme modundaysa karışmıyoruz.
            if (_grid.IsCurrentCellInEditMode) return;
            // Boşken gelen boşluk tuşunu yoksay (checkbox vb. için kullanılabilir).
            if (e.KeyChar == ' ' && _searchText.Length == 0) return;

            string newText = _searchText + e.KeyChar;

            // Aynı harfe tekrar basılıyorsa (K, KK, KKK) -> o harfle başlayanlar arasında dön.
            bool cycleSameChar = IsAllSameChar(newText);
            if (cycleSameChar)
            {
                string single = newText.Substring(0, 1);
                // Gerçekten "KK" ile başlayan bir satır varsa onu tercih et.
                if (newText.Length > 1 && FindRow(newText, CurrentRowIndex(), false) >= 0)
                {
                    SetSearchText(newText);
                    FindAndSelect(newText, false);
                }
                else
                {
                    SetSearchText(newText);
                    // Tek harf: bir sonraki satırdan başla, böylece aynı harfe her basışta sıradakine geçer.
                    FindAndSelect(single, true);
                }
            }
            else
            {
                SetSearchText(newText);
                FindAndSelect(newText, false);
            }

            RestartTimer();
            e.Handled = true;
        }

        /// <summary>Metni arar ve bulursa o satırı seçip ekrana getirir.</summary>
        public bool FindAndSelect(string text, bool startFromNext)
        {
            if (_grid.Rows.Count == 0 || string.IsNullOrEmpty(text)) return false;

            int start = CurrentRowIndex();
            if (startFromNext) start++;

            int rowIndex = FindRow(text, start, false);
            if (rowIndex < 0 && FallbackToContains)
                rowIndex = FindRow(text, start, true);
            if (rowIndex < 0) return false;

            SelectRow(rowIndex);
            return true;
        }

        private int FindRow(string text, int startIndex, bool contains)
        {
            int col = GetSearchColumnIndex();
            if (col < 0) return -1;

            int count = _grid.Rows.Count;
            if (startIndex < 0 || startIndex >= count) startIndex = 0;

            CompareInfo ci = Culture.CompareInfo;

            // Bulunduğumuz satırdan başla, sona gelince başa dön (wrap-around).
            for (int i = 0; i < count; i++)
            {
                int r = (startIndex + i) % count;
                DataGridViewRow row = _grid.Rows[r];
                if (!row.Visible || row.IsNewRow) continue;

                string cellText = GetCellText(row.Cells[col]);
                if (cellText.Length == 0) continue;

                bool match = contains
                    ? ci.IndexOf(cellText, text, CompareOptions) >= 0
                    : ci.IsPrefix(cellText, text, CompareOptions);

                if (match) return r;
            }
            return -1;
        }

        /// <summary>
        /// Hücre değerini aranabilir metne çevirir. Sadece string ve tamsayılar (int, long...)
        /// destekleniyor; başka bir tür gelirse "" döner ve o satır aramada atlanır (hata vermez).
        /// </summary>
        private string GetCellText(DataGridViewCell cell)
        {
            object v = cell.Value;   // değer object olarak gelir

            if (v is string) return ((string)v).Trim();

            if (v is int || v is long || v is short || v is byte)
                return v.ToString();             // 1042 -> "1042"

            return "";                           // null, DBNull, tarih, ondalık, sınıf vb. -> aranmaz
        }

        private int GetSearchColumnIndex()
        {
            if (UseSortedColumn && _grid.SortedColumn != null && _grid.SortedColumn.Visible)
                return _grid.SortedColumn.Index;

            if (ColumnIndex >= 0 && ColumnIndex < _grid.Columns.Count)
                return ColumnIndex;

            // İlk GÖRÜNEN kolon (DisplayIndex sırasına göre; kullanıcı kolon taşıdıysa da doğru çalışır)
            DataGridViewColumn first = _grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible);
            return first != null ? first.Index : -1;
        }

        private int CurrentRowIndex()
        {
            return _grid.CurrentCell != null ? _grid.CurrentCell.RowIndex : 0;
        }

        private void SelectRow(int rowIndex)
        {
            // CurrentCell'i görünür bir hücreye ayarlamak satırı hem seçer hem ekrana kaydırır.
            int col = _grid.CurrentCell != null ? _grid.CurrentCell.ColumnIndex : GetSearchColumnIndex();
            if (col < 0 || !_grid.Columns[col].Visible) col = GetSearchColumnIndex();

            _grid.ClearSelection();
            _grid.CurrentCell = _grid.Rows[rowIndex].Cells[col];
            _grid.Rows[rowIndex].Selected = true;
        }

        private void RestartTimer()
        {
            _resetTimer.Stop();
            _resetTimer.Start();
        }

        private void SetSearchText(string text)
        {
            if (_searchText == text) return;
            _searchText = text;
            EventHandler<SearchTextChangedEventArgs> h = SearchTextChanged;
            if (h != null) h(this, new SearchTextChangedEventArgs(text));
        }

        private bool IsAllSameChar(string s)
        {
            if (s.Length < 1) return false;
            string first = s.Substring(0, 1);
            for (int i = 1; i < s.Length; i++)
                if (Culture.CompareInfo.Compare(first, s.Substring(i, 1), CompareOptions) != 0)
                    return false;
            return true;
        }
    }
}
