# Modul Identity

Modul Identity je platformski modul zadužen za registraciju korisnika, prijavu i izdavanje JWT-a (JSON Web Token). Sastoji se od tri projekta. Projekat `Identity` sadrži sam modul, projekat `Identity.Contracts` njegov kontrakt prema ostalim modulima, a projekat `Identity.Tests` njegove testove. Studenti ovaj modul koriste kroz njegove krajnje tačke i kroz kontrakt, ali ga ne menjaju i projekat `Identity` ne referenciraju iz svojih modula.

## Problem koji rešava

Skoro svaka krajnja tačka sistema mora da zna ko je prijavljeni korisnik. Podatak o korisniku je pri tome osetljiv, jer uz njega idu lozinka i uloge. Kada bi svaki modul sam vodio evidenciju korisnika, isti osetljivi podaci bi se ponavljali na više mesta i svaki tim bi morao da rešava iste bezbednosne probleme.

Zato o korisničkim nalozima brine jedan centralni modul. On proverava identitet korisnika pri prijavi i izdaje potpisan token u kome se nalaze identifikator korisnika, adresa elektronske pošte i uloge. Ostali moduli nikada ne pristupaju korisničkim nalozima. Prijavljenog korisnika poznaju samo preko vrednosti `UserId` koju kontroler čita iz tokena i prosleđuje aplikacionom sloju kao običan parametar. Kada modulu treba nešto više o korisniku, na primer adresa elektronske pošte, pita modul Identity kroz interfejs `IIdentityApi` iz projekta `Identity.Contracts`.

Posao oko tokena podeljen je na dva mesta. Modul Identity izdaje token, a projekat `Host.Api` konfiguriše proveru tokena za sve pristigle zahteve. Zahvaljujući toj podeli, funkcionalni moduli o tokenima ne znaju ništa. Njima je dovoljan atribut `[Authorize]` na kontroleru i vrednost `UserId` iz zahteva.

## Odstupanje od strukture modula

Funkcionalni moduli imaju pet projekata, po jedan za svaki sloj. Modul Identity ima jedan projekat.

Podela na pet projekata postoji da bi štitila domenska pravila i granice između timova. Logiku naloga, lozinki i uloga preuzima gotova biblioteka ASP.NET Core Identity, a jedina domenska pravila modula, ona o praćenju korisnika i o poziciji korisnika, staju u dva mala agregata. Nema ni granice između timova, jer modul u celosti pripada platformskom timu i nijedan drugi modul ga ne referencira. Pet projekata bi u ovoj situaciji bila nepotrebna apstrakcija. Izuzetak je kontrakt: on je u posebnom projektu `Identity.Contracts`, kao kod funkcionalnih modula, jer drugi moduli smeju da referenciraju kontrakt, a projekat `Identity` ne smeju. Ovaj modul ujedno prikazuje snagu modular monolit arhitekture, koja dozvoljava da pratimo različite arhitekture na nivou pojedinačnih modula.

## Elementi projekta Identity

Projekat je podeljen na tri direktorijuma koji odgovaraju slojevima funkcionalnog modula.

### Api

Sadrži klasu `IdentityController` sa dve krajnje tačke. Krajnja tačka `POST /api/identity/register` uz adresu elektronske pošte i lozinku prima ime, prezime, datum rođenja i grad stanovanja, pravi novi nalog, dodeljuje mu ulogu `explorer` i vraća token. Krajnja tačka `POST /api/identity/login` proverava adresu elektronske pošte i lozinku i vraća token. Obe krajnje tačke su javne, jer im pristupaju korisnici koji još nemaju token. Kontroler direktno koristi klasu `UserManager` iz biblioteke ASP.NET Core Identity, koja vrši ulogu aplikacionog servisa.

Klasa `FollowingController` izlaže grupu slučajeva korišćenja `Following` pod adresom `api/identity`: pretragu korisnika (`users`), zahteve za praćenje (`requests`), pratioce (`followers`) i praćene (`following`). Dostupna je samo korisnicima sa ulogom `explorer`.

