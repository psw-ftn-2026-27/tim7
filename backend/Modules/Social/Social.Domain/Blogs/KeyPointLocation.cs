namespace Social.Domain.Blogs;

// The place of a key point, copied from Exploration, which already checks the ranges of the coordinates.
public sealed record KeyPointLocation
{
    public double Latitude { get; private init; }
    public double Longitude { get; private init; }

    private KeyPointLocation() { }

    public KeyPointLocation(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }
}
