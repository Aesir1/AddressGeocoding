using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace AddressGeocoding.MapTiler;

public class MapTilerService : IGeocodingService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public MapTilerService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(MapTilerService));
        _apiKey = configuration["MAPTILER_API_KEY"]
                  ?? throw new InvalidOperationException("MapTiler API key is not configured.");
    }
    
    public async Task<List<GeocodingResult>> GetAddressGeocoding(Address address)
    {
        var url =
            $"https://api.maptiler.com/geocoding/{Uri.EscapeDataString(address.AddressLine1)}%2C{address.PostCode}.json" +
            $"?types=joint_municipality%2Cpostal_code%2Caddress&country={address.CountryIsoAlpha2Code!.ToLowerInvariant()}&limit=5&key={_apiKey}";
        
        

        using var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var responseString = await response.Content.ReadAsStringAsync();
        
        return ParseGeocodingResponse(responseString);
    }
    
    public static List<GeocodingResult> ParseGeocodingResponse(string jsonResponse)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        var result = JsonSerializer.Deserialize<MapTilerResponse>(jsonResponse, options);
        var parsedResults = new List<GeocodingResult>();

        if (result?.Features != null)
        {
            foreach (var feature in result.Features)
            {
                if (feature.Geometry?.Coordinates != null && feature.Relevance.HasValue)
                {
                    parsedResults.Add(new GeocodingResult
                    {
                        PlaceName = feature.PlaceName,
                        Coordinates = feature.Geometry.Coordinates,
                        Relevance = feature.Relevance.Value
                    });
                }
            }
        }

        return parsedResults;
    }
}