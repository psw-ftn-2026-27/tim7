using System.Net.Http.Json;
using FluentAssertions;
using Identity.Core.Profile;
using Identity.Tests.Integration.Seeds;
using Xunit;

namespace Identity.Tests.Integration.Profile;

public class ProfileQueryTests : BaseIntegrationTest
{
    public ProfileQueryTests(IdentityApiFactory factory) : base(factory) { }

    [Fact]
    public async Task User_gets_their_own_profile()
    {
        var client = Factory.CreateClientFor(UserSeed.ProfiledExplorer.Id, "explorer");

        var profile = await client.GetFromJsonAsync<ProfileDto>("/api/identity/profile", JsonOptions);

        var own = UserSeed.ProfiledExplorer;
        profile.Should().Be(new ProfileDto(own.Email!, own.FirstName, own.LastName, own.BirthDate!.Value, own.City!.Name));
    }
}
