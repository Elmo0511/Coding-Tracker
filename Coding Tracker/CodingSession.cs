namespace Coding_Tracker
{
    public class CodingSession
    {
        public int? Id { get; set; }
        public DateOnly Date { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration => EndTime - StartTime;

        public CodingSession()
        {
            Id = null;
            Date = DateOnly.FromDateTime(DateTime.Now);
            StartTime = DateTime.Now;
            EndTime = DateTime.Now;
        }
        public CodingSession(int? id, DateOnly date, DateTime startTime, DateTime endTime)
        {
            Id = id;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
        }
        public override string ToString()
        {
            return $"[{Id}] {Date}: {StartTime:yyyy-MM-dd HH:mm} - {EndTime:yyyy-MM-dd HH:mm} ({Duration.TotalMinutes} min)";
        }
    }
}
