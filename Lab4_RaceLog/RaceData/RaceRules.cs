using System;
using System.Linq;

namespace RaceData
{
    public static class RaceRules
    {
        public const int MinLapSeconds = 30;
        public const int MaxLapSeconds = 600;
        public static readonly string[] Cars = { "Lada Vesta Sport", "Lada Granta", "Lada Niva", "Москвич 3", "ГАЗ Волга", "УАЗ Патриот" };
        public static readonly string[] Tracks = { "Учебный овал", "Городское кольцо", "Спринт" };

        public static void Validate(RaceResult row)
        {
            if (row == null) throw new ArgumentException("Пустая запись.");
            if (row.Id <= 0) throw new ArgumentException($"Некорректный Id = {row.Id}.");
            if (string.IsNullOrWhiteSpace(row.Driver)) throw new ArgumentException("Пустое имя пилота.");
            if (string.IsNullOrWhiteSpace(row.Car) || !Cars.Contains(row.Car)) throw new ArgumentException($"Неизвестный автомобиль: «{row.Car}».");
            if (string.IsNullOrWhiteSpace(row.Track) || !Tracks.Contains(row.Track)) throw new ArgumentException($"Неизвестная трасса: «{row.Track}».");
            if (row.LapSeconds < MinLapSeconds || row.LapSeconds > MaxLapSeconds) throw new ArgumentException($"Некорректное время круга: {row.LapSeconds}.");
        }
    }
}
