using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using FluentAssertions;
using Identity.Core.DTOs;
using Identity.Infrastructure;
using Identity.Tests.Integration.Seeds;
using Xunit;

namespace Identity.Tests.Integration;

public sealed class IdentityEndpointTests : BaseIntegrationTest
{
    public IdentityEndpointTests(IdentityApiFactory factory) : base(factory) { }

    [Fact]
    public async Task New_user_registers_as_an_explorer()
    {
        var client = Factory.CreateClient();
        var request = new RegisterDto("new-explorer@test.com", "BrandNewSecret1!",
            "Jovana", "Jovanović", new DateOnly(2001, 9, 3), "Kragujevac");

        var response = await client.PostAsJsonAsync("/api/identity/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AccessTokenDto>();
        var token = new JwtSecurityTokenHandler().ReadJwtToken(body!.AccessToken);
        token.Claims.Should().Contain(claim => claim.Type == JwtRegisteredClaimNames.Sub);
        token.Claims.Should().Contain(claim => claim.Type == ClaimTypes.Role && claim.Value == "explorer");
    }

    [Fact]
    public async Task New_user_registers_with_personal_data_and_it_stays_saved()
    {
        var client = Factory.CreateClient();
        var request = new RegisterDto("new-explorer@test.com", "BrandNewSecret1!",
            "Jovana", "Jovanović", new DateOnly(2001, 9, 3), "Kragujevac");

        var response = await client.PostAsJsonAsync("/api/identity/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        var stored = assertContext.Users.Single(user => user.Email == "new-explorer@test.com");
        stored.FirstName.Should().Be("Jovana");
        stored.LastName.Should().Be("Jovanović");
        stored.BirthDate!.Value.Should().Be(new DateOnly(2001, 9, 3));
        stored.City!.Name.Should().Be("Kragujevac");
    }

    [Fact]
    public async Task Registration_without_a_first_name_is_refused_and_no_account_is_made()
    {
        var client = Factory.CreateClient();
        using var arrangeContext = Factory.CreateContext<IdentityModuleDbContext>();
        var userCountBefore = arrangeContext.Users.Count();
        var request = new RegisterDto("new-explorer@test.com", "BrandNewSecret1!",
            "", "Jovanović", new DateOnly(2001, 9, 3), "Kragujevac");

        var response = await client.PostAsJsonAsync("/api/identity/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        assertContext.Users.Count().Should().Be(userCountBefore);
    }

    [Fact]
    public async Task Email_can_be_registered_only_once()
    {
        var client = Factory.CreateClient();
        var request = new RegisterDto(UserSeed.Explorer.Email!, "BrandNewSecret1!",
            "Jovana", "Jovanović", new DateOnly(2001, 9, 3), "Kragujevac");

        var response = await client.PostAsJsonAsync("/api/identity/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task User_logs_in_with_valid_credentials()
    {
        var client = Factory.CreateClient();
        var request = new LoginDto(UserSeed.Explorer.Email!, UserSeed.Password);

        var response = await client.PostAsJsonAsync("/api/identity/login", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AccessTokenDto>();
        body!.AccessToken.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task User_cannot_log_in_with_a_wrong_password()
    {
        var client = Factory.CreateClient();
        var request = new LoginDto(UserSeed.Explorer.Email!, "WrongPassword1!");

        var response = await client.PostAsJsonAsync("/api/identity/login", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
