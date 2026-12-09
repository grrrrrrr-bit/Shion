namespace RaceData
{
    public sealed class WorkProgress
    {
        public string Stage { get; set; } = "";
        public int Done { get; set; }
        public int Total { get; set; }
        public int Percent => Total <= 0 ? 0 : (int)System.Math.Min(100, System.Math.Max(0, 100L * Done / Total));
    }
}
