using System.ComponentModel.DataAnnotations;

namespace Smart_Station_REST.Models
{
    public class JourneyUpsertRequest
    {
        [Required]
        public DateTimeOffset? ArrivalTime { get; set; }

        [Required(AllowEmptyStrings = false)]
        public string Destination { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int PrepMinutes { get; set; }
    }
}
