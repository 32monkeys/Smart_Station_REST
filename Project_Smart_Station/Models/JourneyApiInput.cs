using System.ComponentModel.DataAnnotations;

namespace Smart_Station_REST.Models
{
    public class JourneyApiInput
    {
        [Required]
        public DateTimeOffset? ArrivalTime { get; set; }

        [Required(AllowEmptyStrings = false)]
        public string StartLocation { get; set; } = string.Empty;

        [Required(AllowEmptyStrings = false)]
        public string Destination { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int PrepMinutes { get; set; }

        [Range(0, int.MaxValue)]
        public int JourneyMinutes { get; set; }
        public bool AlarmActive { get; set; } = false;

        public DateTimeOffset AlarmTime => ((DateTimeOffset)ArrivalTime).AddMinutes(-(PrepMinutes + JourneyMinutes));
    }
}
