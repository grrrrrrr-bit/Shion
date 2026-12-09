using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RaceLog
{
    partial class Form1
    {
        private IContainer components = null;
        private GroupBox grpInput;
        private Label lblDriver;
        private TextBox txtDriver;
        private Label lblCar;
        private ComboBox cmbCar;
        private Label lblTrack;
        private ComboBox cmbTrack;
        private Label lblSeconds;
        private TextBox txtSeconds;
        private GroupBox grpFilter;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblFilterTrack;
        private ComboBox cmbFilterTrack;
        private Button btnSearch;
        private Button btnReset;
        private ListBox lstResults;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClear;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpInput = new GroupBox();
            this.lblDriver = new Label();
            this.txtDriver = new TextBox();
            this.lblCar = new Label();
            this.cmbCar = new ComboBox();
            this.lblTrack = new Label();
            this.cmbTrack = new ComboBox();
            this.lblSeconds = new Label();
            this.txtSeconds = new TextBox();
            this.grpFilter = new GroupBox();
            this.lblSearch = new Label();
            this.txtSearch = new TextBox();
            this.lblFilterTrack = new Label();
            this.cmbFilterTrack = new ComboBox();
            this.btnSearch = new Button();
            this.btnReset = new Button();
            this.lstResults = new ListBox();
            this.btnAdd = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.lblStatus = new Label();

            this.grpInput.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.SuspendLayout();

            this.grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpInput.Controls.AddRange(new Control[] { lblDriver, txtDriver, lblCar, cmbCar, lblTrack, cmbTrack, lblSeconds, txtSeconds });
            this.grpInput.Location = new Point(16, 12);
            this.grpInput.Size = new Size(1168, 86);
            this.grpInput.Text = "Новый заезд";
            this.grpInput.ForeColor = Color.FromArgb(22, 99, 95);

            this.lblDriver.AutoSize = true;
            this.lblDriver.Location = new Point(14, 38);
            this.lblDriver.Text = "Пилот:";
            this.txtDriver.Location = new Point(80, 34);
            this.txtDriver.Size = new Size(210, 29);

            this.lblCar.AutoSize = true;
            this.lblCar.Location = new Point(306, 38);
            this.lblCar.Text = "Автомобиль:";
            this.cmbCar.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCar.Location = new Point(418, 34);
            this.cmbCar.Size = new Size(205, 29);

            this.lblTrack.AutoSize = true;
            this.lblTrack.Location = new Point(638, 38);
            this.lblTrack.Text = "Трасса:";
            this.cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTrack.Location = new Point(710, 34);
            this.cmbTrack.Size = new Size(215, 29);

            this.lblSeconds.AutoSize = true;
            this.lblSeconds.Location = new Point(940, 38);
            this.lblSeconds.Text = "Время, с:";
            this.txtSeconds.Location = new Point(1028, 34);
            this.txtSeconds.Size = new Size(120, 29);

            this.grpFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpFilter.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblFilterTrack, cmbFilterTrack, btnSearch, btnReset });
            this.grpFilter.Location = new Point(16, 106);
            this.grpFilter.Size = new Size(1168, 84);
            this.grpFilter.Text = "Поиск и фильтрация";
            this.grpFilter.ForeColor = Color.FromArgb(22, 99, 95);

            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new Point(14, 36);
            this.lblSearch.Text = "Поиск:";
            this.txtSearch.Location = new Point(84, 32);
            this.txtSearch.Size = new Size(260, 29);

            this.lblFilterTrack.AutoSize = true;
            this.lblFilterTrack.Location = new Point(362, 36);
            this.lblFilterTrack.Text = "Трасса:";
            this.cmbFilterTrack.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFilterTrack.Location = new Point(434, 32);
            this.cmbFilterTrack.Size = new Size(235, 29);

            this.btnSearch.Location = new Point(688, 28);
            this.btnSearch.Size = new Size(145, 38);
            this.btnSearch.Text = "Найти";
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);

            this.btnReset.Location = new Point(845, 28);
            this.btnReset.Size = new Size(165, 38);
            this.btnReset.Text = "Сбросить";
            this.btnReset.Click += new EventHandler(this.btnReset_Click);

            this.lstResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lstResults.Font = new Font("Segoe UI", 13.5F, FontStyle.Regular);
            this.lstResults.HorizontalScrollbar = true;
            this.lstResults.ItemHeight = 32;
            this.lstResults.Location = new Point(16, 200);
            this.lstResults.Size = new Size(1168, 360);

            this.btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnAdd.Location = new Point(16, 574);
            this.btnAdd.Size = new Size(185, 40);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.BackColor = Color.FromArgb(171, 224, 217);
            this.btnAdd.ForeColor = Color.FromArgb(19, 61, 58);
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnDelete.Location = new Point(214, 574);
            this.btnDelete.Size = new Size(185, 40);
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            this.btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnClear.Location = new Point(412, 574);
            this.btnClear.Size = new Size(205, 40);
            this.btnClear.Text = "Очистить поля";
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            this.lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblStatus.Location = new Point(16, 628);
            this.lblStatus.Size = new Size(1168, 26);
            this.lblStatus.Text = "Показано: 0. Всего: 0";
            this.lblStatus.ForeColor = Color.FromArgb(22, 99, 95);

            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1200, 668);
            this.BackColor = Color.FromArgb(241, 249, 248);
            this.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            this.Controls.AddRange(new Control[] { grpInput, grpFilter, lstResults, btnAdd, btnDelete, btnClear, lblStatus });
            this.MinimumSize = new Size(1216, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "RaceLog — Базовый журнал заездов (ЛР №1)";

            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
