using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RaceLog
{
    public partial class Form1 : Form
    {
        private List<RaceResult> allResults = new List<RaceResult>();
        private readonly RaceRepository repository;
        private readonly string storagePath;
        private bool isBinding;
        private readonly Label emptyResults = new Label
        {
            AutoSize = true,
            BackColor = Surface,
            ForeColor = Muted,
            Padding = new Padding(12, 8, 12, 8)
        };

        public Form1() : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RaceLogLab2"))
        {
        }

        internal Form1(string folder)
        {
            InitializeComponent();
            gridResults.AutoGenerateColumns = false;
            gridResults.DataSource = source;
            Controls.Add(emptyResults);
            emptyResults.BringToFront();
            Layout += (sender, args) => PositionEmptyState();
            txtSearch.KeyDown += txtSearch_KeyDown;
            Shown += (sender, args) => ClearInputFields();

            cmbCar.Items.AddRange(RaceRules.Cars);
            cmbCar.SelectedIndex = 0;

            cmbTrack.Items.AddRange(RaceRules.Tracks);
            cmbTrack.SelectedIndex = 0;

            cmbTrackFilter.Items.Add(RaceQuery.AllTracksOption);
            cmbTrackFilter.Items.AddRange(RaceRules.Tracks);
            cmbTrackFilter.SelectedIndex = 0;

            storagePath = Path.Combine(folder, "racelog.sqlite3");
            lblStorage.Text = $"Хранилище: {storagePath}";

            repository = new RaceRepository(storagePath);
            try
            {
                Directory.CreateDirectory(folder);
                repository.Initialize(Path.Combine(folder, "racelog.db"));
                Reload();
                SetStatus("Журнал успешно загружен.");
            }
            catch (Exception ex) { ShowError("Ошибка инициализации БД: " + ex.Message); }
        }

        private void Reload()
        {
            allResults = repository.GetAll();
            string selected = cmbTrackFilter.SelectedItem?.ToString() ?? RaceQuery.AllTracksOption;
            cmbTrackFilter.BeginUpdate();
            cmbTrackFilter.Items.Clear();
            cmbTrackFilter.Items.Add(RaceQuery.AllTracksOption);
            cmbTrackFilter.Items.AddRange(RaceRules.Tracks.Union(allResults.Select(row => row.Track)).ToArray());
            cmbTrackFilter.SelectedIndex = Math.Max(0, cmbTrackFilter.Items.IndexOf(selected));
            cmbTrackFilter.EndUpdate();
            ApplyFilter();
        }

        private void PositionEmptyState()
        {
            emptyResults.Location = new Point(gridResults.Left + 4,
                gridResults.Top + gridResults.ColumnHeadersHeight + 8);
        }
        private void ApplyFilter()
        {
            List<RaceResult> visible = RaceQuery.Apply(allResults, txtSearch.Text, cmbTrackFilter.SelectedItem?.ToString() ?? RaceQuery.AllTracksOption);
            isBinding = true;
            try
            {
                source.DataSource = visible;
                gridResults.CurrentCell = null;
                gridResults.ClearSelection();
            }
            finally
            {
                isBinding = false;
            }
            PositionEmptyState();
            emptyResults.Visible = visible.Count == 0;
            emptyResults.Text = allResults.Count == 0
                ? "Добавьте первый заезд или загрузите копию журнала."
                : "По выбранным условиям заезды не найдены.";
            lblStatus.Text = $"Показано: {source.Count}. Всего: {allResults.Count}";
        }
        private void SetStatus(string msg) => lblStatus.Text = $"{msg}  ·  Показано: {source.Count}. Всего: {allResults.Count}";
        private void ShowError(string msg) { lblStatus.Text = "Ошибка: " + msg; MessageBox.Show(this, msg, "RaceLog — Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        private RaceResult ReadInput(long id)
        {
            if (!int.TryParse((txtSeconds.Text ?? "").Trim(), out int lapSeconds))
                throw new ArgumentException("Время круга должно быть целым числом секунд.");
            var row = new RaceResult
            {
                Id = id,
                Driver = (txtDriver.Text ?? "").Trim(),
                Car = cmbCar.SelectedItem?.ToString() ?? "",
                Track = cmbTrack.SelectedItem?.ToString() ?? "",
                LapSeconds = lapSeconds
            };
            if (id == 0) RaceRules.ValidateNew(row);
            else RaceRules.Validate(row);
            return row;
        }

        private void ClearInputFields()
        {
            txtDriver.Clear();
            txtSeconds.Clear();
            SelectCatalogItem(cmbCar, RaceRules.Cars, RaceRules.Cars[0]);
            SelectCatalogItem(cmbTrack, RaceRules.Tracks, RaceRules.Tracks[0]);
            gridResults.ClearSelection();
            txtDriver.Focus();
        }
        private RaceResult GetSelectedResult() => gridResults.SelectedRows.Count == 1 ? gridResults.SelectedRows[0].DataBoundItem as RaceResult : null;

        private void gridResults_SelectionChanged(object sender, EventArgs e)
        {
            if (isBinding) return;
            RaceResult s = GetSelectedResult();
            if (s == null) return;
            txtDriver.Text = s.Driver;
            txtSeconds.Text = s.LapSeconds.ToString();
            SelectCatalogItem(cmbCar, RaceRules.Cars, s.Car);
            SelectCatalogItem(cmbTrack, RaceRules.Tracks, s.Track);
        }

        private static void SelectCatalogItem(ComboBox combo, string[] options, string value)
        {
            if (combo.Items.Count > options.Length)
                combo.Items.RemoveAt(options.Length);

            int index = combo.Items.IndexOf(value);
            combo.SelectedIndex = index >= 0 ? index : combo.Items.Add(value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try { var r = ReadInput(0); long id = repository.Add(r); Reload(); ClearInputFields(); SetStatus($"Добавлен заезд Id = {id}."); }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                var s = GetSelectedResult();
                if (s == null) { MessageBox.Show(this, "Выберите строку в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                var u = ReadInput(s.Id); repository.Update(u); Reload(); ClearInputFields(); SetStatus($"Обновлён заезд Id = {u.Id}.");
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                var s = GetSelectedResult();
                if (s == null) { MessageBox.Show(this, "Выберите строку в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (MessageBox.Show(this, $"Удалить запись Id = {s.Id} ({s.Driver})?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                repository.Delete(s.Id); Reload(); ClearInputFields(); SetStatus($"Удалён заезд Id = {s.Id}.");
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearInputFields(); SetStatus("Поля очищены."); }
        private void btnReload_Click(object sender, EventArgs e)
        {
            try
            {
                Reload();
                SetStatus("Данные обновлены из БД.");
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            ApplyFilter();
        }

        private void btnFilter_Click(object sender, EventArgs e) => ApplyFilter();
        private void btnResetFilter_Click(object sender, EventArgs e) { txtSearch.Clear(); cmbTrackFilter.SelectedIndex = 0; ApplyFilter(); }

        private void btnSaveJson_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "Заезды.json" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (string.Equals(Path.GetFullPath(dlg.FileName), Path.GetFullPath(storagePath), StringComparison.OrdinalIgnoreCase)) { ShowError("Нельзя перезаписывать файл БД."); return; }
                try { var all = repository.GetAll(); RaceTransfer.SaveJson(dlg.FileName, all); SetStatus($"Сохранено в JSON ({all.Count})."); }
                catch (Exception ex) { ShowError(ex.Message); }
            }
        }

        private void btnSaveXml_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog { Filter = "XML (*.xml)|*.xml", FileName = "Заезды.xml" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (string.Equals(Path.GetFullPath(dlg.FileName), Path.GetFullPath(storagePath), StringComparison.OrdinalIgnoreCase)) { ShowError("Нельзя перезаписывать файл БД."); return; }
                try { var all = repository.GetAll(); RaceTransfer.SaveXml(dlg.FileName, all); SetStatus($"Сохранено в XML ({all.Count})."); }
                catch (Exception ex) { ShowError(ex.Message); }
            }
        }

        private void btnLoadJson_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Filter = "JSON (*.json)|*.json" })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) RestoreFromFile(dlg.FileName, true);
            }
        }

        private void btnLoadXml_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Filter = "XML (*.xml)|*.xml" })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) RestoreFromFile(dlg.FileName, false);
            }
        }

        private void RestoreFromFile(string path, bool isJson)
        {
            try
            {
                List<RaceResult> imported = isJson ? RaceTransfer.LoadJson(path) : RaceTransfer.LoadXml(path);
                RaceRules.ValidateImport(imported);
                if (MessageBox.Show(this, $"Заменить текущий журнал ({allResults.Count}) данными из файла ({imported.Count})?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                repository.ReplaceAll(imported);
                txtSearch.Clear(); cmbTrackFilter.SelectedIndex = 0; Reload(); ClearInputFields();
                SetStatus($"Восстановлено записей: {imported.Count}.");
            }
            catch (Exception ex) { ShowError("Ошибка восстановления: " + ex.Message); }
        }
    }
}
