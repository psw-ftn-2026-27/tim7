using Shared.Domain.Exceptions;

namespace Shared.Domain.Jobs;

// What a one-off job is about: the kind of job and the ID of the thing it acts on, both chosen by the module.
public sealed record JobKey
{
    public string Kind { get; private init; }
    public string SubjectId { get; private init; }

    private JobKey()
    {
        Kind = null!;
        SubjectId = null!;
    }

    public JobKey(string kind, string subjectId)
    {
        if (string.IsNullOrWhiteSpace(kind))
        {
            throw new DomainException("The job kind must not be empty.");
        }
        if (string.IsNullOrWhiteSpace(subjectId))
        {
            throw new DomainException("The job subject ID must not be empty.");
        }

        Kind = kind;
        SubjectId = subjectId;
    }
}
