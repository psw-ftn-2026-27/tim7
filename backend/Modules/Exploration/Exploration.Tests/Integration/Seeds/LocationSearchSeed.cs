using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Tests.Integration.Seeds;

// All searches are made now. The groups lie in one latitude row, each in its own cell of about 1 km: a
// zone with few results, a well served zone, a quiet zone with one search too few, and two neighbouring
// cells that split ten searches five and five. The 50 km radius is deliberately large, because a search
// belongs to the cell of its center only.
internal static class LocationSearchSeed
{
    public static readonly LocationSearch LowResultZoneQuery01 = new(new Location(9.9956, 20.0022), new SearchRadius(50), null, new() { TourDifficulty.Easy }, new() { "river" }, null, null, null, null, null, 0);
    public static readonly LocationSearch LowResultZoneQuery02 = new(new Location(9.9957, 20.0024), new SearchRadius(50), null, new() { TourDifficulty.Easy }, new() { "river" }, null, null, null, null, null, 0);
    public static readonly LocationSearch LowResultZoneQuery03 = new(new Location(9.9958, 20.0026), new SearchRadius(50), null, new() { TourDifficulty.Easy }, new() { "river" }, null, null, null, null, null, 0);
    public static readonly LocationSearch LowResultZoneQuery04 = new(new Location(9.9959, 20.0028), new SearchRadius(50), null, new() { TourDifficulty.Easy }, new() { "river" }, null, null, null, null, null, 0);
    public static readonly LocationSearch LowResultZoneQuery05 = new(new Location(9.9960, 20.0030), new SearchRadius(50), null, new() { TourDifficulty.Moderate }, new() { "river", "castle" }, null, null, null, null, null, 0);
    public static readonly LocationSearch LowResultZoneQuery06 = new(new Location(9.9961, 20.0032), new SearchRadius(50), null, new() { TourDifficulty.Moderate }, new() { "river", "castle" }, null, null, null, null, null, 0);
    public static readonly LocationSearch LowResultZoneQuery07 = new(new Location(9.9962, 20.0034), new SearchRadius(50), null, null, null, null, 10, 50, null, null, 0);
    public static readonly LocationSearch LowResultZoneQuery08 = new(new Location(9.9963, 20.0036), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch LowResultZoneQuery09 = new(new Location(9.9964, 20.0038), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch LowResultZoneQuery10 = new(new Location(9.9965, 20.0040), new SearchRadius(50), null, null, null, null, null, null, null, null, 2);
    public static readonly LocationSearch WellServedZoneQuery01 = new(new Location(9.9956, 20.1022), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch WellServedZoneQuery02 = new(new Location(9.9957, 20.1024), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch WellServedZoneQuery03 = new(new Location(9.9958, 20.1026), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch WellServedZoneQuery04 = new(new Location(9.9959, 20.1028), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch WellServedZoneQuery05 = new(new Location(9.9960, 20.1030), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch WellServedZoneQuery06 = new(new Location(9.9961, 20.1032), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch WellServedZoneQuery07 = new(new Location(9.9962, 20.1034), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch WellServedZoneQuery08 = new(new Location(9.9963, 20.1036), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch WellServedZoneQuery09 = new(new Location(9.9964, 20.1038), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch WellServedZoneQuery10 = new(new Location(9.9965, 20.1040), new SearchRadius(50), null, null, null, null, null, null, null, null, 5);
    public static readonly LocationSearch QuietZoneQuery01 = new(new Location(9.9956, 20.2022), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch QuietZoneQuery02 = new(new Location(9.9957, 20.2024), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch QuietZoneQuery03 = new(new Location(9.9958, 20.2026), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch QuietZoneQuery04 = new(new Location(9.9959, 20.2028), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch QuietZoneQuery05 = new(new Location(9.9960, 20.2030), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch QuietZoneQuery06 = new(new Location(9.9961, 20.2032), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch QuietZoneQuery07 = new(new Location(9.9962, 20.2034), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch QuietZoneQuery08 = new(new Location(9.9963, 20.2036), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch QuietZoneQuery09 = new(new Location(9.9964, 20.2038), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch FirstSplitZoneQuery01 = new(new Location(9.9956, 20.2942), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch FirstSplitZoneQuery02 = new(new Location(9.9957, 20.2944), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch FirstSplitZoneQuery03 = new(new Location(9.9958, 20.2946), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch FirstSplitZoneQuery04 = new(new Location(9.9959, 20.2948), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch FirstSplitZoneQuery05 = new(new Location(9.9960, 20.2950), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch SecondSplitZoneQuery01 = new(new Location(9.9956, 20.3042), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch SecondSplitZoneQuery02 = new(new Location(9.9957, 20.3044), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch SecondSplitZoneQuery03 = new(new Location(9.9958, 20.3046), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch SecondSplitZoneQuery04 = new(new Location(9.9959, 20.3048), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);
    public static readonly LocationSearch SecondSplitZoneQuery05 = new(new Location(9.9960, 20.3050), new SearchRadius(50), null, null, null, null, null, null, null, null, 0);

    public static readonly LocationSearch[] LowResultZone = [LowResultZoneQuery01, LowResultZoneQuery02, LowResultZoneQuery03, LowResultZoneQuery04, LowResultZoneQuery05, LowResultZoneQuery06, LowResultZoneQuery07, LowResultZoneQuery08, LowResultZoneQuery09, LowResultZoneQuery10];

    public static LocationSearch[] All => [
        LowResultZoneQuery01,
        LowResultZoneQuery02,
        LowResultZoneQuery03,
        LowResultZoneQuery04,
        LowResultZoneQuery05,
        LowResultZoneQuery06,
        LowResultZoneQuery07,
        LowResultZoneQuery08,
        LowResultZoneQuery09,
        LowResultZoneQuery10,
        WellServedZoneQuery01,
        WellServedZoneQuery02,
        WellServedZoneQuery03,
        WellServedZoneQuery04,
        WellServedZoneQuery05,
        WellServedZoneQuery06,
        WellServedZoneQuery07,
        WellServedZoneQuery08,
        WellServedZoneQuery09,
        WellServedZoneQuery10,
        QuietZoneQuery01,
        QuietZoneQuery02,
        QuietZoneQuery03,
        QuietZoneQuery04,
        QuietZoneQuery05,
        QuietZoneQuery06,
        QuietZoneQuery07,
        QuietZoneQuery08,
        QuietZoneQuery09,
        FirstSplitZoneQuery01,
        FirstSplitZoneQuery02,
        FirstSplitZoneQuery03,
        FirstSplitZoneQuery04,
        FirstSplitZoneQuery05,
        SecondSplitZoneQuery01,
        SecondSplitZoneQuery02,
        SecondSplitZoneQuery03,
        SecondSplitZoneQuery04,
        SecondSplitZoneQuery05
    ];
}
