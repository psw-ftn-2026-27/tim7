namespace Exploration.Domain.Tours;

// A cell of the fixed grid on the map, identified by its row and column. Two zones with the same row and column are the same zone.
public sealed record QueryZone
{
    public int Row { get; private init; }
    public int Column { get; private init; }

    private QueryZone() { }

    public QueryZone(int row, int column)
    {
        Row = row;
        Column = column;
    }
}
