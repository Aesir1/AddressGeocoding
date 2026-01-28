using System;

namespace AddressGeocoding;

public class Address
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? AddressLine3 { get; set; }
    public string? AddressString { get; set; }

    public string? PostCode { get; set; }

    public string? UnLocode { get; set; }
    public string? CityName { get; set; }
    public string? CountryIsoAlpha2Code { get; set; }
    public string? StateCode { get; set; }
    public string? StateName { get; set; }
}