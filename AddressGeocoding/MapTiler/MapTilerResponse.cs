using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AddressGeocoding.MapTiler;

public class MapTilerResponse
{
    [JsonPropertyName("features")]
    public List<Feature> Features { get; set; }
}

public class Feature
{
    [JsonPropertyName("relevance")]
    public double? Relevance { get; set; }

    [JsonPropertyName("place_name")]
    public string PlaceName { get; set; }

    [JsonPropertyName("geometry")]
    public Geometry Geometry { get; set; }
}

public class Geometry
{
    [JsonPropertyName("coordinates")]
    public double[] Coordinates { get; set; } // [longitude, latitude]
}