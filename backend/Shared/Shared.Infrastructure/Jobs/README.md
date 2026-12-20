# Pozadinski poslovi

Uputstvo za timove modula koji imaju pravilo zasnovano na vremenu: zaključavanje ekipe pred okupljanje, istek cilja, kraj popusta. Takav tim ne gradi sopstveni raspored. Zakaže posao kod platforme, a platforma u zakazanom trenutku pozove kod modula, i posle restarta servera, i tačno jednom uspešno.

## Kako mehanizam radi

Postoje dve vrste poslova.

**Jednokratni posao** ima ključ i trenutak. Ključ čine vrsta posla (na primer `social-team-lock`) i Id stvari na koju se posao odnosi (na primer Id ekipe). Za jedan ključ postoji najviše jedan posao koji čeka. Posao se pamti kao agregat `ScheduledJob` u šemi `jobs`, sa stanjem (`Waiting`, `Succeeded`, `Failed`, `Cancelled`) i spiskom neuspelih pokušaja. Kada posao pukne, mehanizam beleži grešku i vreme i pokušava ponovo posle 30 sekundi. Posle četvrtog neuspeha posao ostaje u stanju `Failed` i ne pokreće se sam ponovo.

**Periodični posao** ima vrstu i raspored (cron izraz). Izvršava se po rasporedu dok god ga modul definiše u kodu. Posle pauze servera izvrši se jednom i nastavlja po rasporedu, bez nadoknađivanja propuštenih izvršavanja. Periodični posao se ne pamti kao `ScheduledJob`: svako izvršavanje ide samo u log, a posao koji pukne se ne ponavlja do sledećeg termina.

Budilnik ispod svega je biblioteka Hangfire, sa tabelama u šemi `hangfire`. Moduli je ne vide: nijedan tip koji modul koristi ne dolazi iz nje. Tabele šeme `hangfire` ne čitajte i ne menjajte; istina o poslu je u šemi `jobs`.

Modul koristi tri stvari iz `Shared.Infrastructure/Jobs/`:

- `JobScheduler`, klasu sa metodama `ScheduleAsync(kind, subjectId, runAt)` i `CancelAsync(kind, subjectId)`,
- `IJobHandler`, interfejs koji modul implementira za svoju vrstu jednokratnog posla,
- `IRecurringJobHandler` i metodu `AddRecurringJob`, za periodični posao.

Posao je ulazna tačka u modul, kao kontroler. Rukovalac ne sadrži poslovno pravilo: poziva običnu komandu modula, koja učita agregat, pozove njegovu metodu i sačuva. Pravilo ostaje u agregatu.

## Zakazivanje

Komanda modula ne zna za `JobScheduler` direktno, jer `Application` ne referencira `Shared.Infrastructure`. Zato modul u svom `Application` deklariše port, kao kod slika (`IImageStore`), a u `Infrastructure` ga implementira pozivom `JobScheduler`.

Port u `Social.Application/TeamGatherings/ITeamLockScheduler.cs`:

```csharp
public interface ITeamLockScheduler
{
    Task ScheduleLockAsync(Guid teamId, DateTime lockAt);
    Task CancelLockAsync(Guid teamId);
}
```

Implementacija u `Social.Infrastructure/Jobs/TeamLockScheduler.cs`:

```csharp
internal sealed class TeamLockScheduler : ITeamLockScheduler
{
    public const string Kind = "social-team-lock";

    private readonly JobScheduler _jobScheduler;

    public TeamLockScheduler(JobScheduler jobScheduler)
    {
        _jobScheduler = jobScheduler;
    }

    public Task ScheduleLockAsync(Guid teamId, DateTime lockAt)
    {
        return _jobScheduler.ScheduleAsync(Kind, teamId.ToString(), lockAt);
    }

    public Task CancelLockAsync(Guid teamId)
    {
        return _jobScheduler.CancelAsync(Kind, teamId.ToString());
    }
}
```

Komanda zakazuje posao **pre** svog `SaveChangesAsync`:

```csharp
public async Task ScheduleGatheringAsync(Guid teamId, DateTime gatheringAt)
{
    var team = await _teamRepository.GetAsync(teamId);
    team.ScheduleGathering(gatheringAt);

    await _teamLockScheduler.ScheduleLockAsync(team.Id, team.LockAt);
    await _unitOfWork.SaveChangesAsync();
}
```

