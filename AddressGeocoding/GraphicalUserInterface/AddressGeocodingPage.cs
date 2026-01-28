using System.Collections.Generic;

namespace AddressGeocoding.GraphicalUserInterface;

public class AddressGeocodingPage
{
    public string AddressLabel { get; set; } = "";
    public List<GeocodingResult> GMapsResults { get; set; } = new();
    public List<GeocodingResult> MapTilerResults { get; set; } = new();
    //public List<GeocodingResult> HereResults { get; set; } = new();
}
