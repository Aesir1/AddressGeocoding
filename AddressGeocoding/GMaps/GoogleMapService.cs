using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AddressGeocoding.MapTiler;
using Microsoft.Extensions.Configuration;

namespace AddressGeocoding.GMaps;

public class GoogleMapService : IGeocodingService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GoogleMapService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(GoogleMapService));
        _apiKey = configuration["MAPS_API_KEY"]
                  ?? throw new InvalidOperationException("Google API key is not configured.");
    }

    
    public async Task<List<GeocodingResult>> GetAddressGeocoding(Address address)
    {
        string url =
            "https://maps.googleapis.com/maps/api/geocode/json" +
            $"?address={Uri.EscapeDataString(address.AddressLine1)}" +
            $"&components=country:{address.CountryIsoAlpha2Code}|postalCode={address.PostCode}" +
            $"&key={_apiKey}";
        
        using var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var apiResponse = JsonSerializer.Deserialize<GoogleGeocodingResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (apiResponse?.Results == null || apiResponse.Results.Count == 0)
        {
            return new List<GeocodingResult>();
        }

        return apiResponse.Results.Select(r => new GeocodingResult
        {
            PlaceName = r.FormattedAddress,
            Coordinates = [r.Geometry.Location.Lng, r.Geometry.Location.Lat],
            PartialMatch = r.PartialMatch
        }).ToList();
    }
}