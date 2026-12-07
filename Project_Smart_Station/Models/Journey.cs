namespace Smart_Station_REST.Models
{
    public class Journey
    {
        public int Id { get; set; }
        public DateTimeOffset ArrivalTime { get; set; }
        public string Destination { get; set; } = string.Empty;
        public int PrepMinutes { get; set; }

        public Journey()
        {
        }

        public override string ToString()
        {
            return $"Arrival: {ArrivalTime:O}, Destination: {Destination}, PrepMinutes: {PrepMinutes}";
        }
    }
}