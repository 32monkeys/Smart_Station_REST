namespace Smart_Station_REST.Models
{
    public class Journey
    {
        public int Id { get; set; }
        public DateTimeOffset ArrivalTime { get; set; }
        public string StartLocation { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public int PrepMinutes { get; set; }
        public int JourneyMinutes { get; set; }
        public bool AlarmActive { get; set; } = false;
        public DateTimeOffset AlarmTime { get; set; }

        public Journey()
        {
        }

        public override string ToString()
        {
            return $"Arrival: {ArrivalTime:O}, StartLocation: {StartLocation}, Destination: {Destination}, PrepMinutes: {PrepMinutes}, JourneyMinutes: {JourneyMinutes}, Alarm is {(AlarmActive ? "active" : "not active")}, AlarmTime: {AlarmTime:O}";
        }
    }
}