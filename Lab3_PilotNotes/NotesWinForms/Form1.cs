using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PilotNotes.Core;

namespace NotesWinForms
{
    public partial class Form1 : Form
    {
        private List<Note> allNotes = new List<Note>();
        private readonly JsonNoteStore store;
        private bool isDirty;

        public Form1() : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PilotNotes.WinForms", "notes.json"))
        {
        }

        internal Form1(string storagePath)
        {
            InitializeComponent();
            lblStorage.Text = $"Хранилище: {storagePath}";
            hints.SetToolTip(lblStorage, storagePath);

            store = new JsonNoteStore(storagePath);
            LoadFromStore(true);
            UpdateButtons();
            UpdateSaveState();
        }

        private void SetDirty(bool value) { isDirty = value; UpdateSaveState(); UpdateButtons(); }
        private void UpdateSaveState()
        {
            lblSaveState.Text = isDirty ? "Есть несохранённые изменения" : "Все изменения сохранены";
            lblSaveState.BackColor = isDirty ? Color.FromArgb(245, 236, 218) : Color.FromArgb(215, 230, 244);
            lblSaveState.ForeColor = isDirty ? Color.FromArgb(110, 75, 38) : Accent;
        }
        private void UpdateButtons() { btnAdd.Enabled = !string.IsNullOrWhiteSpace(txtDraft.Text); btnDelete.Enabled = lstNotes.SelectedItem is Note; btnLoad.Enabled = !isDirty; }

        private void RenderNotes()
        {
            List<Note> visible = NoteRules.Find(allNotes, txtQuery.Text);
            lstNotes.DataSource = null;
            lstNotes.DisplayMember = nameof(Note.Text);
            lstNotes.DataSource = visible;
            lstNotes.ClearSelected();
            lstNotes.HorizontalExtent = visible.Count == 0 ? 0 : visible.Max(MeasureNote);
            lblEmpty.Text = allNotes.Count == 0 ? "Добавьте первую заметку" : "По запросу ничего не найдено";
            lblEmpty.Visible = visible.Count == 0;
            lblCount.Text = $"Показано: {visible.Count}. Всего: {allNotes.Count}";
            UpdateButtons();
        }

        private void txtDraft_TextChanged(object sender, EventArgs e) => UpdateButtons();
        private void lstNotes_SelectedIndexChanged(object sender, EventArgs e) => UpdateButtons();

        private void txtDraft_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnAdd.PerformClick();
        }

        private void txtQuery_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnSearch.PerformClick();
        }

        private static string NoteId(Note note) => $"#{note.Id}";
        private static string NoteLine(Note note) => note.Text.Replace('\r', ' ').Replace('\n', ' ');

        private int MeasureNote(Note note)
        {
            return 44 + TextRenderer.MeasureText(NoteId(note), lstNotes.Font).Width
                + TextRenderer.MeasureText(NoteLine(note), lstNotes.Font).Width;
        }

        private void lstNotes_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || !(lstNotes.Items[e.Index] is Note note)) return;

            bool selected = (e.State & DrawItemState.Selected) != 0;
            Rectangle bounds = e.Bounds;
            Color background = selected ? Color.FromArgb(203, 222, 241)
                : e.Index % 2 == 0 ? Field : Color.FromArgb(240, 246, 252);
            using (var fill = new SolidBrush(background))
                e.Graphics.FillRectangle(fill, bounds);

            const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;
            int badgeWidth = TextRenderer.MeasureText(NoteId(note), e.Font).Width;
            var badge = new Rectangle(bounds.X + 12, bounds.Y, badgeWidth, bounds.Height);
            var text = new Rectangle(badge.Right + 16, bounds.Y,
                Math.Max(0, bounds.Right - badge.Right - 24), bounds.Height);
            TextRenderer.DrawText(e.Graphics, NoteId(note), e.Font, badge, selected ? Accent : Muted, flags);
            TextRenderer.DrawText(e.Graphics, NoteLine(note), e.Font, text, Ink, flags);
            e.DrawFocusRectangle();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string clean = NoteRules.CleanText(txtDraft.Text);
                Note created = new Note { Id = NoteRules.NextId(allNotes), Text = clean };
                allNotes.Add(created);
                txtDraft.Clear();
                SetDirty(true);
                RenderNotes();
                lblStatus.Text = $"Добавлена заметка Id = {created.Id}.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка добавления: " + ex.Message;
                MessageBox.Show(this, ex.Message, "Заметки пилота — Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Note selected = lstNotes.SelectedItem as Note;
            if (selected == null) { lblStatus.Text = "Выберите заметку для удаления."; return; }
            long targetId = selected.Id;
            if (allNotes.RemoveAll(n => n.Id == targetId) > 0)
            {
                SetDirty(true);
                RenderNotes();
                lblStatus.Text = $"Удалена заметка Id = {targetId}.";
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) { RenderNotes(); lblStatus.Text = $"Поиск выполнен ({lblCount.Text})."; }
        private void btnReset_Click(object sender, EventArgs e) { txtQuery.Clear(); RenderNotes(); lblStatus.Text = "Поиск сброшен."; }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                store.Save(allNotes);
                SetDirty(false);
                lblStatus.Text = $"Журнал сохранён ({allNotes.Count} заметок).";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка сохранения: " + ex.Message;
                MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadFromStore(false);

        private void LoadFromStore(bool isStartup)
        {
            if (isDirty) { lblStatus.Text = "Загрузка запрещена: есть несохранённые изменения."; return; }
            try
            {
                allNotes = store.Load().ToList();
                txtQuery.Clear();
                txtDraft.Clear();
                SetDirty(false);
                RenderNotes();
                lblStatus.Text = isStartup ? $"Журнал загружен при запуске ({allNotes.Count} заметок)." : $"Журнал загружен из файла ({allNotes.Count} заметок).";
            }
            catch (Exception ex)
            {
                RenderNotes();
                lblStatus.Text = "Ошибка загрузки: " + ex.Message;
                if (!isStartup) MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
