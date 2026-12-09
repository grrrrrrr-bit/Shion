using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RaceLog
{
    partial class Form1
    {
        private IContainer components;
        private Label lblSource;
        private TextBox txtSource;
        private Button btnChoose;
        private Button btnLoad;
        private Button btnExport;
        private Button btnCancel;
        private CheckBox chkSlow;
        private Label lblTrack;
        private ComboBox cmbTrack;
        private Button btnShowFilter;
        private Label lblCount;
        private Label lblEmpty;
        private DataGridView gridResults;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDriver;
        private DataGridViewTextBoxColumn colCar;
        private DataGridViewTextBoxColumn colTrack;
        private DataGridViewTextBoxColumn colLapSeconds;
        private BindingSource source;
        private TransferProgressBar bar;
        private Label lblStatus;
        private Label lblTime;
        private Button btnPing;
        private Label lblPing;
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
            var subtitle = new Label();
            var operations = new Panel();
            var results = new Panel();
            var progress = new Panel();

            lblSource = new Label();
            txtSource = new TextBox();
            btnChoose = new Button();
            btnLoad = new Button();
            btnExport = new Button();
            btnCancel = new Button();
            chkSlow = new CheckBox();
            lblTrack = new Label();
            cmbTrack = new ComboBox();
            btnShowFilter = new Button();
            lblCount = new Label();
            lblEmpty = new Label();
            gridResults = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colDriver = new DataGridViewTextBoxColumn();
            colCar = new DataGridViewTextBoxColumn();
            colTrack = new DataGridViewTextBoxColumn();
            colLapSeconds = new DataGridViewTextBoxColumn();
            source = new BindingSource(components);
            bar = new TransferProgressBar();
            lblStatus = new Label();
            lblTime = new Label();
            btnPing = new Button();
            lblPing = new Label();

            SuspendLayout();
            header.SuspendLayout();
            operations.SuspendLayout();
            results.SuspendLayout();
            progress.SuspendLayout();
            ((ISupportInitialize)gridResults).BeginInit();
            ((ISupportInitialize)source).BeginInit();

            Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            ForeColor = Ink;
            BackColor = Canvas;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1140, 760);
            MinimumSize = new Size(940, 660);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RaceLog — журнал заездов";
            Name = "Form1";
            FormClosing += Form1_FormClosing;

            header.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            header.Bounds = new Rectangle(24, 20, 1092, 88);
            header.BackColor = Surface;
            header.TabIndex = 0;
            accentBar.Bounds = new Rectangle(0, 0, 4, 88);
            accentBar.BackColor = Accent;
            title.Bounds = new Rectangle(22, 8, 570, 46);
            title.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            title.Text = "Журнал заездов";
            subtitle.Bounds = new Rectangle(24, 57, 570, 22);
            subtitle.ForeColor = Muted;
            subtitle.Text = "Асинхронная загрузка и экспорт";
            header.Controls.AddRange(new Control[] { accentBar, title, subtitle });

            operations.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            operations.Bounds = new Rectangle(24, 122, 1092, 132);
            operations.BackColor = Surface;
            operations.TabIndex = 1;

            lblSource.Bounds = new Rectangle(18, 12, 208, 22);
            lblSource.ForeColor = Muted;
            lblSource.Text = "Файл журнала";
            txtSource.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSource.Location = new Point(18, 38);
            txtSource.Width = 887;
            txtSource.BackColor = Field;
            txtSource.ForeColor = Ink;
            txtSource.BorderStyle = BorderStyle.FixedSingle;
            txtSource.AccessibleName = "Путь к файлу журнала";
            txtSource.TabIndex = 0;
            txtSource.TextChanged += txtSource_TextChanged;

            btnChoose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChoose.Bounds = new Rectangle(917, 32, 157, 36);
            btnChoose.Text = "Выбрать файл";
            btnChoose.TabIndex = 1;
            btnChoose.Click += btnChoose_Click;
            StyleButton(btnChoose, Field, Ink);

            btnLoad.Bounds = new Rectangle(18, 80, 146, 38);
            btnLoad.Text = "Загрузить";
            btnLoad.TabIndex = 2;
            btnLoad.Click += btnLoad_Click;
            StyleButton(btnLoad, Accent, Color.FromArgb(249, 252, 255));

            btnExport.Bounds = new Rectangle(176, 80, 174, 38);
            btnExport.Text = "Экспорт в JSON";
            btnExport.TabIndex = 3;
            btnExport.Click += btnExport_Click;
            StyleButton(btnExport, Color.FromArgb(215, 230, 244), Accent);

            btnCancel.Bounds = new Rectangle(362, 80, 123, 38);
            btnCancel.Text = "Отмена";
            btnCancel.Enabled = false;
            btnCancel.TabIndex = 4;
            btnCancel.Click += btnCancel_Click;
            StyleButton(btnCancel, Field, Color.FromArgb(135, 62, 70));

            chkSlow.Bounds = new Rectangle(512, 81, 330, 36);
            chkSlow.Text = "Учебная задержка • 50 мс на строку";
            chkSlow.TabIndex = 5;
            operations.Controls.AddRange(new Control[] { lblSource, txtSource, btnChoose, btnLoad, btnExport, btnCancel, chkSlow });

            results.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            results.Bounds = new Rectangle(24, 268, 1092, 343);
            results.BackColor = Surface;
            results.TabIndex = 2;

            lblTrack.Bounds = new Rectangle(18, 17, 63, 24);
            lblTrack.ForeColor = Muted;
            lblTrack.Text = "Трасса";
            cmbTrack.Location = new Point(89, 15);
            cmbTrack.Width = 225;
            cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTrack.FlatStyle = FlatStyle.Flat;
            cmbTrack.BackColor = Field;
            cmbTrack.ForeColor = Ink;
            cmbTrack.AccessibleName = "Фильтр по трассе";
            cmbTrack.DrawMode = DrawMode.OwnerDrawFixed;
            cmbTrack.ItemHeight = 24;
            cmbTrack.DrawItem += cmbTrack_DrawItem;
            cmbTrack.TabIndex = 0;

            btnShowFilter.Bounds = new Rectangle(326, 11, 126, 35);
            btnShowFilter.Text = "Показать";
            btnShowFilter.TabIndex = 1;
            btnShowFilter.Click += btnShowFilter_Click;
            StyleButton(btnShowFilter, Field, Ink);

            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCount.Bounds = new Rectangle(690, 16, 384, 26);
            lblCount.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCount.ForeColor = Muted;
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            lblCount.Text = "Показано: 0. Всего: 0";

            var headerStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(216, 231, 245),
                ForeColor = Ink,
                SelectionBackColor = Color.FromArgb(216, 231, 245),
                SelectionForeColor = Ink,
                Padding = new Padding(9, 0, 9, 0)
            };
            var rowStyle = new DataGridViewCellStyle
            {
                BackColor = Field,
                ForeColor = Ink,
                SelectionBackColor = Color.FromArgb(203, 222, 241),
                SelectionForeColor = Ink,
                Padding = new Padding(9, 0, 9, 0)
            };

            gridResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridResults.Bounds = new Rectangle(18, 56, 1056, 269);
            gridResults.AutoGenerateColumns = false;
            gridResults.AllowUserToAddRows = false;
            gridResults.AllowUserToDeleteRows = false;
            gridResults.AllowUserToResizeRows = false;
            gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridResults.BackgroundColor = Field;
            gridResults.GridColor = Outline;
            gridResults.BorderStyle = BorderStyle.None;
            gridResults.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridResults.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            gridResults.EnableHeadersVisualStyles = false;
            gridResults.ColumnHeadersDefaultCellStyle = headerStyle;
            gridResults.ColumnHeadersHeight = 38;
            gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridResults.DefaultCellStyle = rowStyle;
            gridResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 246, 252);
            gridResults.RowTemplate.Height = 36;
            gridResults.MultiSelect = false;
            gridResults.Name = "gridResults";
            gridResults.AccessibleName = "Результаты заездов";
            gridResults.ReadOnly = true;
            gridResults.RowHeadersVisible = false;
            gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridResults.TabIndex = 2;

            colId.DataPropertyName = "Id";
            colId.FillWeight = 40F;
            colId.HeaderText = "ID";
            colId.DefaultCellStyle.ForeColor = Muted;
            colDriver.DataPropertyName = "Driver";
            colDriver.FillWeight = 113F;
            colDriver.HeaderText = "Пилот";
            colCar.DataPropertyName = "Car";
            colCar.FillWeight = 110F;
            colCar.HeaderText = "Автомобиль";
            colTrack.DataPropertyName = "Track";
            colTrack.FillWeight = 130F;
            colTrack.HeaderText = "Трасса";
            colLapSeconds.DataPropertyName = "LapSeconds";
            colLapSeconds.FillWeight = 82F;
            colLapSeconds.HeaderText = "Время круга, с";
            colLapSeconds.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colLapSeconds.DefaultCellStyle.ForeColor = Accent;
            colLapSeconds.DefaultCellStyle.Font = new Font("Consolas", 11F, FontStyle.Bold);
            colLapSeconds.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            gridResults.Columns.AddRange(new DataGridViewColumn[] { colId, colDriver, colCar, colTrack, colLapSeconds });

            lblEmpty.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblEmpty.Bounds = new Rectangle(28, 102, 1036, 40);
            lblEmpty.BackColor = Field;
            lblEmpty.ForeColor = Muted;
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblEmpty.Text = "Загрузите файл, чтобы увидеть заезды";
            results.Controls.AddRange(new Control[] { lblTrack, cmbTrack, btnShowFilter, lblCount, gridResults, lblEmpty });
            lblEmpty.BringToFront();

            progress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progress.Bounds = new Rectangle(24, 625, 1092, 113);
            progress.BackColor = Surface;
            progress.TabIndex = 3;

            bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bar.Bounds = new Rectangle(18, 16, 1056, 12);
            bar.BackColor = Outline;
            bar.ForeColor = Accent;
            bar.AccessibleName = "Ход операции";

            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Bounds = new Rectangle(18, 43, 822, 24);
            lblStatus.AutoEllipsis = true;
            lblStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblStatus.Text = "Готово.";
            lblTime.Bounds = new Rectangle(18, 76, 550, 24);
            lblTime.ForeColor = Muted;
            lblTime.Text = "Время: —";

            btnPing.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPing.Bounds = new Rectangle(862, 39, 212, 36);
            btnPing.Text = "Проверить отклик";
            btnPing.TabIndex = 0;
            btnPing.Click += btnPing_Click;
            StyleButton(btnPing, Field, Ink);
            lblPing.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPing.Bounds = new Rectangle(862, 79, 212, 21);
            lblPing.TextAlign = ContentAlignment.MiddleCenter;
            lblPing.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPing.ForeColor = Accent;
            lblPing.Text = "Отклик: 0";
            progress.Controls.AddRange(new Control[] { bar, lblStatus, lblTime, btnPing, lblPing });

            Controls.AddRange(new Control[] { header, operations, results, progress });
            ((ISupportInitialize)gridResults).EndInit();
            ((ISupportInitialize)source).EndInit();
            header.ResumeLayout(false);
            operations.ResumeLayout(false);
            operations.PerformLayout();
            results.ResumeLayout(false);
            progress.ResumeLayout(false);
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