Redosled je namerno takav. `JobScheduler` čuva posao u svojoj šemi, u svojoj transakciji. Ako zakazivanje uspe, a čuvanje modula ne uspe, ostaje višak posla koji u svom trenutku proveri stanje i ne uradi ništa. Obrnut redosled bi mogao da ostavi izmenu modula bez zakazanog posla, a to se ne vidi i ne popravlja samo.

Vrsta posla je jedna za ceo sistem, pa počinje imenom modula (`social-team-lock`, `payment-discount-end`), da se dva tima ne sudare.

## Pomeranje

Pomeranje je ponovno zakazivanje sa istim ključem. Ako za ključ već postoji posao koji čeka, `ScheduleAsync` mu menja trenutak i ne pravi novi posao. U primeru iznad, kada se okupljanje pomeri, komanda pozove `ScheduleLockAsync` sa istim `teamId` i novim trenutkom. Višestruko zakazivanje nije greška.

## Otkazivanje

```csharp
await _teamLockScheduler.CancelLockAsync(team.Id);
await _unitOfWork.SaveChangesAsync();
```

`CancelAsync` otkazuje posao koji čeka za taj ključ. Ako takvog posla nema (već se izvršio, već je otkazan ili nikad nije ni zakazan), poziv ne javlja grešku.

## Rukovalac jednokratnog posla

Rukovalac živi u `Infrastructure` modula, implementira `IJobHandler` i poziva komandu modula. Svojstvo `Kind` je ista vrsta koju modul predaje u `ScheduleAsync`.

```csharp
internal sealed class TeamLockJobHandler : IJobHandler
{
    private readonly TeamGatheringService _teamGatheringService;

    public TeamLockJobHandler(TeamGatheringService teamGatheringService)
    {
        _teamGatheringService = teamGatheringService;
    }

    public string Kind => TeamLockScheduler.Kind;

    public Task HandleAsync(string subjectId)
    {
        return _teamGatheringService.LockTeamAsync(Guid.Parse(subjectId));
    }
}
```

Registracija u `AddSocialModule`, kao scoped, isto kao `IImageUsage`:

```csharp
services.AddScoped<ITeamLockScheduler, TeamLockScheduler>();
services.AddScoped<IJobHandler, TeamLockJobHandler>();
```

Posao nosi samo ključ, odnosno Id. Sve ostalo komanda učita u trenutku izvršavanja, jer se stanje do tada moglo promeniti.

## Periodični posao

Klasa u `Infrastructure` modula implementira `IRecurringJobHandler` i, kao i rukovalac, samo poziva komandu modula:

```csharp
internal sealed class ExpiredGoalsJob : IRecurringJobHandler
{
    private readonly GoalLifecycleService _goalLifecycleService;

    public ExpiredGoalsJob(GoalLifecycleService goalLifecycleService)
    {
        _goalLifecycleService = goalLifecycleService;
    }

    public Task RunAsync()
    {
        return _goalLifecycleService.ExpireOverdueGoalsAsync(DateTime.UtcNow);
    }
}
```

Modul ga definiše u svom `AddXxxModule`, sa vrstom i cron rasporedom u UTC-u (ovde svakog dana u 03:00):

```csharp
services.AddRecurringJob<ExpiredGoalsJob>("social-expired-goals", "0 3 * * *");
```

Pri pokretanju servera platforma upiše raspored svakog definisanog posla. Kada se raspored promeni u kodu, važi novi. Kada se poziv `AddRecurringJob` ukloni iz koda, posao prestaje da se izvršava.

## Dva pravila za svaki posao

**Posao mora biti bezbedan za ponavljanje.** Mehanizam garantuje da se uspešan posao ne izvršava ponovo, ali posao koji pukne na pola ponovo se pokreće od početka, a periodični posao se pokreće iznova po rasporedu. Komanda koju posao poziva zato mora da podnese da je pozvana još jednom: zaključavanje već zaključane ekipe ne radi ništa i ne baca grešku, a istekli ciljevi se biraju po stanju, pa se cilj koji je već istekao ne obrađuje ponovo.

