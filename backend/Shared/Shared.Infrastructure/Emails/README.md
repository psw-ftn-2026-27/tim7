# Slanje mejlova

Uputstvo za timove modula koji korisnicima šalju obaveštenja, na primer članovima ekipe o vremenu okupljanja. Modul ne zna ništa o mail serveru: zatraži slanje kod platforme, poziv se odmah vrati, a mejl se šalje u pozadini.

## Kako mehanizam radi

Modul koristi dve stvari iz platforme:

- `EmailTemplate` iz `Shared.Domain/Emails/`, šablon naslova i teksta sa imenovanim mestima,
- `EmailSender` iz `Shared.Infrastructure/Emails/`, klasu sa metodom `SendAsync(recipient, template, data)`.

`SendAsync` odmah sastavi naslov i tekst iz šablona i podataka. Ako šablon traži podatak koji nije prosleđen, poziv baca `DomainException` i ništa se ne čuva, pa korisnik odmah dobija odgovor 400. Inače platforma sačuva mejl kao agregat `OutgoingEmail` u šemi `emails`, sa stanjem `Waiting`, i zakaže pozadinski posao vrste `platform-email` čiji je `subjectId` Id mejla.

Posao slanja je običan pozadinski posao (vidi `../Jobs/README.md`), pa za njega važe ista pravila: kada mail server ne odgovori, pokušaj se beleži i ponavlja posle 30 sekundi, a posle četvrtog neuspeha posao ostaje `Failed`. Poslat mejl dobija stanje `Sent` i vreme slanja, i ponovljen pokušaj ga ne šalje drugi put. Mejl se ne briše posle slanja.

## Šablon

Šablon pripada modulu koji šalje mejl i živi u njegovom kodu, na primer kao statičko polje u klasi koja šalje. Imenovano mesto je ime u vitičastim zagradama, a isto mesto sme da se ponovi:

```csharp
private static readonly EmailTemplate GatheringTemplate = new(
    "Okupljanje ekipe {TeamName}",
    "Zdravo,\n\nekipa {TeamName} se okuplja {GatheringAt}.\n\nVidimo se!");
```

Podaci su rečnik u kome je ključ ime mesta, a vrednost tekst koji se ubacuje. Tekst mejla je običan tekst, ne HTML. Vreme pretvorite u tekst pre slanja, u obliku koji korisnik razume.

## Slanje iz komande modula

Komanda modula ne zna za `EmailSender` direktno, jer `Application` ne referencira `Shared.Infrastructure`. Zato modul u svom `Application` deklariše port, kao za slike i za poslove, a u `Infrastructure` ga implementira pozivom `EmailSender`.

Port u `Social.Application/TeamGatherings/ITeamNotifier.cs`:

```csharp
public interface ITeamNotifier
{
    Task NotifyGatheringAsync(string recipient, string teamName, DateTime gatheringAt);
}
```

Implementacija u `Social.Infrastructure/Emails/TeamNotifier.cs`:

```csharp
internal sealed class TeamNotifier : ITeamNotifier
{
    private static readonly EmailTemplate GatheringTemplate = new(
        "Okupljanje ekipe {TeamName}",
        "Zdravo,\n\nekipa {TeamName} se okuplja {GatheringAt}.\n\nVidimo se!");

    private readonly EmailSender _emailSender;

    public TeamNotifier(EmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public Task NotifyGatheringAsync(string recipient, string teamName, DateTime gatheringAt)
    {
        var data = new Dictionary<string, string>
        {
            ["TeamName"] = teamName,
            ["GatheringAt"] = gatheringAt.ToString("dd.MM.yyyy. HH:mm") + " UTC"
        };
        return _emailSender.SendAsync(recipient, GatheringTemplate, data);
    }
}
```

Registracija u `AddSocialModule`, kao scoped:

```csharp
services.AddScoped<ITeamNotifier, TeamNotifier>();
```

Komanda poziva port **pre** svog `SaveChangesAsync`, iz istog razloga kao kod zakazivanja posla: platforma čuva mejl i posao u svojoj šemi, u svojoj transakciji. Ako slanje bude zatraženo, a čuvanje modula ne uspe, korisnik dobija grešku i mejl ipak ode; obrnut redosled bi mogao da sačuva izmenu modula bez mejla, a to se ne vidi.

```csharp
public async Task ScheduleGatheringAsync(Guid teamId, DateTime gatheringAt)
{
    var team = await _teamRepository.GetAsync(teamId);
    team.ScheduleGathering(gatheringAt);

    var members = await _identityApi.GetUsersByIdsAsync(team.MemberIds.ToList());
    foreach (var member in members)
    {
        await _teamNotifier.NotifyGatheringAsync(member.Email, team.Name, team.GatheringAt);
    }
    await _unitOfWork.SaveChangesAsync();
}
```

Ko dobija obaveštenje odlučuje agregat (`MemberIds`); servis samo svakom članu zatraži isti mejl.

Svaki poziv `SendAsync` je zaseban mejl i zaseban posao. Platforma ne prepoznaje dvostruki zahtev; modul sprečava dvostruko slanje tako što ga ne traži dvaput.

