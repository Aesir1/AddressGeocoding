using System.Collections.Generic;
using System.Threading.Tasks;
using AddressGeocoding.MapTiler;

namespace AddressGeocoding;

public interface IGeocodingService
{
    Task<List<GeocodingResult>> GetAddressGeocoding(Address address);
}