namespace Smart_Station_REST.Models
{
    public class JourneyPlan
    {
        public string Provider { get; set; } = string.Empty;
        public DateTimeOffset ArrivalTime { get; set; }
        public DateTimeOffset DepartureTime { get; set; }
        public DateTimeOffset PreparationStartTime { get; set; }
        public int JourneyMinutes { get; set; }
        public int PrepMinutes { get; set; }
    }
}
