namespace Exploration.Infrastructure.Persistence.LocationSearches;

// The fixed grid of zones over the whole map. A row is a band of latitude about 1 km high. Inside a row a
// column is a stretch of longitude about 1 km wide at the middle of the row, so the width in degrees is the
// same for every cell of a row and a zone keeps its row and column forever.
internal static class ZoneGrid
{
    private const double KilometersPerDegree = 111.195;

    public static int RowOf(double latitude) => (int)Math.Floor(latitude * KilometersPerDegree);

    public static int ColumnOf(double latitude, double longitude)
    {
        return (int)Math.Floor(longitude / ColumnWidthInDegrees(RowOf(latitude)));
    }

    public static (double South, double West, double North, double East) BoundsOf(int row, int column)
    {
        var width = ColumnWidthInDegrees(row);
        return (row / KilometersPerDegree, column * width, (row + 1) / KilometersPerDegree, (column + 1) * width);
    }

    private static double ColumnWidthInDegrees(int row)
    {
        var middleLatitude = (row + 0.5) / KilometersPerDegree * Math.PI / 180;
        var width = 1 / (KilometersPerDegree * Math.Cos(middleLatitude));
        return Math.Min(width, 360);
    }
}
