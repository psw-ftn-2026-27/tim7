using Identity.Core;
using Identity.Core.Connections;
using Identity.Core.UserPositions;
using Identity.Infrastructure.Connections;
using Identity.Infrastructure.UserPositions;
using Identity.Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure;

internal sealed class IdentityModuleDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IUnitOfWork
{
    private readonly FollowGraph _followGraph;

    public IdentityModuleDbContext(DbContextOptions<IdentityModuleDbContext> options, FollowGraph followGraph) : base(options)
    {
        _followGraph = followGraph;
    }

    public DbSet<Connection> Connections => Set<Connection>();
    public DbSet<UserPosition> UserPositions => Set<UserPosition>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("identity");
        builder.ConfigureApplicationUsers();
        builder.ConfigureConnections();
        builder.ConfigureUserPositions();
    }

    // PostgreSQL is saved first and stays the record of every request; the graph then gets the follows
    // this save accepted and loses the accepted follows this save removed. The two writes share no transaction.
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var acceptedRequests = FindAcceptedRequests();
        var endedRequests = FindEndedRequests();

        var savedCount = await base.SaveChangesAsync();

        await _followGraph.AddFollowsAsync(acceptedRequests);
        await _followGraph.RemoveFollowsAsync(endedRequests);
        return savedCount;
    }

    private List<FollowRequest> FindAcceptedRequests()
    {
        return ChangeTracker.Entries<FollowRequest>()
            .Where(entry => entry.Entity.Status == FollowRequestStatus.Accepted
                && (entry.State == EntityState.Added
                    || (entry.State == EntityState.Modified
                        && entry.Property(request => request.Status).OriginalValue != FollowRequestStatus.Accepted)))
            .Select(entry => entry.Entity)
            .ToList();
    }

    // A request removed from its connection is deleted as an orphan, which the change tracker reports as Deleted.
    private List<FollowRequest> FindEndedRequests()
    {
        return ChangeTracker.Entries<FollowRequest>()
            .Where(entry => entry.State == EntityState.Deleted
                && entry.Property(request => request.Status).OriginalValue == FollowRequestStatus.Accepted)
            .Select(entry => entry.Entity)
            .ToList();
    }
}
