namespace AddressGeocoding;

public class GeocodingResult
{
    public string PlaceName { get; set; }
    public double[] Coordinates { get; set; } 
    public double Relevance { get; set; }
    public bool PartialMatch { get; set; }
}