using System;
using System.Collections.Generic;
using System.Linq;

namespace RaceLog
{
    public static class RaceRules
    {
        public const int MinLapSeconds = 30;
        public const int MaxLapSeconds = 600;

        public static readonly string[] Cars =
        {
            "Toyota GR Supra", "Nissan Z", "Honda Civic Type R", "Mazda RX-8",
            "Subaru WRX STI", "Mitsubishi Lancer Evo IX", "Hyundai i30 N",
            "Renault Mégane RS", "BMW M3 E46", "Ford Mustang GT"
        };
        public static readonly string[] Tracks =
        {
            "Озёрное кольцо", "Речной спринт", "Лесная петля", "Каменистый перевал",
            "Сосновый овал", "Прибрежная трасса", "Старый аэродром", "Речной порт",
            "Долинное кольцо", "Горный серпантин"
        };

        private static readonly string[] LegacyCars =
        {
            "Mazda MX-5 Cup", "Toyota GR86", "Subaru BRZ", "BMW M2 CS Racing", "Porsche 718 Cayman GT4", "Alpine A110 Cup",
            "Lada Vesta Sport", "Lada Granta", "Lada Niva", "Москвич 3", "ГАЗ Волга", "УАЗ Патриот"
        };
        private static readonly string[] LegacyTracks =
        {
            "Moscow Raceway", "Игора Драйв", "Казань Ринг", "Нижегородское кольцо",
            "Учебный овал", "Городское кольцо", "Спринт"
        };

        public static void ValidateNew(RaceResult row) => Validate(row, false);

        public static void Validate(RaceResult row) => Validate(row, true);

        private static void Validate(RaceResult row, bool allowLegacyCatalog)
        {
            if (row == null) throw new ArgumentException("Запись заезда не может быть пустой.");
            if (string.IsNullOrWhiteSpace(row.Driver)) throw new ArgumentException("Укажите имя пилота.");
            if (!Cars.Contains(row.Car) && !(allowLegacyCatalog && LegacyCars.Contains(row.Car)))
                throw new ArgumentException($"Неизвестный автомобиль: «{row.Car}».");
            if (!Tracks.Contains(row.Track) && !(allowLegacyCatalog && LegacyTracks.Contains(row.Track)))
                throw new ArgumentException($"Неизвестная трасса: «{row.Track}».");
            if (row.LapSeconds < MinLapSeconds || row.LapSeconds > MaxLapSeconds)
                throw new ArgumentException($"Время круга должно быть от {MinLapSeconds} до {MaxLapSeconds} с.");
        }

        public static void ValidateImport(List<RaceResult> rows)
        {
            if (rows == null) throw new ArgumentException("Файл копии не содержит списка записей.");
            var seenIds = new HashSet<long>();
            foreach (RaceResult row in rows)
            {
                Validate(row);
                if (row.Id <= 0) throw new ArgumentException($"Некорректный Id = {row.Id}.");
                if (!seenIds.Add(row.Id)) throw new ArgumentException($"Повторяющийся Id = {row.Id}.");
            }
        }
    }
}

