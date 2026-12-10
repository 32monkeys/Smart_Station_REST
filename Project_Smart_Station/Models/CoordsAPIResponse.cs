using System.Text.Json.Serialization;

namespace Smart_Station_REST.Models
{
    public sealed class CoordsAPIResponse
    {
        [JsonPropertyName("results")]
        public List<CoordResult> Results { get; set; } = new();

        [JsonPropertyName("generationtime_ms")]
        public double GenerationTimeMs { get; set; }
    }

    public sealed class CoordResult
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("elevation")]
        public double? Elevation { get; set; }

        [JsonPropertyName("feature_code")]
        public string? FeatureCode { get; set; }

        [JsonPropertyName("country_code")]
        public string? CountryCode { get; set; }

        [JsonPropertyName("admin1_id")]
        public int? Admin1Id { get; set; }

        [JsonPropertyName("admin2_id")]
        public int? Admin2Id { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        [JsonPropertyName("population")]
        public int? Population { get; set; }

        [JsonPropertyName("country_id")]
        public int? CountryId { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("admin1")]
        public string? Admin1 { get; set; }

        [JsonPropertyName("admin2")]
        public string? Admin2 { get; set; }
    }
}