Klasa `ProfileController` izlaže grupu slučajeva korišćenja `Profile` pod adresom `api/identity/profile`: `GET` vraća lične podatke prijavljenog korisnika, a `PUT` ih menja. Korisnika čita iz tokena, pa svako menja samo svoje podatke. Dostupna je svakom prijavljenom korisniku.

Klasa `PositionSimulationController` izlaže grupu slučajeva korišćenja `PositionSimulation` pod adresom `api/identity/position`: `GET` vraća poslednju sačuvanu poziciju prijavljenog korisnika, ili odgovor 204 bez sadržaja kada pozicije nema, a `PUT` je postavlja. Dostupna je svakom prijavljenom korisniku.

Sadrži i klasu koja definiše metodu `AddIdentityControllers` kojom `Host.Api` uključuje kontrolere ovog projekta, po istom obrascu kao kod funkcionalnih modula.

### Core

Sadrži klase koje opisuju korisnika i token. Klasa `ApplicationUser` predstavlja korisnika i nasleđuje gotovu klasu `IdentityUser`. Dodaje lične podatke: ime, prezime, datum rođenja i grad stanovanja. Upisuju se samo kroz konstruktor, koji ih zahteva pri registraciji, i kroz metodu `UpdateProfile`, koja odbija prazan podatak. Nalog napravljen pre ovih podataka ih nema, dok korisnik ne popuni profil. Datum rođenja je vrednosni objekat `BirthDate`, koji odbija datum posle današnjeg, a grad vrednosni objekat `City`, koji odbija prazan naziv, naziv sa ciframa i naziv duži od 100 znakova. Klasa `JwtSettings` sadrži podešavanja tokena koja se čitaju iz konfiguracije, poput ključa za potpisivanje i roka važenja. Klasa `JwtTokenFactory` od korisnika i njegovih uloga pravi potpisan token. Token nosi identifikator korisnika u polju `sub`, adresu elektronske pošte u polju `email` i po jedno polje za svaku ulogu.

Ovde su i DTO klase koje krajnje tačke primaju i vraćaju. Klase `RegisterDto` i `LoginDto` opisuju zahteve, a klasa `AccessTokenDto` odgovor sa tokenom.

Klasa `IdentityApi` implementira `IIdentityApi` preko klase `UserManager`. Za svakog korisnika vraća identifikator, adresu elektronske pošte, ime, prezime, datum rođenja i grad stanovanja; kod naloga bez ličnih podataka ta četiri polja su prazna. Vraća jednu stranu korisnika, proverava da li korisnik sa datim identifikatorom postoji, pronalazi korisnika po adresi elektronske pošte, koja u sistemu ima ulogu korisničkog imena, i za spisak identifikatora vraća te korisnike (identifikatori kojih nema se ne vraćaju, bez greške). Pronalazi i najviše deset korisnika sa ulogom `explorer` čije korisničko ime sadrži zadati tekst, bez obzira na velika i mala slova; za prazan tekst ne vraća nikoga. Za tu pretragu su potrebne tabele uloga, koje `UserManager` ne pretražuje, pa ona ide kroz interfejs `IUserReadRepository` iz direktorijuma `Users`. Lozinke, uloge i praćenje kontrakt namerno ne izlaže.

Direktorijum `Connections` sadrži agregat `Connection`, odnos dva korisnika sa unutrašnjim entitetom `FollowRequest`, i interfejse `IConnectionRepository` i `IConnectionReadRepository`. Agregat čuva pravila praćenja, a spiskovi pratilaca i praćenih se izvode iz prihvaćenih zahteva. Direktorijum `Following` je grupa slučajeva korišćenja, sa klasom `FollowingService` za komande, klasom `FollowingQueries` za upite i njihovim DTO klasama, po istom obrascu kao u funkcionalnim modulima. Direktorijum `UserPositions` sadrži agregat `UserPosition`, trenutnu poziciju jednog korisnika, sa vrednosnim objektom `Coordinates` koji odbija širinu i dužinu van opsega, i interfejse `IUserPositionRepository` i `IUserPositionReadRepository`. Direktorijum `PositionSimulation` je njegova grupa slučajeva korišćenja, sa klasama `PositionSimulationService` i `PositionSimulationQueries`. Direktorijum `Profile` je grupa slučajeva korišćenja ličnih podataka, sa klasama `ProfileService` i `ProfileQueries` i njihovim DTO klasama. Komanda učitava korisnika kroz interfejs `IUserRepository`, a upit čita podatke kroz `IUserReadRepository`, oba iz direktorijuma `Users`. Interfejs `IUnitOfWork` je ovde jer ga implementira kontekst iz `Infrastructure`.

