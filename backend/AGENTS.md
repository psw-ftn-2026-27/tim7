# Backend

Mandatory patterns for `backend/`. The root `AGENTS.md` holds the project context and
the rules that apply to both tiers; this file adds the backend-specific ones. If a
pattern you are about to write is not described here, stop and ask.

## Shape

One deployable ASP.NET Core host. One database. One schema per module. No foreign keys
across schemas. A module refers to another module's data by ID only and resolves it
through that module's public surface, never with a join.

```
backend/
  Explorer.slnx                    solution (slnx format)                    [platform]
  Directory.Build.props            net10.0, Nullable, TreatWarningsAsErrors  [platform]
  Directory.Packages.props         central package versions                  [platform]
  Host.Api/                        composition root: program, JWT validation,
                                   exception middleware, OpenAPI + Scalar,
                                   Jobs/ (jobs overview for administrators;
                                   background jobs demo, development only),
                                   Health/ (health check, open to everyone),
                                   Emails/ (e-mail demo, development only)   [platform]
  Host.Tests/                      ArchUnitNET architecture tests            [platform]
  Shared/
    Shared.Domain/                 Entity, AggregateRoot, PageResult,
                                   DomainException, NotFoundException,
                                   Images/ (ImageFile, ImageSelection),
                                   Chats/ (Chat, Message, ChatContext,
                                   ChatParticipant, MutedUser),
                                   Jobs/ (ScheduledJob, JobKey, JobAttempt,
                                   JobStatus, ManualJobRetry),
                                   Emails/ (EmailTemplate, ComposedEmail,
                                   OutgoingEmail, EmailStatus)               [platform]
    Shared.Api/                    ClaimsPrincipal.GetUserId(),
                                   Images/ (ImageUploadReader, UploadedImage,
                                   ImageUploadLimits)                        [platform]
    Shared.Infrastructure/         AddModuleDbContext (Npgsql, schema-per-
                                   module, per-schema migrations history),
                                   Images/ (ImageStore, AddImageStorage),
                                   Chats/ (ChatConfiguration,
                                   MessageConfiguration),
                                   Jobs/ (JobScheduler, IJobHandler,
                                   IRecurringJobHandler, AddBackgroundJobs,
                                   AddRecurringJob, jobs schema),
                                   Emails/ (EmailSender, AddEmails, sending
                                   job, SMTP client, emails schema)          [platform]
    Shared.Tests/                  ExplorerApiFactory (per-assembly test DB,
                                   reseed, test JWTs), WellKnownUsers        [platform]
    Shared.UnitTests/              unit tests of the shared code             [platform]
    Shared.IntegrationTests/       integration tests of the shared code      [platform]
  Modules/
    Identity/
      Identity/                    single project, platform-owned, see below [platform]
      Identity.Contracts/          IIdentityApi, the module's only public surface [platform]
      Identity.Tests/                                                        [platform]
    <Name>/
      <Name>.Api/                  API controllers, speaking Application DTOs
      <Name>.Application/          services, DTOs, mapper profile (AutoMapper), port interfaces
      <Name>.Contracts/            inter-module interface, where modules interact through RPC
      <Name>.Domain/               entities, value objects, domain services, invariants
      <Name>.Infrastructure/       Persistence/ (DbContext, EF config, repositories,
                                   migrations, module initializer), DI. Future non-persistence
                                   adapters (e.g. an external API client) get sibling folders
      <Name>.Tests/                Unit/ and Integration/ folders
```

Tests live inside the module folder they test, so a team's ownership is one folder. There
is no separate tests tree; the arch tests sit in `Host.Tests` beside the host.

Five source projects per module. That is deliberate: `<Name>.Api` referencing only
`<Name>.Application` means an endpoint physically cannot name the `DbContext`, so the
usual novice shortcut of querying the database straight from an endpoint does not compile.
The compiler enforces the layering instead of a reviewer having to spot it.

## Reference rules

- `Domain` references `Shared.Domain` and nothing else. No EF Core, no ASP.NET.
- `Application` references `Domain` and its own `Contracts`. Never `Infrastructure`,
  never ASP.NET.
- `Contracts` references nothing. Primitives, IDs, and contract types built from them.
- `Api` references `Application` and `Shared.Api`, plus
  `<FrameworkReference Include="Microsoft.AspNetCore.App" />`.
- `Infrastructure` references `Application`, `Domain`, and `Shared.Infrastructure`.
- A module may reference another module's `Contracts` project and nothing else from it.
- No module references `Identity`. Other modules carry a `UserId` as a plain ID and, when
  they need more about a user, ask `IIdentityApi` in `Identity.Contracts`, which follows
  the same rules as any other `Contracts` project.
