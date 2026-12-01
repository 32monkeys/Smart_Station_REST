namespace Smart_Station_REST.Models
{
    public class Journey
    {
        public int Id { get; set; }
        public DateTimeOffset ArrivalTime { get; set; }
        public int JourneyMinutes { get; set; }
        public int PrepMinutes { get; set; }

        public Journey()
        {
        }

        public override string ToString()
        {
            return $"Arrival: {ArrivalTime:O}, JourneyMinutes: {JourneyMinutes}, PrepMinutes: {PrepMinutes}";
        }
    }
}