## Adresa primaoca

Modul čuva samo Id korisnika. Adresu dobija od `IIdentityApi` iz `Identity.Contracts`: e-mail korisnika je isto što i njegovo korisničko ime, pa je nosi svaki `UserSummary` u svojstvu `Email`. Za spisak Id-jeva pozovite `GetUsersByIdsAsync` jednom, a ne po jednom za svakog korisnika. Adresa se ne proverava pri slanju, jer je to adresa kojom se korisnik prijavljuje.

## Slanje iz pozadinskog posla

Rukovalac posla modula poziva komandu modula, a komanda poziva isti port. `SendAsync` ne šalje mejl u tom trenutku, nego zakazuje zaseban posao slanja. Zato pad mail servera ne ponavlja posao modula, nego samo posao slanja, a posao modula uspe čim je slanje zatraženo.

## Testovi

Testovi ne šalju mejl. U integracionim testovima budilnik poslova ne radi, pa komanda modula sačuva mejl i zakaže posao slanja, ali se posao nikad ne izvršava. Test komande može da proveri da je mejl zatražen tako što pročita poslove vrste `platform-email`, ali to nije obavezno: sastavljanje i čuvanje mejla već imaju testove platforme. Pravo slanje se proverava ručno, kroz Mailpit.

## Mailpit: testni mail server

U lokalnom razvoju svi mejlovi idu na Mailpit (`Smtp` u `appsettings.Development.json`: `localhost`, port `1025`). Mailpit prima svaki mejl i nijedan ne prosleđuje dalje, pa nijedan ne stiže do pravog primaoca. Instalira se bez Dockera, kao i PostgreSQL:

1. Na stranici izdanja projekta Mailpit na GitHub-u (`https://github.com/axllent/mailpit/releases`) preuzmite arhivu za Windows (`mailpit-windows-amd64.zip`).
2. Raspakujte je u neku fasciklu, na primer `C:\Tools\mailpit`.
3. Pokrenite `mailpit.exe` iz te fascikle (dvoklikom ili iz terminala). Dok prozor radi, Mailpit prima mejlove na SMTP portu `1025`.
4. Primljene mejlove pregledajte u internet čitaču na `http://localhost:8025`.

Ako Mailpit ne radi, slanje puca, a posao se ponavlja kao svaki drugi. Kada ga upalite pre četvrtog pokušaja, mejl stigne.

## Slanje sa servera

Na serveru mejlove šalje spoljni servis za slanje. Podaci se zadaju promenljivama okruženja i nikad se ne upisuju u repozitorijum:

| Podešavanje | Promenljiva okruženja | Vrednost |
|---|---|---|
| `Smtp:Host` | `Smtp__Host` | adresa servisa |
| `Smtp:Port` | `Smtp__Port` | port servisa, najčešće `587` |
| `Smtp:Sender` | `Smtp__Sender` | adresa pošiljaoca koju servis dozvoljava |
| `Smtp:Username` | `Smtp__Username` | korisničko ime; kada je prazno, klijent se ne prijavljuje |
| `Smtp:Password` | `Smtp__Password` | lozinka ili ključ servisa |
| `Smtp:EnableSsl` | `Smtp__EnableSsl` | `true` za šifrovanu konekciju, inače `false` |

Kada je zadato korisničko ime, uključite i `Smtp:EnableSsl`, jer se inače lozinka šalje nešifrovano. Klijent podržava samo STARTTLS, pa port `465`, na kome je konekcija šifrovana od početka, ne radi. Mailpit ne traži ni prijavu ni šifrovanje, pa u lokalnom razvoju ova podešavanja ostaju prazna.

## Demo u razvoju

Kada server radi u okruženju `Development`, postoji demo operacija `POST /api/platform/emails/demo`, dostupna samo ulozi `administrator`. Prima `recipient`, `teamName` i `gatheringAt` iz upita i šalje mejl iz demo šablona koji traži `{TeamName}` i `{GatheringAt}`. U podatke ulaze samo prosleđene vrednosti.

1. Pokrenite Mailpit i server, i otvorite Scalar na `/scalar`.
2. Prijavite se kao administrator preko `POST /api/identity/login` i dobijeni token unesite kao Bearer token.
3. Pošaljite demo mejl sa sva tri podatka: odgovor stiže odmah (204), a za nekoliko sekundi u Mailpitu se pojavi mejl sa ubačenim nazivom ekipe i vremenom okupljanja. U konzoli servera se vidi `Job platform-email/<Id mejla>, attempt 1: succeeded.`
4. Pošaljite demo mejl bez `gatheringAt`: odmah stiže odgovor 400, a mejl se ne čuva i posao se ne zakazuje.
5. Ugasite Mailpit i pošaljite demo mejl: u konzoli se vide neuspeli pokušaji u razmaku od 30 sekundi. Ako Mailpit upalite pre četvrtog pokušaja, mejl stigne; ako ne, posao javlja `failed for good`.

Stanje mejlova se vidi u tabeli `emails."OutgoingEmails"`, a stanje poslova slanja u `jobs."ScheduledJobs"`.
