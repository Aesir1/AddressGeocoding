using System.Collections.Generic;
using System.Data;
using Terminal.Gui;
using System.Linq;

namespace AddressGeocoding.GraphicalUserInterface;

public class GraphicalProcessor
{
    public void ShowGeocodingDashboard(
        List<GeocodingResult> mapsResults,
        List<GeocodingResult> mapTilerResults
        /*List<GeocodingResult> hereResults */)
    {
        Application.Init();

        var top = Application.Top;

        var mainWindow = new Window("Geocoding Comparison Dashboard")
        {
            X = 0,
            Y = 1,
            Width = Dim.Fill(),
            Height = Dim.Fill()
        };

        var gmapsTable = CreateTableView(
            "GMAPS",
            mapsResults,
            mapsResults.FirstOrDefault());

        var mapTilerTable = CreateTableView(
            "MAPTILER",
            mapTilerResults,
            mapsResults.FirstOrDefault());
        //
        // var hereTable = CreateTableView(
        //     "MAPHERE",
        //     hereResults,
        //     isReference: false,
        //     mapsResults.FirstOrDefault());

        // Layout
        gmapsTable.X = 0;
        gmapsTable.Width = Dim.Percent(50);

        mapTilerTable.X = Pos.Right(gmapsTable);
        mapTilerTable.Width = Dim.Percent(50);

//        hereTable.X = Pos.Right(mapTilerTable);
//        hereTable.Width = Dim.Fill();

        mainWindow.Add(gmapsTable, mapTilerTable/*, hereTable*/);
        top.Add(mainWindow);

        Application.Run();
        Application.Shutdown();
    }
    
    FrameView CreateTableView(
        string title,
        List<GeocodingResult> results,
        GeocodingResult reference)
    {
        var frame = new FrameView(title)
        {
            Y = 0,
            Height = Dim.Fill()
        };

        var rows = results.Select(r => new GeocodingRow
        {
            Place = r.PlaceName,
            Coordinates = $"{r.Coordinates[1]:0.000000}, {r.Coordinates[0]:0.000000}",
            Relevance = r.Relevance.ToString("0.00"),
            Distance = GeocodingHelpers.CalculateDistanceInKm(
                    r.Coordinates[1],
                    r.Coordinates[0],
                    reference)
        }).ToList();

        var tableView = new TableView
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = Dim.Fill(),
            FullRowSelect = true
        };

        tableView.Table = ToDataTable(rows);

        frame.Add(tableView);
        return frame;
    }
    

    DataTable ToDataTable(List<GeocodingRow> rows)
    {
        var table = new DataTable();

        table.Columns.Add("Place");
        table.Columns.Add("Coordinates");
        table.Columns.Add("Relevance");
        table.Columns.Add("Distance");

        foreach (var row in rows)
        {
            table.Rows.Add(
                row.Place,
                row.Coordinates,
                row.Relevance,
                row.Distance);
        }

        return table;
    }
}