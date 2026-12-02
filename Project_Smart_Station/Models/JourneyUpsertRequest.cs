using System.ComponentModel.DataAnnotations;

namespace Smart_Station_REST.Models
{
    public class JourneyUpsertRequest
    {
        [Required]
        public DateTimeOffset? ArrivalTime { get; set; }

        [Range(0, int.MaxValue)]
        public int JourneyMinutes { get; set; }

        [Range(0, int.MaxValue)]
        public int PrepMinutes { get; set; }
    }
}
