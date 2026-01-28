using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AddressGeocoding.MapTiler;

public class GoogleGeocodingResponse
{
    [JsonPropertyName("results")]
    public List<GoogleGeocodingResult> Results { get; set; } = new();
}

public class GoogleGeocodingResult
{
    [JsonPropertyName("formatted_address")]
    public string FormattedAddress { get; set; } = string.Empty;

    [JsonPropertyName("geometry")]
    public GeometryMaps Geometry { get; set; } = new();

    [JsonPropertyName("partial_match")]
    public bool PartialMatch { get; set; }
}

public class GeometryMaps
{
    [JsonPropertyName("location")]
    public Location Location { get; set; } = new();
}

public class Location
{
    [JsonPropertyName("lat")]
    public double Lat { get; set; }

    [JsonPropertyName("lng")]
    public double Lng { get; set; }
}
