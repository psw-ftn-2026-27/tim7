using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Identity.Core.Profile;
using Identity.Infrastructure;
using Identity.Tests.Integration.Seeds;
using Xunit;

namespace Identity.Tests.Integration.Profile;

public class ProfileCommandTests : BaseIntegrationTest
{
    public ProfileCommandTests(IdentityApiFactory factory) : base(factory) { }

    [Fact]
    public async Task User_changes_their_profile_and_the_change_stays_saved()
    {
        var client = Factory.CreateClientFor(UserSeed.LoneExplorer.Id, "explorer");
        var request = new UpdateProfileDto("Ana", "Anić", new DateOnly(1995, 2, 20), "Subotica");

        var response = await client.PutAsJsonAsync("/api/identity/profile", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        var stored = assertContext.Users.Single(user => user.Id == UserSeed.LoneExplorer.Id);
        stored.FirstName.Should().Be("Ana");
        stored.LastName.Should().Be("Anić");
        stored.BirthDate!.Value.Should().Be(new DateOnly(1995, 2, 20));
        stored.City!.Name.Should().Be("Subotica");
    }

    [Fact]
    public async Task Birth_date_in_the_future_is_refused_and_the_profile_stays_the_same()
    {
        var client = Factory.CreateClientFor(UserSeed.ProfiledExplorer.Id, "explorer");
        var tomorrow = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);
        var request = new UpdateProfileDto("Ana", "Anić", tomorrow, "Subotica");

        var response = await client.PutAsJsonAsync("/api/identity/profile", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        var stored = assertContext.Users.Single(user => user.Id == UserSeed.ProfiledExplorer.Id);
        stored.FirstName.Should().Be(UserSeed.ProfiledExplorer.FirstName);
        stored.LastName.Should().Be(UserSeed.ProfiledExplorer.LastName);
        stored.BirthDate.Should().Be(UserSeed.ProfiledExplorer.BirthDate);
        stored.City.Should().Be(UserSeed.ProfiledExplorer.City);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_profile()
    {
        var client = Factory.CreateClient();
        var request = new UpdateProfileDto("Ana", "Anić", new DateOnly(1995, 2, 20), "Subotica");

        var response = await client.PutAsJsonAsync("/api/identity/profile", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
