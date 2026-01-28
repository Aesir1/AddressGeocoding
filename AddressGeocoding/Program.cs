// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using AddressGeocoding;
using AddressGeocoding.GMaps;
using AddressGeocoding.GraphicalUserInterface;
using AddressGeocoding.MapTiler;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddKeyedHttpClient<IGeocodingService, MapTilerService>(nameof(MapTilerService));
        services.AddKeyedHttpClient<IGeocodingService, GoogleMapService>(nameof(GoogleMapService));
        
        services.AddDbContext<HubDbContext>(options =>
            options.UseSqlServer(
                context.Configuration.GetConnectionString("HubDatabase")));
    })
    .Build();

using var scope = host.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<HubDbContext>();
var id1 = Guid.Parse("2e46968f-3862-4dd7-da18-08dcb1c13119");
var id2 = Guid.Parse("98f2d79a-0232-4e94-9125-08dc23398dbc");

Expression<Func<Address, bool>> predicate =
    x => x.Id == id1 || x.Id == id2;

var addresses = await dbContext.Addresses
    .Where(predicate)
    .ToListAsync();

var mapTilerSvc = scope.ServiceProvider.GetRequiredKeyedService<IGeocodingService>(nameof(MapTilerService));

// var mapHereSvc = scope.ServiceProvider.GetRequiredKeyedService<IGeocodingService>("Here'sMaps");
// var hereResults = await mapHereSvc.GetAddressGeocoding(address);

var mapsSvc = scope.ServiceProvider.GetRequiredKeyedService<IGeocodingService>(nameof(GoogleMapService));

// var gui = new GraphicalProcessor();
// gui.ShowGeocodingDashboard(mapsResults, results);

var pages = new List<AddressGeocodingPage>();
foreach (Address address in addresses)
{
    var mapsResults = await mapsSvc.GetAddressGeocoding(address);
    var mapTilerResults = await mapTilerSvc.GetAddressGeocoding(address);

    pages.Add(new AddressGeocodingPage
        {
            AddressLabel = $"{address.AddressLine1} {address.PostCode} {address.CityName} {address.CountryIsoAlpha2Code}",
            GMapsResults =  mapsResults,
            MapTilerResults =  mapTilerResults
        }
    );
}

new GeocodingPager(pages).Run();


