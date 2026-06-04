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
            Id = 0;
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
        public string ReadDate() => Date.ToString("yyyy-MM-dd");
        public string ReadStartTime() => StartTime.ToString("yyyy-MM-dd HH:mm:ss");
        public string ReadEndTime() => EndTime.ToString("yyyy-MM-dd HH:mm:ss");

        public string ReadDuration() => Duration.ToString(@"hh\:mm\:ss");

        public string ReadSession()
        {
            return $"ID: {Id}, Date: {ReadDate()}, Start: {ReadStartTime()}, End: {ReadEndTime()}, Duration: {ReadDuration()}";
        }
    }
}
