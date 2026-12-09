using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RaceLog
{
    partial class Form1
    {
        private static readonly Color Canvas = Color.FromArgb(239, 244, 249);
        private static readonly Color Surface = Color.FromArgb(250, 252, 254);
        private static readonly Color Field = Color.FromArgb(228, 237, 246);
        private static readonly Color Line = Color.FromArgb(161, 181, 202);
        private static readonly Color Ink = Color.FromArgb(32, 54, 75);
        private static readonly Color Muted = Color.FromArgb(74, 98, 121);
        private static readonly Color Aqua = Color.FromArgb(54, 92, 130);
        private static readonly Color AquaHover = Color.FromArgb(66, 104, 141);
        private static readonly Color AquaDown = Color.FromArgb(43, 76, 110);
        private static readonly Color Selection = Color.FromArgb(206, 225, 242);
        private static readonly Color Rose = Color.FromArgb(135, 62, 70);

        private IContainer components;
        private Panel pnlTitleAccent;
        private Label lblTitle;
        private Panel grpInput;
        private Label lblInputTitle;
        private Label lblDriver;
        private TextBox txtDriver;
        private Label lblCar;
        private ComboBox cmbCar;
        private Label lblTrack;
        private ComboBox cmbTrack;
        private Label lblSeconds;
        private TextBox txtSeconds;
        private Button btnAdd;
        private Panel grpFilter;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblTrackFilter;
        private ComboBox cmbTrackFilter;
        private Button btnFilter;
        private Button btnResetFilter;
        private Label lblResults;
        private DataGridView gridResults;
        private Panel pnlActions;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnReload;
        private Button btnSaveJson;
        private Button btnLoadJson;
        private Button btnSaveXml;
        private Button btnLoadXml;
        private Panel pnlStatus;
        private Label lblStatus;
        private Label lblStorage;
        private BindingSource source;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDriver;
        private DataGridViewTextBoxColumn colCar;
        private DataGridViewTextBoxColumn colTrack;
        private DataGridViewTextBoxColumn colLapSeconds;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();
            this.pnlTitleAccent = new Panel();
            this.lblTitle = new Label();
            this.grpInput = new Panel();
            this.lblInputTitle = new Label();
            this.lblDriver = new Label();
            this.txtDriver = new TextBox();
            this.lblCar = new Label();
            this.cmbCar = new ComboBox();
            this.lblTrack = new Label();
            this.cmbTrack = new ComboBox();
            this.lblSeconds = new Label();
            this.txtSeconds = new TextBox();
            this.btnAdd = new Button();
            this.grpFilter = new Panel();
            this.lblSearch = new Label();
            this.txtSearch = new TextBox();
            this.lblTrackFilter = new Label();
            this.cmbTrackFilter = new ComboBox();
            this.btnFilter = new Button();
            this.btnResetFilter = new Button();
            this.lblResults = new Label();
            this.gridResults = new DataGridView();
            this.pnlActions = new Panel();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.btnReload = new Button();
            this.btnSaveJson = new Button();
            this.btnLoadJson = new Button();
            this.btnSaveXml = new Button();
            this.btnLoadXml = new Button();
            this.pnlStatus = new Panel();
            this.lblStatus = new Label();
            this.lblStorage = new Label();
            this.source = new BindingSource(this.components);
            this.colId = new DataGridViewTextBoxColumn();
            this.colDriver = new DataGridViewTextBoxColumn();
            this.colCar = new DataGridViewTextBoxColumn();
            this.colTrack = new DataGridViewTextBoxColumn();
            this.colLapSeconds = new DataGridViewTextBoxColumn();
            ((ISupportInitialize)this.gridResults).BeginInit();
            ((ISupportInitialize)this.source).BeginInit();
            this.SuspendLayout();
            this.pnlTitleAccent.SuspendLayout();
            this.grpInput.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.pnlStatus.SuspendLayout();

            this.Font = new Font("Segoe UI", 11F);
            this.BackColor = Canvas;
            this.ForeColor = Ink;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.ClientSize = new Size(1120, 750);
            this.MinimumSize = new Size(1085, 678);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "RaceLog · Лабораторная работа 2";
            this.AcceptButton = this.btnAdd;

            // pnlTitleAccent
            this.pnlTitleAccent.Name = "pnlTitleAccent";
            this.pnlTitleAccent.Location = new Point(24, 26);
            this.pnlTitleAccent.Size = new Size(4, 36);
            this.pnlTitleAccent.BackColor = Aqua;
            this.pnlTitleAccent.TabStop = false;
            this.Controls.Add(this.pnlTitleAccent);

            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(40, 17);
            this.lblTitle.Size = new Size(1000, 52);
            this.lblTitle.BackColor = Color.Transparent;
            this.lblTitle.ForeColor = Ink;
            this.lblTitle.Text = "База результатов заездов";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(this.lblTitle);

            // grpInput
            this.grpInput.Name = "grpInput";
            this.grpInput.Location = new Point(24, 80);
            this.grpInput.Size = new Size(1072, 111);
            this.grpInput.BackColor = Surface;
            this.grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpInput.TabIndex = 0;
            this.Controls.Add(this.grpInput);

            // lblInputTitle
            this.lblInputTitle.Name = "lblInputTitle";
            this.lblInputTitle.Location = new Point(16, 8);
            this.lblInputTitle.Size = new Size(425, 28);
            this.lblInputTitle.BackColor = Color.Transparent;
            this.lblInputTitle.ForeColor = Ink;
            this.lblInputTitle.Text = "Данные заезда";
            this.lblInputTitle.TextAlign = ContentAlignment.MiddleLeft;
            this.lblInputTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.grpInput.Controls.Add(this.lblInputTitle);

            // lblDriver
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Location = new Point(16, 40);
            this.lblDriver.Size = new Size(215, 22);
            this.lblDriver.BackColor = Color.Transparent;
            this.lblDriver.ForeColor = Muted;
            this.lblDriver.Text = "Пилот";
            this.lblDriver.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDriver.Font = new Font("Segoe UI", 9.5F);
            this.grpInput.Controls.Add(this.lblDriver);

            // txtDriver
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Location = new Point(16, 65);
            this.txtDriver.Size = new Size(215, 27);
            this.txtDriver.AccessibleName = "Пилот";
            this.txtDriver.BackColor = Field;
            this.txtDriver.ForeColor = Ink;
            this.txtDriver.TabIndex = 0;
            this.txtDriver.BorderStyle = BorderStyle.FixedSingle;
            this.grpInput.Controls.Add(this.txtDriver);

            // lblCar
            this.lblCar.Name = "lblCar";
            this.lblCar.Location = new Point(247, 38);
            this.lblCar.Size = new Size(243, 22);
            this.lblCar.BackColor = Color.Transparent;
            this.lblCar.ForeColor = Muted;
            this.lblCar.Text = "Автомобиль";
            this.lblCar.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCar.Font = new Font("Segoe UI", 9.5F);
            this.grpInput.Controls.Add(this.lblCar);

            // cmbCar
            this.cmbCar.Name = "cmbCar";
            this.cmbCar.Location = new Point(247, 63);
            this.cmbCar.Size = new Size(243, 29);
            this.cmbCar.AccessibleName = "Автомобиль";
            this.cmbCar.BackColor = Field;
            this.cmbCar.ForeColor = Ink;
            this.cmbCar.TabIndex = 1;
            this.cmbCar.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCar.FlatStyle = FlatStyle.Flat;
            this.cmbCar.DropDownHeight = 240;
            this.grpInput.Controls.Add(this.cmbCar);

            // lblTrack
            this.lblTrack.Name = "lblTrack";
            this.lblTrack.Location = new Point(506, 38);
            this.lblTrack.Size = new Size(250, 22);
            this.lblTrack.BackColor = Color.Transparent;
            this.lblTrack.ForeColor = Muted;
            this.lblTrack.Text = "Трасса";
            this.lblTrack.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTrack.Font = new Font("Segoe UI", 9.5F);
            this.grpInput.Controls.Add(this.lblTrack);

            // cmbTrack
            this.cmbTrack.Name = "cmbTrack";
            this.cmbTrack.Location = new Point(506, 63);
            this.cmbTrack.Size = new Size(250, 29);
            this.cmbTrack.AccessibleName = "Трасса";
            this.cmbTrack.BackColor = Field;
            this.cmbTrack.ForeColor = Ink;
            this.cmbTrack.TabIndex = 2;
            this.cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTrack.FlatStyle = FlatStyle.Flat;
            this.cmbTrack.DropDownHeight = 240;
            this.grpInput.Controls.Add(this.cmbTrack);

            // lblSeconds
            this.lblSeconds.Name = "lblSeconds";
            this.lblSeconds.Location = new Point(772, 40);
            this.lblSeconds.Size = new Size(116, 22);
            this.lblSeconds.BackColor = Color.Transparent;
            this.lblSeconds.ForeColor = Muted;
            this.lblSeconds.Text = "Время круга, с";
            this.lblSeconds.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSeconds.Font = new Font("Segoe UI", 9.5F);
            this.grpInput.Controls.Add(this.lblSeconds);

            // txtSeconds
            this.txtSeconds.Name = "txtSeconds";
            this.txtSeconds.Location = new Point(772, 65);
            this.txtSeconds.Size = new Size(116, 27);
            this.txtSeconds.AccessibleName = "Время круга, с";
            this.txtSeconds.BackColor = Field;
            this.txtSeconds.ForeColor = Ink;
            this.txtSeconds.TabIndex = 3;
            this.txtSeconds.BorderStyle = BorderStyle.FixedSingle;
            this.grpInput.Controls.Add(this.txtSeconds);

            // btnAdd
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Location = new Point(904, 59);
            this.btnAdd.Size = new Size(132, 34);
            this.btnAdd.BackColor = Aqua;
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderColor = Aqua;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseOverBackColor = AquaHover;
            this.btnAdd.FlatAppearance.MouseDownBackColor = AquaDown;
            this.btnAdd.ForeColor = Canvas;
            this.btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.TabIndex = 4;
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += this.btnAdd_Click;
            this.grpInput.Controls.Add(this.btnAdd);

            // grpFilter
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Location = new Point(24, 204);
            this.grpFilter.Size = new Size(1072, 81);
            this.grpFilter.BackColor = Surface;
            this.grpFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpFilter.TabIndex = 1;
            this.Controls.Add(this.grpFilter);

            // lblSearch
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Location = new Point(16, 12);
            this.lblSearch.Size = new Size(342, 22);
            this.lblSearch.BackColor = Color.Transparent;
            this.lblSearch.ForeColor = Muted;
            this.lblSearch.Text = "Поиск по пилоту";
            this.lblSearch.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSearch.Font = new Font("Segoe UI", 9.5F);
            this.grpFilter.Controls.Add(this.lblSearch);

            // txtSearch
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Location = new Point(16, 37);
            this.txtSearch.Size = new Size(342, 27);
            this.txtSearch.AccessibleName = "Поиск по пилоту";
            this.txtSearch.BackColor = Field;
            this.txtSearch.ForeColor = Ink;
            this.txtSearch.TabIndex = 0;
            this.txtSearch.BorderStyle = BorderStyle.FixedSingle;
            this.grpFilter.Controls.Add(this.txtSearch);

            // lblTrackFilter
            this.lblTrackFilter.Name = "lblTrackFilter";
            this.lblTrackFilter.Location = new Point(374, 10);
            this.lblTrackFilter.Size = new Size(284, 22);
            this.lblTrackFilter.BackColor = Color.Transparent;
            this.lblTrackFilter.ForeColor = Muted;
            this.lblTrackFilter.Text = "Фильтр по трассе";
            this.lblTrackFilter.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTrackFilter.Font = new Font("Segoe UI", 9.5F);
            this.grpFilter.Controls.Add(this.lblTrackFilter);

            // cmbTrackFilter
            this.cmbTrackFilter.Name = "cmbTrackFilter";
            this.cmbTrackFilter.Location = new Point(374, 35);
            this.cmbTrackFilter.Size = new Size(284, 29);
            this.cmbTrackFilter.AccessibleName = "Фильтр по трассе";
            this.cmbTrackFilter.BackColor = Field;
            this.cmbTrackFilter.ForeColor = Ink;
            this.cmbTrackFilter.TabIndex = 1;
            this.cmbTrackFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTrackFilter.FlatStyle = FlatStyle.Flat;
            this.cmbTrackFilter.DropDownHeight = 240;
            this.grpFilter.Controls.Add(this.cmbTrackFilter);

            // btnFilter
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Location = new Point(674, 32);
            this.btnFilter.Size = new Size(118, 34);
            this.btnFilter.BackColor = Field;
            this.btnFilter.FlatStyle = FlatStyle.Flat;
            this.btnFilter.FlatAppearance.BorderColor = Line;
            this.btnFilter.FlatAppearance.BorderSize = 1;
            this.btnFilter.FlatAppearance.MouseOverBackColor = Selection;
            this.btnFilter.FlatAppearance.MouseDownBackColor = Surface;
            this.btnFilter.ForeColor = Ink;
            this.btnFilter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnFilter.Text = "Найти";
            this.btnFilter.TabIndex = 2;
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += this.btnFilter_Click;
            this.grpFilter.Controls.Add(this.btnFilter);

            // btnResetFilter
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Location = new Point(804, 32);
            this.btnResetFilter.Size = new Size(118, 34);
            this.btnResetFilter.BackColor = Field;
            this.btnResetFilter.FlatStyle = FlatStyle.Flat;
            this.btnResetFilter.FlatAppearance.BorderColor = Line;
            this.btnResetFilter.FlatAppearance.BorderSize = 1;
            this.btnResetFilter.FlatAppearance.MouseOverBackColor = Selection;
            this.btnResetFilter.FlatAppearance.MouseDownBackColor = Surface;
            this.btnResetFilter.ForeColor = Ink;
            this.btnResetFilter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnResetFilter.Text = "Сбросить";
            this.btnResetFilter.TabIndex = 3;
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += this.btnResetFilter_Click;
            this.grpFilter.Controls.Add(this.btnResetFilter);

            // lblResults
            this.lblResults.Name = "lblResults";
            this.lblResults.Location = new Point(24, 295);
            this.lblResults.Size = new Size(250, 31);
            this.lblResults.BackColor = Color.Transparent;
            this.lblResults.ForeColor = Ink;
            this.lblResults.Text = "Результаты";
            this.lblResults.TextAlign = ContentAlignment.MiddleLeft;
            this.lblResults.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.Controls.Add(this.lblResults);

            // gridResults
            this.gridResults.Name = "gridResults";
            this.gridResults.Location = new Point(24, 332);
            this.gridResults.Size = new Size(1072, 244);
            this.gridResults.AccessibleName = "Результаты заездов";
            this.gridResults.AllowUserToAddRows = false;
            this.gridResults.AllowUserToDeleteRows = false;
            this.gridResults.AllowUserToResizeRows = false;
            this.gridResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.gridResults.AutoGenerateColumns = false;
            this.gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridResults.BackgroundColor = Surface;
            this.gridResults.BorderStyle = BorderStyle.None;
            this.gridResults.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridResults.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.gridResults.ColumnHeadersHeight = 36;
            this.gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridResults.EnableHeadersVisualStyles = false;
            this.gridResults.GridColor = Line;
            this.gridResults.MultiSelect = false;
            this.gridResults.ReadOnly = true;
            this.gridResults.RowHeadersVisible = false;
            this.gridResults.RowTemplate.Height = 34;
            this.gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridResults.StandardTab = true;
            this.gridResults.TabIndex = 2;
            this.gridResults.SelectionChanged += this.gridResults_SelectionChanged;
            this.Controls.Add(this.gridResults);

            // pnlActions
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Location = new Point(24, 588);
            this.pnlActions.Size = new Size(1072, 84);
            this.pnlActions.BackColor = Canvas;
            this.pnlActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlActions.TabIndex = 3;
            this.Controls.Add(this.pnlActions);

            // btnUpdate
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Location = new Point(0, 0);
            this.btnUpdate.Size = new Size(168, 36);
            this.btnUpdate.BackColor = Field;
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.FlatAppearance.BorderColor = Line;
            this.btnUpdate.FlatAppearance.BorderSize = 1;
            this.btnUpdate.FlatAppearance.MouseOverBackColor = Selection;
            this.btnUpdate.FlatAppearance.MouseDownBackColor = Surface;
            this.btnUpdate.ForeColor = Ink;
            this.btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnUpdate.Text = "Сохранить правку";
            this.btnUpdate.TabIndex = 0;
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += this.btnUpdate_Click;
            this.pnlActions.Controls.Add(this.btnUpdate);

            // btnDelete
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Location = new Point(180, 0);
            this.btnDelete.Size = new Size(178, 36);
            this.btnDelete.BackColor = Field;
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderColor = Line;
            this.btnDelete.FlatAppearance.BorderSize = 1;
            this.btnDelete.FlatAppearance.MouseOverBackColor = Selection;
            this.btnDelete.FlatAppearance.MouseDownBackColor = Surface;
            this.btnDelete.ForeColor = Rose;
            this.btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnDelete.Text = "Удалить выбранную";
            this.btnDelete.TabIndex = 1;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += this.btnDelete_Click;
            this.pnlActions.Controls.Add(this.btnDelete);

            // btnClear
            this.btnClear.Name = "btnClear";
            this.btnClear.Location = new Point(370, 0);
            this.btnClear.Size = new Size(146, 36);
            this.btnClear.BackColor = Field;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderColor = Line;
            this.btnClear.FlatAppearance.BorderSize = 1;
            this.btnClear.FlatAppearance.MouseOverBackColor = Selection;
            this.btnClear.FlatAppearance.MouseDownBackColor = Surface;
            this.btnClear.ForeColor = Ink;
            this.btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnClear.Text = "Очистить поля";
            this.btnClear.TabIndex = 2;
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += this.btnClear_Click;
            this.pnlActions.Controls.Add(this.btnClear);

            // btnReload
            this.btnReload.Name = "btnReload";
            this.btnReload.Location = new Point(528, 0);
            this.btnReload.Size = new Size(162, 36);
            this.btnReload.BackColor = Field;
            this.btnReload.FlatStyle = FlatStyle.Flat;
            this.btnReload.FlatAppearance.BorderColor = Line;
            this.btnReload.FlatAppearance.BorderSize = 1;
            this.btnReload.FlatAppearance.MouseOverBackColor = Selection;
            this.btnReload.FlatAppearance.MouseDownBackColor = Surface;
            this.btnReload.ForeColor = Ink;
            this.btnReload.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnReload.Text = "Обновить из базы";
            this.btnReload.TabIndex = 3;
            this.btnReload.UseVisualStyleBackColor = false;
            this.btnReload.Click += this.btnReload_Click;
            this.pnlActions.Controls.Add(this.btnReload);

            // btnSaveJson
            this.btnSaveJson.Name = "btnSaveJson";
            this.btnSaveJson.Location = new Point(0, 45);
            this.btnSaveJson.Size = new Size(147, 36);
            this.btnSaveJson.BackColor = Field;
            this.btnSaveJson.FlatStyle = FlatStyle.Flat;
            this.btnSaveJson.FlatAppearance.BorderColor = Line;
            this.btnSaveJson.FlatAppearance.BorderSize = 1;
            this.btnSaveJson.FlatAppearance.MouseOverBackColor = Selection;
            this.btnSaveJson.FlatAppearance.MouseDownBackColor = Surface;
            this.btnSaveJson.ForeColor = Ink;
            this.btnSaveJson.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSaveJson.Text = "Сохранить JSON";
            this.btnSaveJson.TabIndex = 4;
            this.btnSaveJson.UseVisualStyleBackColor = false;
            this.btnSaveJson.Click += this.btnSaveJson_Click;
            this.pnlActions.Controls.Add(this.btnSaveJson);

            // btnLoadJson
            this.btnLoadJson.Name = "btnLoadJson";
            this.btnLoadJson.Location = new Point(159, 45);
            this.btnLoadJson.Size = new Size(147, 36);
            this.btnLoadJson.BackColor = Field;
            this.btnLoadJson.FlatStyle = FlatStyle.Flat;
            this.btnLoadJson.FlatAppearance.BorderColor = Line;
            this.btnLoadJson.FlatAppearance.BorderSize = 1;
            this.btnLoadJson.FlatAppearance.MouseOverBackColor = Selection;
            this.btnLoadJson.FlatAppearance.MouseDownBackColor = Surface;
            this.btnLoadJson.ForeColor = Ink;
            this.btnLoadJson.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLoadJson.Text = "Загрузить JSON";
            this.btnLoadJson.TabIndex = 5;
            this.btnLoadJson.UseVisualStyleBackColor = false;
            this.btnLoadJson.Click += this.btnLoadJson_Click;
            this.pnlActions.Controls.Add(this.btnLoadJson);

            // btnSaveXml
            this.btnSaveXml.Name = "btnSaveXml";
            this.btnSaveXml.Location = new Point(318, 45);
            this.btnSaveXml.Size = new Size(147, 36);
            this.btnSaveXml.BackColor = Field;
            this.btnSaveXml.FlatStyle = FlatStyle.Flat;
            this.btnSaveXml.FlatAppearance.BorderColor = Line;
            this.btnSaveXml.FlatAppearance.BorderSize = 1;
            this.btnSaveXml.FlatAppearance.MouseOverBackColor = Selection;
            this.btnSaveXml.FlatAppearance.MouseDownBackColor = Surface;
            this.btnSaveXml.ForeColor = Ink;
            this.btnSaveXml.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSaveXml.Text = "Сохранить XML";
            this.btnSaveXml.TabIndex = 6;
            this.btnSaveXml.UseVisualStyleBackColor = false;
            this.btnSaveXml.Click += this.btnSaveXml_Click;
            this.pnlActions.Controls.Add(this.btnSaveXml);

            // btnLoadXml
            this.btnLoadXml.Name = "btnLoadXml";
            this.btnLoadXml.Location = new Point(477, 45);
            this.btnLoadXml.Size = new Size(147, 36);
            this.btnLoadXml.BackColor = Field;
            this.btnLoadXml.FlatStyle = FlatStyle.Flat;
            this.btnLoadXml.FlatAppearance.BorderColor = Line;
            this.btnLoadXml.FlatAppearance.BorderSize = 1;
            this.btnLoadXml.FlatAppearance.MouseOverBackColor = Selection;
            this.btnLoadXml.FlatAppearance.MouseDownBackColor = Surface;
            this.btnLoadXml.ForeColor = Ink;
            this.btnLoadXml.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLoadXml.Text = "Загрузить XML";
            this.btnLoadXml.TabIndex = 7;
            this.btnLoadXml.UseVisualStyleBackColor = false;
            this.btnLoadXml.Click += this.btnLoadXml_Click;
            this.pnlActions.Controls.Add(this.btnLoadXml);

            // pnlStatus
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Location = new Point(24, 686);
            this.pnlStatus.Size = new Size(1072, 49);
            this.pnlStatus.BackColor = Surface;
            this.pnlStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlStatus.TabStop = false;
            this.Controls.Add(this.pnlStatus);

            // lblStatus
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Location = new Point(12, 3);
            this.lblStatus.Size = new Size(1048, 23);
            this.lblStatus.BackColor = Color.Transparent;
            this.lblStatus.ForeColor = Aqua;
            this.lblStatus.Text = "Показано 0 из 0";
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.pnlStatus.Controls.Add(this.lblStatus);

            // lblStorage
            this.lblStorage.Name = "lblStorage";
            this.lblStorage.Location = new Point(12, 25);
            this.lblStorage.Size = new Size(1048, 22);
            this.lblStorage.BackColor = Color.Transparent;
            this.lblStorage.ForeColor = Muted;
            this.lblStorage.Text = "Хранилище";
            this.lblStorage.TextAlign = ContentAlignment.MiddleLeft;
            this.lblStorage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblStorage.Font = new Font("Segoe UI", 9F);
            this.lblStorage.AutoEllipsis = true;
            this.pnlStatus.Controls.Add(this.lblStorage);

            // Стили таблицы и привязка столбцов
            var header = new DataGridViewCellStyle();
            header.BackColor = Field;
            header.ForeColor = Ink;
            header.SelectionBackColor = Field;
            header.SelectionForeColor = Ink;
            header.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            header.Padding = new Padding(12, 0, 0, 0);
            this.gridResults.ColumnHeadersDefaultCellStyle = header;
            var cell = new DataGridViewCellStyle();
            cell.BackColor = Surface;
            cell.ForeColor = Ink;
            cell.SelectionBackColor = Selection;
            cell.SelectionForeColor = Ink;
            cell.Padding = new Padding(12, 0, 0, 0);
            this.gridResults.DefaultCellStyle = cell;
            this.gridResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(237, 244, 250);
            this.colId.DataPropertyName = "Id";
            this.colId.FillWeight = 52F;
            this.colId.HeaderText = "ID";
            this.colId.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colDriver.DataPropertyName = "Driver";
            this.colDriver.FillWeight = 134F;
            this.colDriver.HeaderText = "Пилот";
            this.colDriver.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colCar.DataPropertyName = "Car";
            this.colCar.FillWeight = 148F;
            this.colCar.HeaderText = "Автомобиль";
            this.colCar.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colTrack.DataPropertyName = "Track";
            this.colTrack.FillWeight = 151F;
            this.colTrack.HeaderText = "Трасса";
            this.colTrack.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colLapSeconds.DataPropertyName = "LapSeconds";
            this.colLapSeconds.FillWeight = 77F;
            this.colLapSeconds.HeaderText = "Время, с";
            this.colLapSeconds.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colLapSeconds.DefaultCellStyle.ForeColor = Aqua;
            this.gridResults.Columns.AddRange(new DataGridViewColumn[] { this.colId, this.colDriver, this.colCar, this.colTrack, this.colLapSeconds });
            ((ISupportInitialize)this.gridResults).EndInit();
            ((ISupportInitialize)this.source).EndInit();

            this.pnlTitleAccent.ResumeLayout(false);
            this.pnlTitleAccent.PerformLayout();
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            this.pnlActions.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