- `Host.Api` references every module's `Infrastructure` (for DI) and `Api` (for controller
  discovery), plus the `Identity` project.

Verified by ArchUnitNET in `Host.Tests` and run in CI. If you add a project reference,
expect the arch tests to have an opinion about it.

## Project SDKs and build

Only `Host.Api` uses `Microsoft.NET.Sdk.Web`. Every other project, including `<Name>.Api`,
is a plain `Microsoft.NET.Sdk` class library. `<Name>.Api` gets the ASP.NET types through a
`FrameworkReference`, not a NuGet package, so there is no version to drift.

Central package management: `Directory.Packages.props` pins every version; project files
carry versionless `PackageReference` lines. `Directory.Build.props` turns on nullable
reference types and treats warnings as errors, solution-wide. Both files are
platform-owned.

AutoMapper is pinned centrally in `Directory.Packages.props` and runs without a license
key. Change the central version only when a platform team member updates the pinned
dependency.

## Identity

Identity is a deliberate exception to the module structure: one platform-owned project
that students use but never modify or reference, plus `Identity.Contracts`, which other
modules may reference like any other module's `Contracts`. It holds ASP.NET Core Identity on the
`identity` schema, register/login endpoints issuing JWTs, and role seeding at startup
(`administrator`, `explorer`). `ApplicationUser` adds a profile (first name, last name, and the
value objects `BirthDate` and `City`), required at registration and changed through
`UpdateProfile`; accounts made before it have none. Its `Core` folder also holds the module's two aggregates,
each with a use-case group that follows the application-layer patterns below: `Connection`
(following between users) with `Following`, and `UserPosition` (a user's one current
position, marked by hand on a map until GPS exists) with `PositionSimulation`, open to any
signed-in user. The `Profile` group, also open to any signed-in user, reads and changes the
caller's own profile; the details live in the project itself. `Core/IdentityApi`
implements `IIdentityApi` over `UserManager`, each user carrying ID, e-mail, and the profile
(empty for an account without one): a page of users, a check
whether a user exists, finding a user by e-mail, which serves as the username, the
users for a list of IDs (unknown IDs are left out, no error), and a search for at most ten
explorers by part of the username (a blank text finds nobody). It also returns the users a user
follows (whose follow request they sent and the other accepted), the user's followers, the
mutual follows (followed users who follow back), and the user's follow suggestion (`FollowSuggestion`:
the same at most five people as on the user's screen, each with the number of mutual connections). The search reads the role
tables through `IUserReadRepository` in `Core/Users`; who counts as an explorer is decided
in one place, `Infrastructure/Users/ExplorerUsers`, shared with the search for users to follow.

Accepted follows also live in a Neo4j graph, the one place in the project with a second store,
reached only through the official `Neo4j.Driver` with plain Cypher in sessions. PostgreSQL stays
the record of every follow request; an accepted follow is copied as
`(:User {id})-[:FOLLOWS {since}]->(:User {id})`. `IdentityModuleDbContext.SaveChangesAsync`
saves to PostgreSQL first and then, through the internal `Infrastructure/Connections/FollowGraph`,
writes the follows that save accepted and deletes the accepted follows it removed; the domain
knows nothing about the graph, and the two writes share no transaction. The follower and
following lists, the follow counts, the follow suggestion and the contract read the follows from the graph and the
names from PostgreSQL. At startup `IdentityModuleInitializer` copies every accepted request
into a graph that holds no follow; with `Neo4j:RebuildOnStartup` (true in development) it first
empties the graph, so every start rebuilds it from PostgreSQL. The driver is a singleton configured from `Neo4j` in the
settings (`bolt://localhost:7687`, `neo4j`/`admin` in development). Tests share the development
Neo4j: `Identity.Tests` wipes the graph before every integration test and rebuilds it from the
seeded accepted requests; the other test projects need Neo4j running but never wipe it.
`ExplorerApiFactory` turns `Neo4j:RebuildOnStartup` off, because the test projects start the
application at the same time on the shared graph.

What matters outside it: token validation is configured in `Host.Api`; role checks are
`[Authorize(Roles = ...)]` attributes on controllers or actions. Controllers read the
caller's ID with `User.GetUserId()` from `Shared.Api` and pass it to application
services as an explicit `Guid userId` parameter. There is no ambient current-user
abstraction.

Migrations are added with `dotnet ef` (tool manifest in `.config/`), e.g.
`dotnet ef migrations add X --project Modules/Identity/Identity --startup-project Host.Api --context IdentityModuleDbContext`.
`--context` is required because `Host.Api` registers every module's `DbContext`.

## Application layer patterns

