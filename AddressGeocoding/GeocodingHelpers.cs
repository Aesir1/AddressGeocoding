using System;
using System.Globalization;

namespace AddressGeocoding;

public static class GeocodingHelpers
{
    public static string CalculateDistanceInKm(double lat, double lng, GeocodingResult geocodingReference)
    {
        if (geocodingReference.Coordinates.Length != 2)
        {
            throw new ArgumentException();
        }

        double refLat = geocodingReference.Coordinates[1];
        double refLng = geocodingReference.Coordinates[0];

        if (AreEqual(lat, refLat) && AreEqual(lng, refLng))
        {
            return "0.00 KM";
        }
        const double earthRadiusKm = 6371.0;
    
        double dLat = DegreesToRadians(refLat - lat);
        double dLng = DegreesToRadians(refLng - lng);

        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(DegreesToRadians(lat)) *
            Math.Cos(DegreesToRadians(refLat)) *
            Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        double distance = earthRadiusKm * c;

        return distance.ToString("0.00", CultureInfo.InvariantCulture) + " km";
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * (Math.PI / 180.0);
    }

    private static bool AreEqual(double a, double b, double tolerance = 1e-6)
    {
        return Math.Abs(a - b) < tolerance;
    }
}