using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using RaceData;

namespace RaceLog
{
    public partial class Form1 : Form
    {
        private const string AllTracksOption = "Все трассы";
        private readonly RaceTransfer transfer = new RaceTransfer();
        private List<RaceResult> allRows = new List<RaceResult>();
        private CancellationTokenSource active;
        private int pingCount;
        private bool hasLoadedJournal;

        public Form1()
        {
            InitializeComponent();
            gridResults.AutoGenerateColumns = false;

            cmbTrack.Items.Add(AllTracksOption);
            cmbTrack.Items.AddRange(RaceRules.Tracks);
            cmbTrack.SelectedIndex = 0;

            txtSource.Text = FindDefaultDatabasePath();
            btnCancel.Enabled = false;

            ApplyFilter();
            ShowStatus("Выберите источник и нажмите «Загрузить».");
            lblTime.Text = "Время: —";
            lblPing.Text = "Отклик: 0";
        }

        private static string FindDefaultDatabasePath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates =
            {
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "Данные", "Заезды.db")),
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "Данные", "Заезды.db")),
                Path.GetFullPath(Path.Combine(baseDir, "Данные", "Заезды.db")),
                Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "Данные", "Заезды.db"))
            };
            foreach (string c in candidates) if (File.Exists(c)) return c;
            return candidates[0];
        }

        private CancellationTokenSource BeginOperation(string initialStatus)
        {
            var run = new CancellationTokenSource();
            active = run;
            btnLoad.Enabled = false; btnExport.Enabled = false; btnChoose.Enabled = false; txtSource.Enabled = false; chkSlow.Enabled = false; btnCancel.Enabled = true;
            bar.ShowPercent(0);
            ShowStatus(initialStatus); lblTime.Text = "Время: выполняется...";
            return run;
        }

        private void EndOperation(CancellationTokenSource run, Stopwatch sw, bool slowMode)
        {
            sw.Stop();
            if (ReferenceEquals(active, run)) active = null;
            run.Dispose();
            if (IsDisposed) return;
            btnLoad.Enabled = true; btnExport.Enabled = true; btnChoose.Enabled = true; txtSource.Enabled = true; chkSlow.Enabled = true; btnCancel.Enabled = false;
            lblTime.Text = $"Время: {sw.Elapsed.TotalSeconds:F2} с ({(slowMode ? "с учебной задержкой" : "без задержки")})";
        }

        private IProgress<WorkProgress> CreateProgressHandler(CancellationTokenSource run)
        {
            return new Progress<WorkProgress>(p =>
            {
                if (IsDisposed || !ReferenceEquals(active, run) || run.IsCancellationRequested) return;
                if (p.Total == 0 && p.Stage == "Запись копии") { bar.ShowIndeterminate(); ShowStatus("Запись копии JSON..."); }
                else { bar.ShowPercent(p.Percent); ShowStatus($"{p.Stage}: {p.Done} из {p.Total} ({p.Percent}%)"); }
            });
        }

        private void ApplyFilter()
        {
            string selectedTrack = cmbTrack.SelectedItem?.ToString() ?? AllTracksOption;
            IEnumerable<RaceResult> query = allRows;
            if (!string.IsNullOrWhiteSpace(selectedTrack) && selectedTrack != AllTracksOption) query = query.Where(r => r.Track == selectedTrack);
            List<RaceResult> visible = query.OrderBy(r => r.Id).ToList();
            source.DataSource = visible;
            gridResults.DataSource = source;
            gridResults.ClearSelection();
            lblCount.Text = $"Показано: {visible.Count}. Всего: {allRows.Count}";
            lblEmpty.Text = !hasLoadedJournal ? "Загрузите файл, чтобы увидеть заезды"
                : allRows.Count == 0 ? "В журнале нет заездов" : "По выбранной трассе заездов нет";
            lblEmpty.Visible = visible.Count == 0;
        }

        private void ShowStatus(string message, Color? color = null)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color ?? Ink;
            hints.SetToolTip(lblStatus, message);
        }

        private void txtSource_TextChanged(object sender, EventArgs e)
        {
            hints.SetToolTip(txtSource, txtSource.Text);
        }

        private void cmbTrack_DrawItem(object sender, DrawItemEventArgs e)
        {
            bool selected = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
            using (var fill = new SolidBrush(selected ? Color.FromArgb(203, 222, 241) : Field))
                e.Graphics.FillRectangle(fill, e.Bounds);
            if (e.Index >= 0)
            {
                var text = Rectangle.Inflate(e.Bounds, -6, 0);
                TextRenderer.DrawText(e.Graphics, cmbTrack.GetItemText(cmbTrack.Items[e.Index]), e.Font, text, Ink,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
            e.DrawFocusRectangle();
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            if (active != null) return;
            using (var dlg = new OpenFileDialog { Title = "Выберите файл журнала", Filter = "Файлы журнала (*.db;*.sqlite)|*.db;*.sqlite|Все файлы (*.*)|*.*" })
            {
                if (!string.IsNullOrWhiteSpace(txtSource.Text))
                {
                    string dir = Path.GetDirectoryName(txtSource.Text);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) dlg.InitialDirectory = dir;
                }
                if (dlg.ShowDialog(this) == DialogResult.OK) { txtSource.Text = dlg.FileName; ShowStatus("Выбран источник: " + Path.GetFileName(dlg.FileName)); }
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            if (active != null) return;
            string path = (txtSource.Text ?? "").Trim();
            bool slowMode = chkSlow.Checked;
            var run = BeginOperation("Подготовка к загрузке...");
            var progress = CreateProgressHandler(run);
            var sw = Stopwatch.StartNew();
            try
            {
                List<RaceResult> loaded = await transfer.LoadAsync(path, slowMode, progress, run.Token);
                run.Token.ThrowIfCancellationRequested();
                if (IsDisposed) return;
                allRows = loaded;
                hasLoadedJournal = true;
                ApplyFilter();
                bar.ShowPercent(100);
                ShowStatus($"Загружено записей: {loaded.Count}", Accent);
            }
            catch (OperationCanceledException) { if (!IsDisposed) { bar.ShowPercent(0); ShowStatus("Загрузка отменена. Прежняя таблица сохранена.", Muted); } }
            catch (Exception ex) { if (!IsDisposed) { bar.ShowPercent(0); ShowStatus("Ошибка загрузки: " + ex.Message, Color.MistyRose); MessageBox.Show(this, ex.Message, "RaceLog — Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error); } }
            finally { EndOperation(run, sw, slowMode); }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (active != null) return;
            string sourcePath = (txtSource.Text ?? "").Trim();
            using (var dlg = new SaveFileDialog { Title = "Экспорт всего журнала в JSON", Filter = "Файлы JSON (*.json)|*.json", FileName = "Заезды.json" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string targetPath = dlg.FileName;
                bool slowMode = chkSlow.Checked;
                var run = BeginOperation("Подготовка к экспорту...");
                var progress = CreateProgressHandler(run);
                var sw = Stopwatch.StartNew();
                try
                {
                    int count = await transfer.ExportAsync(sourcePath, targetPath, slowMode, progress, run.Token);
                    if (IsDisposed) return;
                    bar.ShowPercent(100);
                    ShowStatus($"Экспорт завершён. Сохранено записей: {count}", Accent);
                }
                catch (OperationCanceledException) { if (!IsDisposed) { bar.ShowPercent(0); ShowStatus("Экспорт отменён до замены готовой копии.", Muted); } }
                catch (Exception ex) { if (!IsDisposed) { bar.ShowPercent(0); ShowStatus("Ошибка экспорта: " + ex.Message, Color.MistyRose); MessageBox.Show(this, ex.Message, "RaceLog — Ошибка экспорта", MessageBoxButtons.OK, MessageBoxIcon.Error); } }
                finally { EndOperation(run, sw, slowMode); }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) { active?.Cancel(); btnCancel.Enabled = false; ShowStatus("Ожидаем завершения отмены..."); }
        private void btnShowFilter_Click(object sender, EventArgs e) => ApplyFilter();
        private void btnPing_Click(object sender, EventArgs e) { pingCount++; lblPing.Text = $"Отклик: {pingCount}"; }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e) { if (active != null) { e.Cancel = true; active.Cancel(); btnCancel.Enabled = false; ShowStatus("Дождитесь отмены и закройте окно ещё раз."); } }
    }
}