### Infrastructure

Sadrži pristup bazi i uključivanje modula u aplikaciju. Klasa `IdentityModuleDbContext` nasleđuje gotov kontekst biblioteke ASP.NET Core Identity i smešta njegove tabele u šemu `identity`, po pravilu da svaki modul ima svoju šemu. Kontekst čuva i tabele agregata `Connection` i `UserPosition` i implementira `IUnitOfWork`. Direktorijumi `Connections` i `UserPositions` sadrže EF konfiguraciju i implementacije oba repozitorijuma svog agregata, a direktorijum `Migrations` migracije šeme. Direktorijum `Users` sadrži EF konfiguraciju ličnih podataka korisnika, `UserRepository`, `UserReadRepository` i klasu `ExplorerUsers`, jedino mesto koje određuje ko je istraživač, koje koriste i pretraga iz kontrakta i pretraga korisnika za praćenje.

Metoda `AddIdentityModule` registruje sve delove modula i jedino je mesto koje `Host.Api` poziva pored metode `AddIdentityControllers`. Klasa `IdentityModuleInitializer` se izvršava pri pokretanju aplikacije. Ona primenjuje migracije i upisuje uloge `administrator` i `explorer` ako već ne postoje, pa aplikacija posle pokretanja uvek ima spremnu šemu i uloge.

## Projekat Identity.Contracts

Sadrži interfejs `IIdentityApi` i tipove `UserSummary` i `UserSummaryPage` koje on vraća. Kao i svaki `Contracts` projekat, ne referencira nijedan drugi projekat, pa za stranu rezultata ima svoj tip umesto `PageResult` iz `Shared.Domain`. Funkcionalni modul koji ga koristi dodaje referencu na ovaj projekat u svoj `Application` i tip iz kontrakta preslikava u svoj DTO.

## Projekat Identity.Tests

Projekat sadrži jedinične testove agregata `Connection`, klase `ApplicationUser` i vrednosnih objekata `Coordinates`, `BirthDate` i `City` u direktorijumu `Unit` i integracione testove. Integracioni testovi u direktorijumu `Contracts` proveravaju `IIdentityApi` tako što ga uzmu iz kontejnera zavisnosti i pozovu direktno, kao što bi to uradio drugi modul, jer kontrakt nema krajnju tačku. Integracioni testovi registracije i prijave šalju prave HTTP zahteve tim krajnjim tačkama i proveravaju odgovore, uključujući sadržaj vraćenog tokena. Testovi grupa `Following`, `PositionSimulation` i `Profile` prijavljenog korisnika dobijaju kroz `Factory.CreateClientFor`, kao u funkcionalnim modulima. Ovo je jedini projekat koji te dve krajnje tačke testira, jer su jedino ovde one predmet testa. Testovi ostalih modula prijavljenog korisnika dobijaju direktno od test infrastrukture, bez prolaska kroz modul Identity.

Početni podaci ovog projekta imaju jednu posebnost. U funkcionalnim modulima početni podaci nastaju pozivom domenskih konstruktora. Korisnički nalog se u pravom radu pravi kroz klasu `UserManager`, koja usput računa heš lozinke i normalizovane kolone. Mehanizam za vraćanje baze na početno stanje upisuje redove direktno u bazu i taj korak zaobilazi, pa klasa `UserSeed` te vrednosti popunjava sama. Identifikator korisnika dolazi iz klase `WellKnownUsers`, tako da testovi svih modula govore o istim korisnicima.
