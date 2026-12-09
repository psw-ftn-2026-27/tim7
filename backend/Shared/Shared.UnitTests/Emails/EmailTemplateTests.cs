using FluentAssertions;
using Shared.Domain.Emails;
using Shared.Domain.Exceptions;
using Xunit;

namespace Shared.UnitTests.Emails;

public class EmailTemplateTests
{
    [Fact]
    public void Template_fills_every_named_value_into_the_subject_and_the_body()
    {
        var template = GatheringTemplate();
        var data = new Dictionary<string, string> { ["TeamName"] = "Vukovi", ["GatheringAt"] = "subota u 10:00" };

        var composed = template.Compose(data);

        composed.Subject.Should().Be("Okupljanje ekipe Vukovi");
        composed.Body.Should().Be("Ekipa Vukovi se okuplja subota u 10:00. Pozdrav od ekipe Vukovi.");
    }

    [Fact]
    public void Template_missing_a_named_value_cannot_be_composed()
    {
        var template = GatheringTemplate();
        var data = new Dictionary<string, string> { ["TeamName"] = "Vukovi" };

        var composing = () => template.Compose(data);

        composing.Should().Throw<DomainException>();
    }

    private static EmailTemplate GatheringTemplate()
    {
        return new EmailTemplate(
            "Okupljanje ekipe {TeamName}",
            "Ekipa {TeamName} se okuplja {GatheringAt}. Pozdrav od ekipe {TeamName}.");
    }
}
