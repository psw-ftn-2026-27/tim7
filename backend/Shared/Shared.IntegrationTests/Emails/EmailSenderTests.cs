using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Domain.Emails;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;
using Shared.Infrastructure.Emails;
using Shared.Infrastructure.Jobs;
using Xunit;

namespace Shared.IntegrationTests.Emails;

public class EmailSenderTests : BaseIntegrationTest
{
    private static readonly EmailTemplate GatheringTemplate = new(
        "Okupljanje ekipe {TeamName}", "Ekipa {TeamName} se okuplja {GatheringAt}.");

    public EmailSenderTests(SharedApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Sending_stores_a_waiting_email_and_schedules_its_sending_job()
    {
        using var scope = Factory.Services.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<EmailSender>();
        var data = new Dictionary<string, string> { ["TeamName"] = "Vukovi", ["GatheringAt"] = "subota u 10:00" };

        await sender.SendAsync("clan@explorer.dev", GatheringTemplate, data);

        using var emailsContext = Factory.CreateContext<EmailsDbContext>();
        var email = emailsContext.OutgoingEmails.Where(stored => stored.Recipient == "clan@explorer.dev")
            .ToList()
            .Should().ContainSingle().Subject;
        email.Status.Should().Be(EmailStatus.Waiting);
        email.Subject.Should().Be("Okupljanje ekipe Vukovi");
        using var jobsContext = Factory.CreateContext<JobsDbContext>();
        jobsContext.ScheduledJobs
            .Where(job => job.Key.Kind == EmailJobHandler.JobKind
                && job.Key.SubjectId == email.Id.ToString()
                && job.Status == JobStatus.Waiting)
            .ToList()
            .Should().ContainSingle();
    }

    [Fact]
    public async Task Sending_without_a_value_the_template_needs_stores_no_email_and_schedules_no_job()
    {
        using var scope = Factory.Services.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<EmailSender>();
        var data = new Dictionary<string, string> { ["TeamName"] = "Vukovi" };
        var emailCount = CountEmails();
        var sendingJobCount = CountSendingJobs();

        var sending = () => sender.SendAsync("clan@explorer.dev", GatheringTemplate, data);

        await sending.Should().ThrowAsync<DomainException>();
        CountEmails().Should().Be(emailCount);
        CountSendingJobs().Should().Be(sendingJobCount);
    }

    private int CountEmails()
    {
        using var context = Factory.CreateContext<EmailsDbContext>();
        return context.OutgoingEmails.Count();
    }

    private int CountSendingJobs()
    {
        using var context = Factory.CreateContext<JobsDbContext>();
        return context.ScheduledJobs.Count(job => job.Key.Kind == EmailJobHandler.JobKind);
    }
}