**No MediatR. No CQRS in the read-model sense.** What we keep is command/query separation
as a structuring discipline: a method either changes state and returns little, or returns
data and changes nothing. Never both.

The application layer is organized by use case, not as a mirror of the domain. Below the
application layer the code is shaped by data: aggregates own the domain, the persistence,
and the test seeds. From the application layer outward it is shaped by use cases:
application classes, controllers, and integration tests.

Related use cases form a group with its own folder and use-case-named classes:

- `<UseCaseGroup>Service` for commands. Public sealed class, no interface. Constructor
  injects `I<Aggregate>Repository` and `IUnitOfWork`. A command method loads the
  aggregate, calls a method on it, and saves once.
- `<UseCaseGroup>Queries` for reads. Public sealed class, no interface. Constructor
  injects `I<Aggregate>ReadRepository`, plus `I<Aggregate>Repository` when a read needs a
  domain-computed value, plus other modules' contracts when it composes data across
  modules. Returns DTOs, never mutates, never saves (an architecture test forbids a
  `*Queries` class from depending on `IUnitOfWork`).

Exploration, for example, has `TourAuthoring` and `TourBrowsing`. Group names often
start with the aggregate name because use cases cluster around aggregates, but a group
spanning aggregates is named after the use case alone. Controllers only ever inject
these service and queries classes; command/query separation lives one level down, in
the two repository interfaces.

**DTO placement.** A DTO is born in the use-case folder that accepts or returns it and
moves to the aggregate-named folder (`Application/Tours/`, which also holds the two
repository interfaces) only when a second group needs it — the same promotion rule as
for `Shared`, one level down.

Business rules live in the domain, not in the service. A service method that contains an
`if` about business state is a smell; move it into the aggregate.

**Interfaces.** An interface earns its place when it points a dependency arrow backwards,
or when the caller lives in a different module. Otherwise write a sealed class. Do not
create `IOrderService` next to `OrderService`; `Api` already depends on `Application`, so
there is nothing to invert and the interface hides nothing.

Interfaces that do belong, all declared in `Application` and implemented in
`Infrastructure`:

- `I<Aggregate>Repository` for the write side, returning aggregates
- `I<Aggregate>ReadRepository` for the read side, returning DTOs
- `IUnitOfWork`

Plus `I<Name>Api` in `Contracts`, implemented in `Application`.

**Repositories.** One per aggregate root, concrete and named. No `IRepository<T>`, no
`Find(Expression<Func<T, bool>>)`, no `IQueryable` crossing out of `Infrastructure`. Methods
are named after what the module actually needs and return aggregates.

**Unit of work.** `IUnitOfWork` has a single `SaveChangesAsync` method. The module's
`DbContext` implements it, which requires no code because the method is already there.
Commands call it exactly once, at the end. This is the transaction boundary.

**Read side.** `I<Aggregate>ReadRepository` is implemented in `Infrastructure` by
projecting directly to DTOs. Aggregates may also expose side-effect-free
query methods that return values derived from their own state; commands use them as guards,
and a read use case may reuse them instead of duplicating the derivation in SQL.

Deciding how to answer a request, in order:

1. Does it change state? Command: the service loads the aggregate, calls a method on it,
   saves once.
2. Is it a list or view of things to display? Query: project through the read repository.
   Never load aggregates to display them.
3. Is it a derived value one aggregate can answer from its own state? Query: load the
   aggregate through `I<Aggregate>Repository` inside the queries class, call its query
   method, wrap the value in a DTO, and do not save.

The hard rule behind all three: queries never mutate and never call `SaveChangesAsync`.
Do not write a `CanX()` next to every command speculatively; the command throwing is the
check, and the query method appears only when a real read use case asks for it.

