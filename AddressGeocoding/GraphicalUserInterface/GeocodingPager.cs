using Terminal.Gui;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AddressGeocoding.GraphicalUserInterface;

public class GeocodingPager
{
    private readonly List<AddressGeocodingPage> _pages;
    private int _currentIndex;

    private Label _headerLabel;
    private FrameView _gmapsFrame;
    private FrameView _mapTilerFrame;
    private FrameView _hereFrame;

    public GeocodingPager(List<AddressGeocodingPage> pages)
    {
        _pages = pages;
        _currentIndex = 0;
    }

    public void Run()
    {
        Application.Init();

        var top = Application.Top;

        _headerLabel = new Label()
        {
            X = 1,
            Y = 0,
            Width = Dim.Fill(),
            Height = 1
        };

        _gmapsFrame = CreateFrame("GMAPS", 0);
        _mapTilerFrame = CreateFrame("MAPTILER", 50);
        // _hereFrame = CreateFrame("MAPHERE", 66);

        var window = new Window("Geocoding Comparison")
        {
            X = 0,
            Y = 1,
            Width = Dim.Fill(),
            Height = Dim.Fill(1)
        };

        window.Add(_gmapsFrame, _mapTilerFrame/*, _hereFrame*/);

        top.Add(_headerLabel, window);

        BindKeys(top);
        RenderPage();

        Application.Run();
        Application.Shutdown();
    }
    private FrameView CreateFrame(string title, int percentX)
    {
        return new FrameView(title)
        {
            X = Pos.Percent(percentX),
            Y = 0,
            Width = Dim.Percent(50),
            Height = Dim.Fill()
        };
    }

    private void BindKeys(Toplevel top)
    {
        top.KeyPress += args =>
        {
            switch (args.KeyEvent.Key)
            {
                case Key.CursorRight:
                case Key.N:
                    Next();
                    args.Handled = true;
                    break;

                case Key.CursorLeft:
                case Key.P:
                    Previous();
                    args.Handled = true;
                    break;

                case Key.Q:
                    Application.RequestStop();
                    args.Handled = true;
                    break;
            }
        };
    }
    
    private void Next()
    {
        if (_currentIndex < _pages.Count - 1)
        {
            _currentIndex++;
            RenderPage();
        }
    }

    private void Previous()
    {
        if (_currentIndex > 0)
        {
            _currentIndex--;
            RenderPage();
        }
    }

    private void RenderPage()
    {
        var page = _pages[_currentIndex];

        _headerLabel.Text =
            $"Address {_currentIndex + 1} / {_pages.Count}   {page.AddressLabel}";

        UpdateFrame(_gmapsFrame, page.GMapsResults, page.GMapsResults.FirstOrDefault());
        UpdateFrame(_mapTilerFrame, page.MapTilerResults, page.GMapsResults.FirstOrDefault());
        //UpdateFrame(_hereFrame, page.HereResults, page.GMapsResults.FirstOrDefault());
    }

    private void UpdateFrame(
        FrameView frame,
        List<GeocodingResult> results,
        GeocodingResult reference)
    {
        frame.RemoveAll();

        var rows = results.Select(r => new GeocodingRow
        {
            Place = r.PlaceName,
            Coordinates = $"{r.Coordinates[1]:0.000000}, {r.Coordinates[0]:0.000000}",
            Relevance = r.Relevance.ToString("0.00"),
            Distance = GeocodingHelpers.CalculateDistanceInKm(
                    r.Coordinates[1],
                    r.Coordinates[0],
                    reference),
        }).ToList();

        var table = new TableView
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = Dim.Fill(),
            FullRowSelect = true,
            Table = ToDataTable(rows)
        };

        frame.Add(table);
    }
    
    DataTable ToDataTable(List<GeocodingRow> rows)
    {
        var table = new DataTable();

        table.Columns.Add("Place");
        table.Columns.Add("Coordinates");
        table.Columns.Add("Score");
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