**Posao sam proverava trenutno stanje kada mu kašnjenje šteti.** Posao se ne izvršava u sekundu tačno: server je možda bio ugašen, a neuspeli pokušaj se ponavlja tek posle 30 sekundi. Kada bi kasno izvršavanje napravilo štetu, agregat to proverava. Primer: ako je okupljanje ekipe već prošlo, kada posao za zaključavanje konačno stigne, nema više šta da se zaključava, pa metoda agregata ne radi ništa:

```csharp
public void LockBeforeGathering(DateTime now)
{
    if (IsLocked || GatheringAt <= now)
    {
        return;
    }

    IsLocked = true;
}
```

Provera je u agregatu, ne u rukovaocu, jer je to poslovno pravilo.

## Vreme je u UTC-u

Svi trenuci koje platforma prima i čuva su u UTC-u (`DateTime` sa `Kind = Utc`, na primer `DateTime.UtcNow` ili vrednost iz JSON-a koja se završava sa `Z`). Vremenska zona nije posao platforme: stranica modula pretvara lokalno vreme korisnika u UTC pre slanja. Isto važi za cron raspored periodičnog posla.

## Testovi

U integracionim testovima server budilnika ne radi (`BackgroundJobs:RunServer` je `false` u `ExplorerApiFactory`). Komanda modula i dalje zakazuje posao i on se upisuje u bazu, ali se nikad ne izvršava, pa test komande ne zavisi od vremena. Rukovalac posla nema svoj test, jer samo poziva komandu, a komanda ima svoje testove.

## Pregled poslova za administratora

Administrator vidi jednokratne poslove i sam ponovo pokreće neuspešan posao, u svakom okruženju, preko kontrolera `JobAdministrationController` pod adresom `api/platform/jobs`, dostupnog samo ulozi `administrator`:

- `GET /api/platform/jobs?group=Waiting|Succeeded|Failed&page=1&pageSize=20` vraća stranicu poslova jedne grupe; izvršeni poslovi se vide 7 dana posle završetka,
- `GET /api/platform/jobs/{id}` vraća posao sa svim neuspelim pokušajima (vreme i greška),
- `POST /api/platform/jobs/{id}/retry` ponovo pokreće neuspešan posao odmah.

Ručno pokretanje daje jedan nov pokušaj: posao zadržava ranije pokušaje, pa ga sledeći neuspeh odmah vraća u stanje `Failed`. Posao čiji ključ u međuvremenu ima nov posao koji čeka ne može se ručno pokrenuti. Periodični poslovi nisu u pregledu.

## Demo u razvoju

Kada server radi u okruženju `Development`, postoji demo kontroler pod adresom `api/platform/jobs/demo`, dostupan samo ulozi `administrator`:

- `POST /api/platform/jobs/demo/{subjectId}?runAt=...` zakazuje demo posao koji uspeva,
- `POST /api/platform/jobs/demo/{subjectId}/failing?runAt=...` zakazuje demo posao koji uvek puca,
- `DELETE /api/platform/jobs/demo/{subjectId}` otkazuje demo posao koji uspeva.

Postupak:

1. Pokrenite server i otvorite Scalar na `/scalar`.
2. Prijavite se kao administrator preko `POST /api/identity/login` i dobijeni token unesite kao Bearer token.
3. Zakažite demo posao sa `runAt` za minut u UTC-u, na primer `2026-12-08T10:01:00Z`. Odgovor stiže odmah (204), a u zakazano vreme se u konzoli servera pojave redovi `Demo job <subjectId> ran` i `Job platform-demo/<subjectId>, attempt 1: succeeded.`
4. Zakažite isti `subjectId` dvaput sa različitim trenucima: izvršenje se u logu pojavi samo jednom, u novom trenutku.
5. Zakažite posao, pa ga otkažite: izvršenje se ne pojavi.
6. Zakažite posao koji puca: u logu se vide četiri pokušaja sa greškom, u razmaku od 30 sekundi, a poslednji javlja da je posao neuspešan (`failed for good`).
7. Zakažite posao, ugasite server pre zakazanog trenutka i upalite ga posle njega: posao se izvrši odmah po pokretanju.
8. Periodični demo posao se javlja svakih pet minuta redom `Demo recurring job ran`.

Ishod svakog posla se vidi i u bazi, u tabelama `jobs."ScheduledJobs"` i `jobs."ScheduledJobAttempts"`. Budilnik proverava zakazane poslove na nekoliko sekundi, pa izvršenje može da kasni do petnaestak sekundi za zakazanim trenutkom.