A list query whose result can grow unbounded returns `PageResult<T>` from `Shared.Domain`
and takes `page` and `pageSize`, clamped in the queries class; a naturally small list
(an author's own tours) may stay unpaged.

**Fat service guard.** If a service passes roughly seven public methods, raise it: the
use-case group has grown too broad and should split into smaller groups.

## Validation and errors

There is no validation layer at the API. Request binding does type-shape checking and
nothing more; the domain is the sole authority on what valid means. Invariants are
enforced in aggregate constructors and methods, which throw `DomainException` (or
`NotFoundException` where a referenced thing does not exist). One platform-owned
middleware in `Host.Api` maps `DomainException` to 400, `NotFoundException` to 404, and
anything else to a logged 500, all as ProblemDetails. Services and controllers contain no
try/catch and no validation code.

## Image upload

A module that accepts images adopts the shared component; it never writes its own checks.
The controller action carries `[RequestSizeLimit(ImageUploadLimits.MaxRequestBytes)]`,
binds the `IFormFile`s, turns each into `UploadedImage` with `ImageUploadReader.ReadAsync`
and copies it into the module's own `ImageUploadDto` (file name, content, width, height).
The command service builds an `ImageFile` per image and an `ImageSelection` from them
(the constructors enforce format, size, dimensions and count), saves them through the
module's own `IImageStore` port declared in `Application`, and passes the returned
addresses to its aggregate, which keeps them as strings. The module's `Infrastructure`
implements the port by calling `ImageStore.SaveAsync(module, selection)` from
`Shared.Infrastructure`, passing the module's name, so the files land in the module's own
subfolder. Files are served as static files at `/images/<module>/<name>` by `Host.Api`.
The frontend half is the presentational component `shared/image-picker`.

A module that adopts upload also implements `IImageUsage` from `Shared.Infrastructure` in
its `Infrastructure`: `Module` is the same name it passes to `SaveAsync`, and
`GetUsedAddressesAsync()` returns every image address its aggregates keep, whatever their
status. It registers the implementation as scoped in its `AddXxxModule`. The platform's
image cleanup job (`AddImageCleanup` in `Host.Api`) periodically deletes images that no
module uses and that are older than `ImageCleanup:MinAge`, and it only touches the
subfolders of modules that registered an `IImageUsage`; a module without one keeps all of
its files.

## Chat

A module that offers a chat adopts the shared one; it never writes its own rules. The
types live in `Shared.Domain/Chats/`: `Chat` (a `ChatContext` of a module-local kind and
the context ID, `IsLocked`, `Open`, `Lock`, `Unlock`, `Write`), `Message` (its own aggregate with
`ChatId`, `AuthorId`, `Text`, `SentAt`, `IsDeleted`, `DeleteBy`; the constructor
enforces 1 to 1000 characters and is reachable only through `Chat.Write`) and
`ChatParticipant` (`UserId`, `IsPrivileged`). `Chat` also keeps its `MutedUsers` with
`Mute`, `Unmute` and `ForgetMute`. The chat knows no participants; the
embedding aggregate decides who takes part, who is privileged and when to lock.

The module's `Application` declares `IChatRepository`, `IMessageRepository` and
`IMessageReadRepository`, implemented in its `Infrastructure`. Its `DbContext` calls
`builder.ConfigureChats()` and `builder.ConfigureMessages()` from
`Shared.Infrastructure` after `HasDefaultSchema`, so the tables land in the module's own
schema with the unique index on the context, and the module adds its own migration. The
embedding aggregate (e.g. `Club`) provides a method that turns a user into a
`ChatParticipant` or rejects a non-participant. The send command loads that aggregate
and takes the participant from it, opens the chat for the context if it does not exist,
calls `Chat.Write` with the current time, saves the message (and the new chat) once and
returns the message ID. The list query rejects a non-participant through the same
aggregate, reads a `PageResult` of the newest messages through `IMessageReadRepository`,
fills the author e-mails with one `IIdentityApi.GetUsersByIdsAsync` call, and returns an
empty page when the chat does not exist. The module's controller exposes both. The
frontend half is the presentational component `shared/chat`; the page owns the form,
built with `chatMessageForm()`, and reloads the list with the periodic refresh pattern
from `frontend/AGENTS.md`.

Moderation adds three commands to the same group, each returning nothing: delete loads
the message within the chat of its own place (another chat's message is a 404), takes the
participant from the embedding aggregate and calls `Message.DeleteBy`; mute takes both
the moderator and the target as `ChatParticipant`s from the embedding aggregate and calls
`Chat.Mute`; unmute calls `Chat.Unmute`. Mute and unmute answer 404 when the chat does
not exist. The mapping hides deleted messages with a global query filter, so no
repository filters them by hand. The list query returns a chat DTO instead of a bare
page: the messages (a `PageResult`, each with whether its author may be muted), whether
the viewer is privileged and muted, `IsLocked`, and the muted users with their e-mails,
read through `IChatReadRepository`. Whether an author may be muted comes from a query
method of the embedding aggregate that answers for former participants too instead of
throwing. Every command of the module that makes a user privileged or removes them from
the place loads the place's chat and calls `Chat.ForgetMute` for that user.

## Background jobs

A module with a time-based rule (lock a team before its gathering, expire a goal) adopts the
shared mechanism in `Shared.Infrastructure/Jobs/`; it never builds its own timer or schedule.
A one-off job has a key (a kind, prefixed with the module name, and the subject ID as a
string) and a UTC time; at most one job per key waits. The module's `Application` declares
its own port (e.g. `ITeamLockScheduler`), implemented in its `Infrastructure` by calling
`JobScheduler.ScheduleAsync(kind, subjectId, runAt)` or `CancelAsync(kind, subjectId)`.
Scheduling a key that already waits moves it; cancelling a key with no waiting job is not
an error. The command calls the port before its `SaveChangesAsync`. The module's
`Infrastructure` also implements `IJobHandler` (`Kind`, `HandleAsync(subjectId)`) for each
kind and registers it as scoped in its `AddXxxModule`; the handler only calls the module's
own command, which loads the aggregate, calls a method and saves, so the rule stays in the
aggregate. A job must be safe to repeat, and the aggregate checks the current state when
running late would do harm. The platform records each job as the `ScheduledJob` aggregate
(`Shared.Domain/Jobs/`) on the `jobs` schema and retries a failed run three times, 30
seconds apart, before marking it failed. A periodic job implements `IRecurringJobHandler`
and is declared with `services.AddRecurringJob<THandler>(kind, cronSchedule)` in
`AddXxxModule`; a run that throws is only logged. Hangfire is the wake-up underneath, on
its own `hangfire` schema, and no Hangfire type appears in anything a module calls.
`Host.Api` wires it with `AddBackgroundJobs`; integration tests switch its server off
(`BackgroundJobs:RunServer`), so jobs are stored but never run there. Administrators see
the one-off jobs (waiting, succeeded in the last 7 days, failed) and retry a failed one
through `JobAdministrationController` in `Host.Api/Jobs/` (`api/platform/jobs`), backed by
`JobOverviewQueries` and `JobAdministrationService`; a manual retry gives one more attempt
and is refused while a job with the same key waits (`ManualJobRetry`). The guide with
examples and the development demo is `Shared/Shared.Infrastructure/Jobs/README.md`.

## E-mail

A module that notifies users by e-mail adopts the shared sender in
`Shared.Infrastructure/Emails/`; it never talks to a mail server itself. The module keeps its
own `EmailTemplate` (`Shared.Domain/Emails/`, a subject and a body with named placeholders
such as `{TeamName}`) in its code. Its `Application` declares a port (e.g. `ITeamNotifier`),
implemented in its `Infrastructure` by calling `EmailSender.SendAsync(recipient, template,
data)` and registered as scoped in `AddXxxModule`; the command calls the port before its
`SaveChangesAsync`. The recipient address comes from `IIdentityApi`. `SendAsync` composes
at once, so a placeholder without a value is a `DomainException` (400) and nothing is
stored; otherwise it stores an `OutgoingEmail` on the `emails` schema and schedules a
`platform-email` background job for it, so sending is retried like any job and a module's
own job that asks for an e-mail is not repeated when sending fails. Each call is a
separate e-mail. In development all mail goes to Mailpit (`Smtp` in
`appsettings.Development.json`); on the server the same section names the mail service, its
credentials and encryption. `Host.Api` wires it with `AddEmails`, and tests never send mail.
The guide with the Mailpit setup and the development demo is
`Shared/Shared.Infrastructure/Emails/README.md`.

## External service: text to speech

Exploration turns the narration of a key point into audio with Azure Speech, the first
external service the system calls over the network. The platform owns only the
configuration and this pattern; the module owns every class below, all in its own folders.

**Who does what.** The platform keeps the `AzureSpeech` section in `appsettings.json`
(`Region`, and `Key` left blank) and this text. The module declares a port in its
`Application` (e.g. `ITextToSpeech`, text in, audio bytes out) and writes in its
`Infrastructure`, in a sibling folder of `Persistence/` (e.g. `Speech/`): the real client,
the fake client, the choice between them, the audio files and their cleanup.

**The real client.** A sealed class over `HttpClient`, registered as a typed client with
`services.AddHttpClient<TClient>()` in `AddXxxModule`; `HttpClient` and `AddHttpClient`
already reach every `Infrastructure` project, so there is no new NuGet package and no
`.csproj` change. It sends one POST per text to
`https://<Region>.tts.speech.microsoft.com/cognitiveservices/v1` with the headers
`Ocp-Apim-Subscription-Key` (the key), `Content-Type: application/ssml+xml`,
`X-Microsoft-OutputFormat: audio-24khz-48kbitrate-mono-mp3` and a `User-Agent`, and a body
in SSML that names an English voice and carries the XML-escaped text. The response body is
the MP3 file (`audio/mpeg`); timing of sentences is not requested. When the key is blank
the client throws `InvalidOperationException` before sending anything, the same way
`AddImageStorage` rejects a missing folder, so the middleware answers with a logged 500.
That is not a domain rule and never a `DomainException`.

**The key.** `AzureSpeech:Key` is never in the repository, in no `appsettings*.json` and no
committed file. Whoever has it sets the environment variable `AzureSpeech__Key` before
starting the host, locally and on the server (in PowerShell,
`$env:AzureSpeech__Key = "<key>"`, then `dotnet run --project Host.Api`). There are no
user-secrets.

**The fake client.** A hand-written sealed class implementing the same port that returns a
fixed short MP3 and calls nothing. `AddXxxModule` registers the port with a factory that
reads `IHostEnvironment` and the configuration: in the `Development` environment with a
blank key it resolves the fake, otherwise the real client. Integration tests run in
`Development`, and `ExplorerApiFactory` blanks the key even where the environment variable
is set, so they and CI always get the fake and never call the
service. The one exception, `ServerStartupTests` in `Identity.Tests`, starts the application
outside `Development` but never asks for audio. A developer who sets the key gets the real
service locally. On the server, with no key, the real client is chosen and refuses, so
generation fails while the rest of the application keeps working. This fake is the module's
first test double (see Testing); it needs no mocking library.

**Limits of the free tier (F0)**, shared by the whole team on one account: 20 calls in 60
seconds, at most 10 minutes of audio per call, and 0.5 million characters a month. Only
the key owner and the server spend it, because everyone else runs the fake. A module keeps
each text well under the 10-minute limit (Exploration caps the narrated description of a
key point at 3,000 characters). A 429 answer is a refused call: the client throws and
nothing retries it automatically, neither in code nor through a background job. What a
command that stops on a refused call leaves behind is the module's design, and the author
starts the command again.

**Audio files.** The module saves the MP3 through its own port declared in `Application`
(e.g. `IAudioStore`), implemented in its `Infrastructure` on disk in a folder of its own,
never inside the `ImageStorage:Folder` that `Host.Api` serves as static files. Audio is
not public: `Host.Api` gets no static route, no folder and no change for it, and the only
way to the file is the module's own endpoint, which checks who may listen. There is no
platform size limit, because the server, not a user, produces the file (3,000 characters
give about 2 MB at 48 kbps). The platform runs no cleanup for audio; the module deletes
files that are stale or no longer used, itself.

**Serving the file.** The query that returns audio checks access the usual way (the rule
in the domain) and returns a DTO with the content (`byte[]`) and the content type, so
`Application` knows nothing of ASP.NET. The controller action is the one exception to
`ActionResult<T>` (see Controllers): it returns `Task<FileContentResult>`, carries
`[Produces("audio/mpeg")]` so the OpenAPI document is accurate, and still does three
things: bind, call the one queries method, and map the DTO with
`File(dto.Content, dto.ContentType)`. The frontend loads it through Angular `HttpClient`
as a blob, because the `authInterceptor` adds the token there, and not through
`<audio src>`, which sends no token.

## Events

There are none. Modules communicate synchronously through `I<Name>Api` in `Contracts`.
No domain events, no integration events, no in-process bus. If a real cross-module
reaction need appears mid-semester, introducing a bus is a platform-team decision at that
point, not machinery installed in advance.

A contract may expose commands as well as queries. A cross-module command runs in the
callee's own transaction, so there is no atomicity across modules. This is a known and
deliberately accepted trade-off: it keeps inter-module calls on the RPC model students
already know, and the consistency gap is planned course material mid-semester, alongside
distributed transactions. Do not introduce compensating machinery for it.

## Controllers

Attribute-routed API controllers in `<Name>.Api`, one per use-case group, marked
`[ApiController]` and routed under `api/<name>/...`. Controllers serving the same
aggregate share its route prefix (`TourAuthoringController` and `TourBrowsingController`
both route under `api/exploration/tours`) and must never declare the same verb and
route twice. Each `Api` project exposes one
`Add<Name>Controllers(this IMvcBuilder)` extension that registers its assembly as an
application part; `Host.Api` calls `AddControllers()` once and chains these. Controllers
inject the application service or the queries class directly. An action does exactly three
things: bind the request, call one application method, map the result to an HTTP response.

Actions return `ActionResult<T>`, never bare `IActionResult`: the OpenAPI document is
generated from the action signatures, so an untyped action documents nothing.
The one exception is an action that returns a file instead of a DTO: it returns
`Task<FileContentResult>` with a `[Produces]` attribute naming the content type (see
External service: text to speech).

Controllers bind and return the module's Application DTOs directly; there is no second
set of request/response types in `Api`. The Application DTO is therefore the wire
contract, and the frontend's mirrored `api/` types change in the same commit when it
changes. An Api-local record
is the exception, introduced only when the wire shape genuinely diverges from the
application shape, and it needs a reason. DTOs never move to `Contracts`, and actions
never return domain entities (the arch tests enforce the latter).

## Visibility

`Contracts` faces other modules, `Api` faces the outside world; keep the two public
surfaces separate. A module's own DTOs never belong in `Contracts` — contract types are
separate, negotiated, and deliberately minimal. A module that receives another module's
contract type maps it into its own Application DTO; a contract type never crosses the
module's HTTP API, so the frontend only ever mirrors the module's own DTOs.

`Infrastructure` types are `internal` except the `AddXxxModule` extension method. The
`DbContext`, repositories, query implementations, and EF configurations are all internal,
with `InternalsVisibleTo` for the module's test project (declared in the `.csproj`).
Domain and Application types are public because sibling projects in the same module need
them.

## Testing

xUnit with FluentAssertions, pinned to FluentAssertions 7 (the last Apache-licensed line;
do not bump to 8 without a licensing discussion). One test project per module with
`Unit/` and `Integration/` folders. Test projects are exempt from the module reference
rules; they may reference `Host.Api`, `Shared.Tests`, and other modules' test projects.

**What gets a test.** Decided before any test is written:
- Domain rules or complex algorithms with few collaborators (aggregates, domain services,
  complex local technical experts): unit tests.
- Coordination of collaborators (application services): integration tests through HTTP,
  never unit tests with mocked repositories.
- Trivial or pass-through code (properties, DTOs, mapping, repositories, unit of work,
  controllers, thin library wrappers): no test of its own.
- A class that both coordinates and holds a rule: move the rule into the domain first.

Each rule is tested once, at the lowest level where it lives. A command's integration
tests cover the success case and one rejection per layer that can reject the request
(authentication, role, application service, domain).

**What a test asserts.** Keep a test only if a plausible code change could break it;
coverage is not a goal. Assert what the caller observes (return value, state, exception
type, status code, body, stored row), never implementation details (exception messages,
private state, call order). Test through the public entry point another layer calls;
objects an aggregate creates and owns are tested through the aggregate.

**Shape.** Names are domain sentences in snake_case, with no class, method, HTTP verb, or
status code. Arrange, Act, and Assert are separated by blank lines, without comments. Act
is one call, or one HTTP request; needing two means the aggregate lacks a method,
otherwise split the test. Repeated unit-test setup goes into a private method of the test
class; variations of primitive inputs use `[Theory]`. Tests share no mutable state.

**Integration tests.** Each concern has one channel. State enters only through seeds,
restored by `Reseed` before every test. The action is the single HTTP request.
Observation goes through `Factory.CreateContext<TContext>()`, read-only, opened in a
`using` where it is needed and never reused across Act. Never prepare state through
another endpoint or by writing through a context.

**Seeds.** `Integration/Seeds/` holds one static class of named instances per aggregate
and a module class gathering them in `All`. Instances are built only through
constructors and domain methods, as linear statements without branching, helpers, or
parameters; the name states the state, and a variation is a new instance. Tests refer to
rows by instance ID. Seed instances belong to integration tests and are never mutated
outside their static constructor.

**Assertions.** Commands: assert the response, then the database. Success requires the
written consequence; a rejection that reached the application layer requires its
absence; authentication and role rejections check only the response. Counts are
relative to a count read in Arrange. Queries: HTTP only, never a literal count; derive
expectations from seed `All`, or assert shape and membership by seeded ID. Read bodies
with the base class's `JsonOptions`.

**Wiring.** One `BaseIntegrationTest.cs` per test project: factory subclass, the
`Integration` collection fixture, and the abstract base class. Integration folders
mirror the application layer's use-case groups, with `<Group>CommandTests` and
`<Group>QueryTests` side by side. Feature-module tests authenticate with
`Factory.CreateClientFor(userId, role)` and `WellKnownUsers`; only `Identity.Tests`
uses the real register and login endpoints.

A contract implementation has no HTTP endpoint, so its integration tests are the one
exception to the HTTP channel: the test resolves `I<Name>Api` from a scope of
`Factory.Services` and the single call to it is the Act, exactly as the calling module
would make it. Seeds and assertions follow the rules above.

**Test doubles.** Only for an out-of-process dependency whose effects other systems see
and that has no test instance. Never for the database or the module's own classes.

Architecture tests in `Host.Tests` use ArchUnitNET and encode the reference rules above.
The module list in `BaseArchitectureTests` is the only place they change when a module
is added.

## Conventions

- Each module wires itself through exactly two extensions, both called by `Host.Api` and
  nothing else: `AddXxxModule(IServiceCollection, IConfiguration)` in `Infrastructure`
  (which registers the module's `DbContext` on its own schema via `AddModuleDbContext`)
  and `Add<Name>Controllers(IMvcBuilder)` in `Api`.
- EF mapping configuration is one static class per aggregate, `<Aggregate>Configuration`,
  exposing a `Configure<Aggregates>(this ModelBuilder)` extension and holding one private
  method per mapped type. `OnModelCreating` calls one extension per aggregate; inner
  entities never get a configuration class of their own.
- Aggregates generate their ID in the constructor (`base(Guid.NewGuid())`), never via EF
  value generation; seed data and tests depend on IDs existing before save.
- Local development configuration (connection string with `postgres`/`admin`, dev JWT
  key) lives in `appsettings.Development.json`. Production values are deliberately blank
  in `appsettings.json`. A key to a paid or metered external service (`AzureSpeech:Key`)
  is in neither file; it comes only from an environment variable.
- The OpenAPI document is at `/openapi/v1.json`; Scalar's browsable UI is at `/scalar`
  in development.
- No C# primary constructors. Dependencies are assigned to `readonly` fields in an
  explicitly written constructor, because constructor injection in that form is the
  prior knowledge students arrive with.
- No `CancellationToken` parameters in our own code, and tokens are not forwarded to
  framework calls. They appear only where a framework interface forces them into a
  signature (e.g. `IHostedService`), where they are accepted and ignored.

## Migrations

Each module's migrations live in `<Name>.Infrastructure/Persistence/Migrations/` and are
applied by the module initializer at startup; there is no `database update` step. A
migration and the model snapshot are only ever added and removed through `dotnet ef`
(`--context <Name>DbContext`), never written, edited, or merged by hand. The steps are
in `docs/protocols/migracije-lokalni-rad.md`.

Several branches may change the same module's model at once. Before merging the target
branch into a branch that carries a migration, check whether the target branch received a
migration of the same module in the meantime. If it did, or if a merge reports a conflict
on the snapshot, do not resolve it: follow `docs/protocols/migracije-resavanje-konflikata.md`,
which removes the branch's migration, merges, and regenerates it on top. A snapshot that
merges without a conflict is not evidence that the migrations are compatible. CI rejects a
pull request whose migration was generated without a migration of the same module that is
already on the target branch.

A migration may only add. It never drops or renames a table or column that the previous
version of the application still uses, because a rollback on the public server starts the
previous version on the new schema (`docs/protocols/automatska-isporuka.md`). What is no longer
used is removed only by a later version.

## Seed data

Each module seeds its own demo data in its own `<Name>ModuleInitializer`, right after
`MigrateAsync`, only when the setting `DemoContent:Enabled` is true and only when its own
table is still empty (e.g. `!await dbContext.Tours.AnyAsync()`), so a restart duplicates and
changes nothing. The setting, not the environment, decides: it is on in
`appsettings.Development.json`, off in `appsettings.json`, and the server turns it on through
its own configuration, so demo content must be fit for real visitors. Instances are built
through aggregate constructors and methods, never by setting properties or writing SQL. An
owner or author points to a demo account from `IdentityModuleInitializer` by ID only (e.g.
`20000000-0000-0000-0000-000000000001`, the first explorer), never through a reference to
Identity. The platform never writes another module's seed data. These startup seeds are separate from the integration-test
seeds in `Integration/Seeds/`, and tests never depend on startup seed data.

Accounts depend on the environment. In `Development` the demo accounts are two administrators
and three explorers with a shared demo password. Outside it, the demo explorers have the same
IDs but no password, so they are only authors of content, and the demo administrators do not
exist. Instead, when no user is an administrator, `IdentityModuleInitializer` creates one from
`Administrator:Email` and `Administrator:Password`, which are blank in `appsettings.json` and
never in the repository; if they are missing, the password is the demo password, or the
account is refused, startup fails with the reason. Once an administrator exists, the two settings are not needed.

The backend also runs in a container (`backend/Dockerfile`, `compose.yaml` in the
repository root), started as described in the root `README.md`; it runs in the
`Development` environment, so it seeds exactly as the native run does. The public server runs
the same image in `Production` through `compose.server.yaml`; every setting that is blank in
`appsettings.json` comes from its environment variables.

## Health check

`GET /api/platform/health` in `Host.Api/Health/` is open to everyone. `HealthQueries` asks
PostgreSQL and Neo4j, each with a short timeout; the answer is 200 when both answer and 503
otherwise. The body holds only `version` and `isHealthy`; which database failed and why goes to
the log. The version is the commit passed to `backend/Dockerfile` as the build argument
`VERSION`; any other run reports `lokalna`. The automatic delivery decides by this answer whether
a new version works, so a new store the application cannot run without is added here too.

## Still open, ask before choosing

- **Mocking library.** The first test double, the text-to-speech fake, is a hand-written
  class. A library is chosen only when a test needs a double that a plain class cannot
  give.
