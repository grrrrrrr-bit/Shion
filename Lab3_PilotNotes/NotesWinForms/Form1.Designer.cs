using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NotesWinForms
{
    partial class Form1
    {
        private IContainer components;
        private Label lblDraft;
        private TextBox txtDraft;
        private Button btnAdd;
        private Label lblQuery;
        private TextBox txtQuery;
        private Button btnSearch;
        private Button btnReset;
        private ListBox lstNotes;
        private Label lblEmpty;
        private Button btnDelete;
        private Button btnSave;
        private Button btnLoad;
        private Label lblCount;
        private Label lblSaveState;
        private Label lblStatus;
        private Label lblStorage;
        private ToolTip hints;

        private static readonly Color Canvas = Color.FromArgb(239, 244, 249);
        private static readonly Color Surface = Color.FromArgb(250, 252, 254);
        private static readonly Color Field = Color.FromArgb(228, 237, 246);
        private static readonly Color Outline = Color.FromArgb(161, 181, 202);
        private static readonly Color Ink = Color.FromArgb(32, 54, 75);
        private static readonly Color Muted = Color.FromArgb(74, 98, 121);
        private static readonly Color Accent = Color.FromArgb(54, 92, 130);

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            hints = new ToolTip(components);
            var header = new Panel();
            var accentBar = new Panel();
            var title = new Label();
            var controls = new Panel();
            var journal = new Panel();
            var journalTitle = new Label();

            lblDraft = new Label();
            txtDraft = new TextBox();
            btnAdd = new Button();
            lblQuery = new Label();
            txtQuery = new TextBox();
            btnSearch = new Button();
            btnReset = new Button();
            lstNotes = new ListBox();
            lblEmpty = new Label();
            btnDelete = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            lblCount = new Label();
            lblSaveState = new Label();
            lblStatus = new Label();
            lblStorage = new Label();

            SuspendLayout();
            header.SuspendLayout();
            controls.SuspendLayout();
            journal.SuspendLayout();

            Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            ForeColor = Ink;
            BackColor = Canvas;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1032, 682);
            MinimumSize = new Size(830, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Заметки пилота";
            Name = "Form1";

            header.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            header.Bounds = new Rectangle(24, 20, 984, 86);
            header.BackColor = Surface;
            header.TabIndex = 0;
            accentBar.Bounds = new Rectangle(0, 0, 4, 86);
            accentBar.BackColor = Accent;
            title.Bounds = new Rectangle(22, 12, 438, 58);
            title.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            title.Text = "Заметки пилота";
            title.TextAlign = ContentAlignment.MiddleLeft;

            lblSaveState.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSaveState.Bounds = new Rectangle(656, 26, 306, 34);
            lblSaveState.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSaveState.BackColor = Color.FromArgb(215, 230, 244);
            lblSaveState.ForeColor = Accent;
            lblSaveState.Text = "Все изменения сохранены";
            lblSaveState.TextAlign = ContentAlignment.MiddleCenter;
            header.Controls.AddRange(new Control[] { accentBar, title, lblSaveState });

            controls.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            controls.Bounds = new Rectangle(24, 120, 984, 116);
            controls.BackColor = Surface;
            controls.TabIndex = 1;

            lblDraft.Bounds = new Rectangle(18, 19, 130, 26);
            lblDraft.ForeColor = Muted;
            lblDraft.Text = "Новая заметка";
            lblDraft.TextAlign = ContentAlignment.MiddleLeft;
            txtDraft.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDraft.Location = new Point(154, 21);
            txtDraft.Width = 665;
            txtDraft.BackColor = Field;
            txtDraft.ForeColor = Ink;
            txtDraft.BorderStyle = BorderStyle.FixedSingle;
            txtDraft.AccessibleName = "Новая заметка";
            txtDraft.TabIndex = 0;
            txtDraft.TextChanged += txtDraft_TextChanged;
            txtDraft.KeyDown += txtDraft_KeyDown;

            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Bounds = new Rectangle(832, 15, 134, 38);
            btnAdd.Text = "Добавить";
            btnAdd.TabIndex = 1;
            btnAdd.Click += btnAdd_Click;
            StyleButton(btnAdd, Accent, Color.FromArgb(249, 252, 255));

            lblQuery.Bounds = new Rectangle(18, 69, 130, 26);
            lblQuery.ForeColor = Muted;
            lblQuery.Text = "Поиск по тексту";
            lblQuery.TextAlign = ContentAlignment.MiddleLeft;
            txtQuery.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtQuery.Location = new Point(154, 71);
            txtQuery.Width = 535;
            txtQuery.BackColor = Field;
            txtQuery.ForeColor = Ink;
            txtQuery.BorderStyle = BorderStyle.FixedSingle;
            txtQuery.AccessibleName = "Поиск по тексту";
            txtQuery.TabIndex = 2;
            txtQuery.KeyDown += txtQuery_KeyDown;

            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Bounds = new Rectangle(702, 65, 117, 38);
            btnSearch.Text = "Найти";
            btnSearch.TabIndex = 3;
            btnSearch.Click += btnSearch_Click;
            StyleButton(btnSearch, Field, Ink);

            btnReset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReset.Bounds = new Rectangle(832, 65, 134, 38);
            btnReset.Text = "Сбросить";
            btnReset.TabIndex = 4;
            btnReset.Click += btnReset_Click;
            StyleButton(btnReset, Field, Ink);
            controls.Controls.AddRange(new Control[] { lblDraft, txtDraft, btnAdd, lblQuery, txtQuery, btnSearch, btnReset });

            journal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            journal.Bounds = new Rectangle(24, 250, 984, 352);
            journal.BackColor = Surface;
            journal.TabIndex = 2;

            journalTitle.Bounds = new Rectangle(18, 12, 308, 26);
            journalTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            journalTitle.Text = "Журнал заметок";
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCount.Bounds = new Rectangle(582, 14, 384, 24);
            lblCount.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCount.ForeColor = Muted;
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            lblCount.Text = "Показано: 0. Всего: 0";

            lstNotes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstNotes.Bounds = new Rectangle(18, 48, 948, 234);
            lstNotes.BackColor = Field;
            lstNotes.ForeColor = Ink;
            lstNotes.BorderStyle = BorderStyle.None;
            lstNotes.ItemHeight = 42;
            lstNotes.IntegralHeight = false;
            lstNotes.HorizontalScrollbar = true;
            lstNotes.DrawMode = DrawMode.OwnerDrawFixed;
            lstNotes.AccessibleName = "Список заметок";
            lstNotes.TabIndex = 0;
            lstNotes.DrawItem += lstNotes_DrawItem;
            lstNotes.SelectedIndexChanged += lstNotes_SelectedIndexChanged;

            lblEmpty.Anchor = lstNotes.Anchor;
            lblEmpty.Bounds = lstNotes.Bounds;
            lblEmpty.BackColor = Field;
            lblEmpty.ForeColor = Muted;
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblEmpty.Text = "Добавьте первую заметку";

            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.Bounds = new Rectangle(18, 299, 154, 38);
            btnSave.Text = "Сохранить";
            btnSave.TabIndex = 1;
            btnSave.Click += btnSave_Click;
            StyleButton(btnSave, Accent, Color.FromArgb(249, 252, 255));

            btnLoad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLoad.Bounds = new Rectangle(184, 299, 154, 38);
            btnLoad.Text = "Загрузить";
            btnLoad.TabIndex = 2;
            btnLoad.Click += btnLoad_Click;
            StyleButton(btnLoad, Field, Ink);

            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.Bounds = new Rectangle(746, 299, 220, 38);
            btnDelete.Text = "Удалить выбранную";
            btnDelete.TabIndex = 3;
            btnDelete.Click += btnDelete_Click;
            StyleButton(btnDelete, Field, Color.FromArgb(135, 62, 70));
            journal.Controls.AddRange(new Control[] { journalTitle, lblCount, lstNotes, btnSave, btnLoad, btnDelete });
            journal.Controls.Add(lblEmpty);
            lblEmpty.BringToFront();

            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Bounds = new Rectangle(24, 615, 984, 24);
            lblStatus.AutoEllipsis = true;
            lblStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblStatus.Text = "Готово.";
            lblStorage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStorage.Bounds = new Rectangle(24, 647, 984, 20);
            lblStorage.AutoEllipsis = true;
            lblStorage.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblStorage.ForeColor = Muted;

            Controls.AddRange(new Control[] { header, controls, journal, lblStatus, lblStorage });
            header.ResumeLayout(false);
            controls.ResumeLayout(false);
            controls.PerformLayout();
            journal.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void StyleButton(Button button, Color background, Color foreground)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.BackColor = background;
            button.ForeColor = foreground;
            button.FlatAppearance.BorderColor = Outline;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(background, 0.15F);
            button.Paint += DrawDisabledButton;
        }

        private static void DrawDisabledButton(object sender, PaintEventArgs e)
        {
            var button = (Button)sender;
            if (button.Enabled) return;
            var inside = Rectangle.Inflate(button.ClientRectangle, -1, -1);
            using (var fill = new SolidBrush(Field))
                e.Graphics.FillRectangle(fill, inside);
            TextRenderer.DrawText(e.Graphics, button.Text, button.Font, inside, Color.FromArgb(92, 113, 134),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }
}
