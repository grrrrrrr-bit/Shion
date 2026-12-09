using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace RaceLog
{
    public partial class Form1 : Form
    {
        private readonly List<string> entries = new List<string>();
        private List<int> visibleIndices = new List<int>();
        private readonly string[] cars =
        {
            "Toyota GR Supra", "Nissan Z", "Honda Civic Type R", "Mazda RX-8",
            "Subaru WRX STI", "Mitsubishi Lancer Evo IX", "Hyundai i30 N",
            "Renault Mégane RS", "BMW M3 E46", "Ford Mustang GT"
        };
        private readonly string[] tracks =
        {
            "Озёрное кольцо", "Речной спринт", "Лесная петля", "Каменистый перевал",
            "Сосновый овал", "Прибрежная трасса", "Старый аэродром", "Речной порт",
            "Долинное кольцо", "Горный серпантин"
        };

        public Form1()
        {
            InitializeComponent();

            cmbCar.Items.AddRange(cars);
            cmbCar.SelectedIndex = 0;

            cmbTrack.Items.AddRange(tracks);
            cmbTrack.SelectedIndex = 0;

            cmbFilterTrack.Items.Add("Все трассы");
            cmbFilterTrack.Items.AddRange(tracks);
            cmbFilterTrack.SelectedIndex = 0;

            RefreshList();
        }

        private void RefreshList()
        {
            string search = (txtSearch.Text ?? "").Trim();
            string track = cmbFilterTrack.SelectedItem?.ToString() ?? "Все трассы";

            visibleIndices = Enumerable.Range(0, entries.Count)
                .Where(index => entries[index].IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                    && (track == "Все трассы" || GetTrack(entries[index]) == track))
                .ToList();
            List<string> visible = visibleIndices.Select(index => entries[index]).ToList();
            lstResults.DataSource = null;
            lstResults.DataSource = visible;
            lstResults.ClearSelected();

            lblStatus.Text = $"Показано: {visible.Count}. Всего: {entries.Count}";
        }

        private static string GetTrack(string entry)
        {
            int timeSeparator = entry.LastIndexOf(" | ", StringComparison.Ordinal);
            int trackSeparator = entry.LastIndexOf(" | ", timeSeparator - 1, StringComparison.Ordinal);
            return entry.Substring(trackSeparator + 3, timeSeparator - trackSeparator - 3);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string driver = (txtDriver.Text ?? "").Trim();
            if (string.IsNullOrEmpty(driver))
            {
                MessageBox.Show(this, "Введите имя пилота.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCar.SelectedItem == null || cmbTrack.SelectedItem == null)
            {
                MessageBox.Show(this, "Выберите автомобиль и трассу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse((txtSeconds.Text ?? "").Trim(), out int sec) || sec < 30 || sec > 600)
            {
                MessageBox.Show(this, "Время круга должно быть целым числом от 30 до 600 с.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string line = $"{driver} | {cmbCar.SelectedItem} | {cmbTrack.SelectedItem} | {sec} с";
            entries.Add(line);
            txtDriver.Clear();
            txtSeconds.Clear();
            cmbCar.SelectedIndex = 0;
            cmbTrack.SelectedIndex = 0;
            RefreshList();
            lblStatus.Text = $"Добавлена запись. Показано: {lstResults.Items.Count}. Всего: {entries.Count}";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int selected = lstResults.SelectedIndex;
            if (selected < 0)
            {
                MessageBox.Show(this, "Выберите строку в списке для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            entries.RemoveAt(visibleIndices[selected]);
            RefreshList();
            lblStatus.Text = $"Запись удалена. Показано: {lstResults.Items.Count}. Всего: {entries.Count}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDriver.Clear();
            txtSeconds.Clear();
            cmbCar.SelectedIndex = 0;
            cmbTrack.SelectedIndex = 0;
            lstResults.ClearSelected();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilterTrack.SelectedIndex = 0;
            RefreshList();
        }
    }
}
