using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NaviDoctor.gba
{
    /// <summary>
    /// Editor window for a Mega Man Battle Network 4 GBA save (Red Sun or Blue Moon). It is built in code rather than with the
    /// designer so it can be read and reviewed as text. All the knowledge about the save lives in Bn4Save; this only shows it.
    /// </summary>
    public sealed class Bn4EditorForm : Form
    {
        const string BlueMoonItem = "Blue Moon", RedSunItem = "Red Sun", UnknownItem = "Not known yet";

        readonly string _path;
        readonly Bn4Save _save;
        bool _dirty;
        bool _loading;

        ComboBox _version;
        Label _status;
        Label _versionNote;
        TabControl _tabs;

        NumericUpDown _zenny, _bugFrags;
        readonly NumericUpDown[] _sub = new NumericUpDown[Bn4Save.SubChipTypes];

        DataGridView _packGrid;
        ComboBox _addChip, _addCode;
        NumericUpDown _addQty;
        List<int> _addChipIds = new List<int>();

        CheckedListBox _library;
        List<int> _libraryIds = new List<int>();

        DataGridView _timesGrid;
        DataGridView _folderGrid;

        public Bn4EditorForm(string path, Bn4Save save)
        {
            _path = path;
            _save = save;
            BuildUi();
            LoadAll();
        }

        // ---------------------------------------------------------------------------------------------- layout

        void BuildUi()
        {
            Text = "NaviDoctor - Battle Network 4 (GBA)";
            Size = new Size(860, 640);
            MinimumSize = new Size(760, 520);
            StartPosition = FormStartPosition.CenterParent;

            var top = new Panel { Dock = DockStyle.Top, Height = 74, Padding = new Padding(8) };
            var file = new Label { Text = _path, AutoEllipsis = true, Left = 8, Top = 8, Width = 800, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var vLabel = new Label { Text = "This save is from:", Left = 8, Top = 36, AutoSize = true };
            _version = new ComboBox { Left = 112, Top = 32, Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            _version.Items.AddRange(new object[] { BlueMoonItem, RedSunItem, UnknownItem });
            _version.SelectedIndexChanged += VersionChanged;
            _versionNote = new Label { Left = 252, Top = 36, Width = 560, AutoEllipsis = true, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            _status = new Label { Left = 8, Top = 56, Width = 800, ForeColor = Color.DimGray, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            top.Controls.AddRange(new Control[] { file, vLabel, _version, _versionNote, _status });

            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(8) };
            var save = new Button { Text = "Save", Left = 8, Top = 8, Width = 90 };
            save.Click += (s, e) => SaveTo(_path, true);
            var saveAs = new Button { Text = "Save as...", Left = 104, Top = 8, Width = 90 };
            saveAs.Click += SaveAsClicked;
            var close = new Button { Text = "Close", Left = 200, Top = 8, Width = 90 };
            close.Click += (s, e) => Close();
            var hint = new Label
            {
                Text = "Close the game or emulator first, or it will overwrite your changes.",
                Left = 306, Top = 13, Width = 520, AutoEllipsis = true, ForeColor = Color.DimGray,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            bottom.Controls.AddRange(new Control[] { save, saveAs, close, hint });

            _tabs = new TabControl { Dock = DockStyle.Fill };
            _tabs.TabPages.Add(BuildGeneralTab());
            _tabs.TabPages.Add(BuildPackTab());
            _tabs.TabPages.Add(BuildLibraryTab());
            _tabs.TabPages.Add(BuildTimesTab());
            _tabs.TabPages.Add(BuildFoldersTab());

            Controls.Add(_tabs);
            Controls.Add(bottom);
            Controls.Add(top);
            FormClosing += OnClosing;
        }

        TabPage BuildGeneralTab()
        {
            var page = new TabPage("General") { Padding = new Padding(12) };
            int y = 16;
            _zenny = AddNumber(page, "Zenny", y, (int)Bn4Save.MaxZenny); y += 34;
            _zenny.ValueChanged += (s, e) => { if (_loading) return; _save.Zenny = (uint)_zenny.Value; MarkDirty(); };
            _bugFrags = AddNumber(page, "BugFrags", y, (int)Bn4Save.MaxBugFrags); y += 34;
            _bugFrags.ValueChanged += (s, e) => { if (_loading) return; _save.BugFrags = (uint)_bugFrags.Value; MarkDirty(); };

            y += 12;
            page.Controls.Add(new Label { Text = "SubChips", Left = 16, Top = y, AutoSize = true, Font = new Font(Font, FontStyle.Bold) }); y += 26;
            string[] names = { "MiniEnrg", "FullEnrg", "SneakRun", "Untrap", "LocEnemy", "Unlocker" };
            for (int i = 0; i < _sub.Length; i++)
            {
                int index = i;
                _sub[i] = AddNumber(page, names[i], y, 99); y += 30;
                _sub[i].ValueChanged += (s, e) => { if (_loading) return; _save.SetSubChip(index, (int)_sub[index].Value); MarkDirty(); };
            }
            page.Controls.Add(new Label
            {
                Text = "Zenny and BugFrags are kept in two places in the save; both are updated together.",
                Left = 16, Top = y + 12, AutoSize = true, ForeColor = Color.DimGray
            });
            return page;
        }

        static NumericUpDown AddNumber(TabPage page, string label, int y, int max)
        {
            page.Controls.Add(new Label { Text = label, Left = 16, Top = y + 3, Width = 90 });
            var n = new NumericUpDown { Left = 112, Top = y, Width = 110, Minimum = 0, Maximum = max, ThousandsSeparator = true };
            page.Controls.Add(n);
            return n;
        }

        TabPage BuildPackTab()
        {
            var page = new TabPage("Chip pack");
            _packGrid = NewGrid();
            _packGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "chip", HeaderText = "Chip", ReadOnly = true, Width = 220 });
            _packGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "code", HeaderText = "Code", ReadOnly = true, Width = 60 });
            _packGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "qty", HeaderText = "Quantity (0 removes it)", Width = 150 });
            _packGrid.CellEndEdit += PackEdited;

            var add = new Panel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(8) };
            _addChip = new ComboBox { Left = 8, Top = 10, Width = 200, DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
            _addChip.SelectedIndexChanged += (s, e) => FillCodes();
            _addChip.TextChanged += (s, e) => FillCodes();
            _addCode = new ComboBox { Left = 216, Top = 10, Width = 60, DropDownStyle = ComboBoxStyle.DropDownList };
            _addQty = new NumericUpDown { Left = 284, Top = 10, Width = 60, Minimum = 1, Maximum = Bn4Save.MaxPackCount, Value = 1 };
            var btn = new Button { Text = "Add to pack", Left = 352, Top = 8, Width = 100 };
            btn.Click += AddChipClicked;
            add.Controls.AddRange(new Control[] { _addChip, _addCode, _addQty, btn });

            page.Controls.Add(_packGrid);
            page.Controls.Add(add);
            return page;
        }

        TabPage BuildLibraryTab()
        {
            var page = new TabPage("Library");
            _library = new CheckedListBox { Dock = DockStyle.Fill, CheckOnClick = true, IntegralHeight = false };
            _library.ItemCheck += LibraryItemCheck;
            page.Controls.Add(_library);
            page.Controls.Add(new Label
            {
                Dock = DockStyle.Top, Height = 38, Padding = new Padding(8, 8, 8, 0),
                Text = "A ticked chip is registered in the Library. Adding chips to the pack ticks them here for you; unticking a chip you still hold makes the two disagree."
            });
            return page;
        }

        TabPage BuildTimesTab()
        {
            var page = new TabPage("Clear times");
            _timesGrid = NewGrid();
            _timesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "navi", HeaderText = "Navi", ReadOnly = true, Width = 130 });
            _timesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "frames", HeaderText = "Best S-rank (frames)", Width = 130 });
            _timesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "time", HeaderText = "Time", ReadOnly = true, Width = 80 });
            _timesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "sp", HeaderText = "SP chip", ReadOnly = true, Width = 100 });
            _timesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "atk", HeaderText = "Attack now", ReadOnly = true, Width = 90 });
            _timesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "best", HeaderText = "At 10.00 s", ReadOnly = true, Width = 80 });
            _timesGrid.CellEndEdit += TimeEdited;

            var bar = new Panel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(8) };
            var full = new Button { Text = "Set selected to 10.00 s", Left = 8, Top = 8, Width = 170 };
            full.Click += (s, e) => SetSelectedTimes(Bn4Data.FullPowerFrames);
            var none = new Button { Text = "Forget selected", Left = 186, Top = 8, Width = 130 };
            none.Click += (s, e) => SetSelectedTimes(Bn4Save.NoClearTime);
            var note = new Label
            {
                Text = "60 frames = 1 second. SP chip attack steps every 2 s; 10.00 s or faster is best.",
                Left = 326, Top = 13, Width = 480, AutoEllipsis = true, ForeColor = Color.DimGray,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            bar.Controls.AddRange(new Control[] { full, none, note });
            page.Controls.Add(_timesGrid);
            page.Controls.Add(bar);
            return page;
        }

        TabPage BuildFoldersTab()
        {
            var page = new TabPage("Folders (view)");
            _folderGrid = NewGrid();
            _folderGrid.ReadOnly = true;
            _folderGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "n", HeaderText = "#", Width = 40 });
            for (int f = 0; f < Bn4Save.FolderCount; f++)
                _folderGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "f" + f, HeaderText = "Folder " + (f + 1), Width = 190 });
            page.Controls.Add(_folderGrid);
            return page;
        }

        static DataGridView NewGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = true,
                BackgroundColor = SystemColors.Window
            };
        }

        // ---------------------------------------------------------------------------------------------- showing the save

        Bn4Version CurrentVersion
        {
            get
            {
                string s = _version.SelectedItem as string;
                return s == RedSunItem ? Bn4Version.RedSun : s == BlueMoonItem ? Bn4Version.BlueMoon : Bn4Version.Unknown;
            }
        }

        void LoadAll()
        {
            _loading = true;
            try
            {
                _version.SelectedItem = _save.Version == Bn4Version.RedSun ? RedSunItem : _save.Version == Bn4Version.BlueMoon ? BlueMoonItem : UnknownItem;
                _zenny.Value = Math.Min(_zenny.Maximum, _save.Zenny);
                _bugFrags.Value = Math.Min(_bugFrags.Maximum, _save.BugFrags);
                for (int i = 0; i < _sub.Length; i++) _sub[i].Value = Math.Min(_sub[i].Maximum, _save.SubChip(i));
                RefreshVersionDependent();
                RefreshPack();
                RefreshTimes();
                RefreshFolders();
            }
            finally { _loading = false; }
            UpdateStatus();
        }

        void RefreshVersionDependent()
        {
            Bn4Version v = CurrentVersion;
            _save.Version = v;
            Bn4Version guess = _save.GuessVersion();
            if (v == Bn4Version.Unknown)
                _versionNote.Text = "Pick one so chip names and the chips you can add match your game.";
            else if (guess != Bn4Version.Unknown && guess != v)
                _versionNote.Text = "Careful: this save's Library holds chips that only " + (guess == Bn4Version.BlueMoon ? "Blue Moon" : "Red Sun") + " has.";
            else if (guess == Bn4Version.Unknown)
                _versionNote.Text = "The save does not say which game it is from; this is your choice. Red Sun has not been tested on a real save.";
            else
                _versionNote.Text = v == Bn4Version.RedSun ? "Worked out from the chips in the Library. Red Sun has not been tested on a real save." : "Worked out from the chips in the Library.";

            // the chips this game can actually have
            _addChip.Items.Clear();
            _addChipIds.Clear();
            _library.Items.Clear();
            _libraryIds.Clear();
            for (int id = 1; id < Bn4Data.ChipCount; id++)
            {
                Bn4Version only = Bn4Data.ExclusiveTo(id);
                bool otherGame = v != Bn4Version.Unknown && only != Bn4Version.Unknown && only != v;
                bool held = _save.InLibrary(id);
                if (Bn4Data.CodesOf(id).Length > 0 && !otherGame)
                {
                    _addChip.Items.Add(Bn4Data.ChipName(id, v));
                    _addChipIds.Add(id);
                }
                if (!otherGame || held)
                {
                    _library.Items.Add(string.Format("{0}  (#{1})", Bn4Data.ChipName(id, v), id), held);
                    _libraryIds.Add(id);
                }
            }
            FillCodes();
        }

        void RefreshPack()
        {
            _packGrid.Rows.Clear();
            foreach (Bn4PackItem item in _save.PackItems())
            {
                int row = _packGrid.Rows.Add(Bn4Data.ChipName(item.ChipId, _save.Version), item.Code.ToString(), item.Count);
                _packGrid.Rows[row].Tag = item;
            }
        }

        void RefreshTimes()
        {
            _timesGrid.Rows.Clear();
            var chipOf = new Dictionary<int, int>();
            foreach (var pair in Bn4Data.SpChipRecord) chipOf[pair.Value] = pair.Key;
            for (int r = 0; r < Bn4Save.ClearRecords; r++)
            {
                int frames = _save.ClearFrames(r);
                bool has = frames != Bn4Save.NoClearTime;
                int chip;
                bool hasChip = chipOf.TryGetValue(r, out chip);
                _timesGrid.Rows.Add(
                    Bn4Data.ClearTimeNames[r],
                    has ? frames.ToString() : "",
                    has ? Bn4Data.FormatTime(frames) : "-",
                    hasChip ? Bn4Data.ChipName(chip, _save.Version) : "-",
                    hasChip ? (has ? Bn4Data.SpAttack(r, frames).ToString() : "-") : "-",
                    hasChip ? Bn4Data.SpAttackByStep[r][0].ToString() : "-");
                _timesGrid.Rows[r].Tag = r;
            }
        }

        void RefreshFolders()
        {
            _folderGrid.Rows.Clear();
            for (int slot = 0; slot < Bn4Save.FolderSize; slot++)
            {
                var cells = new object[Bn4Save.FolderCount + 1];
                cells[0] = slot + 1;
                for (int f = 0; f < Bn4Save.FolderCount; f++)
                {
                    Bn4FolderSlot s = _save.FolderSlot(f, slot);
                    cells[f + 1] = s.ChipId == 0 ? "" : Bn4Data.ChipName(s.ChipId, _save.Version) + " " + s.Code;
                }
                _folderGrid.Rows.Add(cells);
            }
        }

        void UpdateStatus()
        {
            var problems = _save.FindUnverifiedEntries();
            _status.Text = "Checksum " + (_save.ChecksumValid ? "OK" : "does not match (saving here rewrites it)")
                + (problems.Count == 0 ? "" : "   -   " + problems.Count + " entr" + (problems.Count == 1 ? "y has" : "ies have") + " a wrong anti-tamper byte: " + problems[0])
                + (_dirty ? "   -   unsaved changes" : "");
            Text = "NaviDoctor - Battle Network 4 (GBA)" + (_dirty ? " *" : "");
        }

        void MarkDirty()
        {
            _dirty = true;
            UpdateStatus();
        }

        // ---------------------------------------------------------------------------------------------- events

        void VersionChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _loading = true;
            try { RefreshVersionDependent(); RefreshPack(); RefreshTimes(); RefreshFolders(); }
            finally { _loading = false; }
        }

        void FillCodes()
        {
            _addCode.Items.Clear();
            int index = _addChip.SelectedIndex;
            if (index < 0)
            {
                // typed text that matches a name exactly counts as a choice
                index = _addChip.Items.IndexOf(_addChip.Text);
            }
            if (index < 0 || index >= _addChipIds.Count) return;
            foreach (char c in Bn4Data.CodesOf(_addChipIds[index])) _addCode.Items.Add(c.ToString());
            if (_addCode.Items.Count > 0) _addCode.SelectedIndex = 0;
        }

        void AddChipClicked(object sender, EventArgs e)
        {
            int index = _addChip.SelectedIndex >= 0 ? _addChip.SelectedIndex : _addChip.Items.IndexOf(_addChip.Text);
            if (index < 0 || index >= _addChipIds.Count || _addCode.SelectedItem == null)
            {
                MessageBox.Show(this, "Pick a chip from the list, and one of its codes.", "Add chip");
                return;
            }
            int chip = _addChipIds[index], slot;
            if (!Bn4Save.TryFindSlot(chip, ((string)_addCode.SelectedItem)[0], out slot)) return;
            int count = Math.Min(Bn4Save.MaxPackCount, _save.PackCount(chip, slot) + (int)_addQty.Value);
            _save.SetPackCount(chip, slot, count);
            _loading = true;
            try { RefreshPack(); SyncLibrary(chip); }
            finally { _loading = false; }
            MarkDirty();
        }

        void PackEdited(object sender, DataGridViewCellEventArgs e)
        {
            if (_loading || e.RowIndex < 0 || e.ColumnIndex != 2) return;
            var item = (Bn4PackItem)_packGrid.Rows[e.RowIndex].Tag;
            int count;
            object cell = _packGrid.Rows[e.RowIndex].Cells[2].Value;
            if (!int.TryParse(cell == null ? "" : cell.ToString(), out count) || count < 0 || count > Bn4Save.MaxPackCount)
            {
                MessageBox.Show(this, "A pack holds 0 to " + Bn4Save.MaxPackCount + " of a chip.", "Quantity");
                count = item.Count;
            }
            _save.SetPackCount(item.ChipId, item.Slot, count);
            _loading = true;
            try { RefreshPack(); SyncLibrary(item.ChipId); }
            finally { _loading = false; }
            MarkDirty();
        }

        void SyncLibrary(int chipId)
        {
            int at = _libraryIds.IndexOf(chipId);
            if (at >= 0) _library.SetItemChecked(at, _save.InLibrary(chipId));
        }

        void LibraryItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_loading || e.Index < 0 || e.Index >= _libraryIds.Count) return;
            _save.SetInLibrary(_libraryIds[e.Index], e.NewValue == CheckState.Checked);
            MarkDirty();
        }

        void TimeEdited(object sender, DataGridViewCellEventArgs e)
        {
            if (_loading || e.RowIndex < 0 || e.ColumnIndex != 1) return;
            int record = (int)_timesGrid.Rows[e.RowIndex].Tag;
            object cell = _timesGrid.Rows[e.RowIndex].Cells[1].Value;
            string text = cell == null ? "" : cell.ToString().Trim();
            int frames;
            if (text.Length == 0) frames = Bn4Save.NoClearTime;
            else if (!int.TryParse(text, out frames) || frames < 1 || frames >= Bn4Save.NoClearTime)
            {
                MessageBox.Show(this, "Enter the time in frames, from 1 to 65534 (60 frames = 1 second), or leave it empty for none.", "Clear time");
                frames = _save.ClearFrames(record);
            }
            _save.SetClearFrames(record, frames);
            _loading = true;
            try { RefreshTimes(); }
            finally { _loading = false; }
            MarkDirty();
        }

        void SetSelectedTimes(int frames)
        {
            var rows = new List<int>();
            foreach (DataGridViewRow row in _timesGrid.SelectedRows) rows.Add((int)row.Tag);
            if (rows.Count == 0) return;
            foreach (int record in rows) _save.SetClearFrames(record, frames);
            _loading = true;
            try { RefreshTimes(); }
            finally { _loading = false; }
            MarkDirty();
        }

        // ---------------------------------------------------------------------------------------------- saving

        void SaveAsClicked(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Save Battle Network 4 save as...";
                dialog.FileName = Path.GetFileName(_path);
                dialog.Filter = "GBA save|*.srm;*.sav|All files|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK) SaveTo(dialog.FileName, false);
            }
        }

        /// <summary>Writes the save. Overwriting a file first copies it to a time-stamped .bak file next to it.</summary>
        void SaveTo(string path, bool backup)
        {
            try
            {
                string note = "";
                if (backup && File.Exists(path))
                {
                    string copy = path + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    File.Copy(path, copy, false);
                    note = "\nThe old file was kept as " + Path.GetFileName(copy) + ".";
                }
                _save.Save(path);
                _dirty = false;
                UpdateStatus();
                MessageBox.Show(this, "Saved " + Path.GetFileName(path) + "." + note, "Saved");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The save could not be written:\n" + ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void OnClosing(object sender, FormClosingEventArgs e)
        {
            if (!_dirty) return;
            DialogResult answer = MessageBox.Show(this, "Save your changes to " + Path.GetFileName(_path) + " before closing?", "Unsaved changes", MessageBoxButtons.YesNoCancel);
            if (answer == DialogResult.Cancel) { e.Cancel = true; return; }
            if (answer == DialogResult.Yes)
            {
                SaveTo(_path, true);
                if (_dirty) e.Cancel = true;
            }
        }
    }
}
