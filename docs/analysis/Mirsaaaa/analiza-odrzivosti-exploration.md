# Analiza lakoće održavanja serverskog modula Exploration

Konverzacija sa agentom (Claude Code). Prikazane su poruke korisnika i odgovori agenta.
Pozivi alata (čitanje koda, testova i git istorije) su izostavljeni. Testovi nisu pokretani i kod nije mijenjan.

## Potez 1

### Korisnik

Želim da sprovedemo analizu lakoće održavanja serverske ili klijentske aplikacije u ovom rešenju.

Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.

### Agent

**Glavni savet: ne traži „analizu kvaliteta“, nego pitaj koliko će koštati sledeća izmena.** Baza znanja nema lekciju o analizi održivosti produkcionog koda, već samo o delovima: granicama, testovima i rasporedu logike.

Van baze znanja: održivo je ono što se lako pronađe, razume, izmeni i proveri. Zato analizu vodi kroz 3–4 realne izmene, npr. „tura dobija nov uslov za objavu“, „ključna tačka traži odigranu igru“, „Payment prodaje paket“. Za svaku se prati koliko fajlova, modula i timova dodiruje.

Van baze znanja: ovo su ose koje ima smisla gledati (granice, raspored logike i testove delom pokrivaju lekcije):

| Šta | Pitanje | Na šta paziti ovde |
|---|---|---|
| **Širenje izmene** | Koliko mesta menja jedan zahtev? | Scenariji gore, preko slojeva i oba nivoa |
| **Granice modula** | Zavisi li modul od tuđih pretpostavki? | Preširoki `Contracts`, implicitne veze kroz značenje podataka. Zabranjene reference već hvataju [arhitektonski testovi](../../../docs/knowledge-base/server/3-modularni-monolit/3-arhitektonski-testovi.md) i ESLint |
| **Raspored logike** | Jesu li pravila na svom mestu? | Pravilo u servisu, kontroleru ili komponenti umesto u domenu ([hibridne klase](../../../docs/knowledge-base/testovi/3-mapa-testiranja-serverskih-komponenti.md)) |
| **Žarišta** | Šta je i složeno i često menjano? | [TourReadRepository.cs](../../../backend/Modules/Exploration/Exploration.Infrastructure/Persistence/Tours/TourReadRepository.cs): 319 linija, 16 izmena od juna |
| **Doslednost i dupliranje** | Rešava li se isti problem isto? | Odstupanja među modulima i pravilo zapisano na dva mesta |
| **Testovi kao mreža** | Da li bi izmena bila uhvaćena? | Nepokrivena pravila; testovi koji padaju na refaktorisanje ([kvalitet testa](../../../docs/knowledge-base/testovi/2-aspekti-kvaliteta-testa.md)) |

**Gde bi pažnja lako otišla pogrešno**
- Opšta lista „code smell“ primedbi o imenima i stilu.
- Brojke same za sebe. Dug fajl koji se ne menja nije problem, a migracije ne treba ni brojati.
- Slična struktura među modulima proglašena dupliranjem, iako je ovde namerna.
- Predlog novih slojeva na klijentu, što pravila projekta izričito odbijaju.
- Mešanje sa bezbednošću, performansama i bagovima, koji su zasebne analize.

**Kako da izgleda nalaz:** mesto u kodu, dokaz, **koju izmenu poskupljuje**, najmanja popravka i prioritet. Ako ne možemo da navedemo izmenu koju poskupljuje, to nije nalaz.

**Moja preporuka za obim:** server, i to prvo jedan feature modul. Tamo je najviše domenske logike, a klijent je namerno jednostavan. Identity bih ostavio po strani, jer nije feature modul i drugačije je složen.

## Potez 2

### Korisnik

Server, jedan modul
Prolazim scenarije izmene kroz jedan modul; napiši koji

### Agent

Uzet je modul **Exploration**, jer su sve tvoje izmene u feature modulima u njemu. **Modul je u dobrom stanju**: domenska pravila su uglavnom u domenu, a problemi su na mestima gde je isto znanje zapisano više puta.

#### Nalazi, po prioritetu

**1. Pravilo „besplatna ili kupljena tura“ zapisano je tri puta**
- **Dokaz:** [TourExecutionStarter.cs:12](../../../backend/Modules/Exploration/Exploration.Domain/TourExecutions/TourExecutionStarter.cs#L12), [TourProgress.cs:15](../../../backend/Modules/Exploration/Exploration.Domain/TourExecutions/TourProgress.cs#L15) i [TourReviewer.cs:38](../../../backend/Modules/Exploration/Exploration.Domain/Reviews/TourReviewer.cs#L38). Social ima i četvrtu verziju.
- **Poskupljuje:** nov razlog pristupa koji ne ide kroz Payment, npr. „besplatno za članove kluba“.
- **Popravka:** jedna metoda na `Tour`, koju koriste sva tri mesta. Mala izmena, a postojeći testovi pokrivaju sva tri.

**2. Uslov za naraciju pri ponovnoj aktivaciji nije testiran**
- **Dokaz:** servis mora sam da pozove `EnsureReadyForPublishing` i pre objave i pre ponovne aktivacije ([TourAuthoringService.cs:81](../../../backend/Modules/Exploration/Exploration.Application/TourAuthoring/TourAuthoringService.cs#L81)). Test postoji samo za objavu.
- **Poskupljuje:** preradu objavljivanja, jer se taj poziv može obrisati, a da nijedan test ne padne.
- **Popravka:** jedan integracioni test.

**3. Kriterijumi pretrage navedeni su na tri mesta**
- **Dokaz:** `TourSearchDto`, `RecordLocationSearchDto` i `LocationSearch`.
- **Poskupljuje:** nov filter. Ako se doda samo u prvi, pretraga radi, a analitika ga tiho ne beleži.
- **Popravka:** za sada komentar koji upućuje na ostala dva mesta.

**4. Payment sam zaključuje da li je tura na prodaju**
- **Dokaz:** uslov `IsPublished && IsFree == false` ponovljen je četiri puta, jer kontrakt daje samo sirove podatke.
- **Poskupljuje:** promenu modela cene ili statusa ture.
- **Popravka:** menja `Contracts`, pa je to dogovor sa Payment timom.

#### Šta ne bih dirao
- **Nov način kupovine:** Payment ga rešava unutar `HasPurchasedAsync`, pa Exploration ne mora da zna za njega.
- **Novo polje ture:** dodavanje preporučene veličine grupe (`bc9b21b`) dotaklo je 24 fajla, od toga 10 produkcionih na serveru. To je uglavnom očekivana cena slojeva.
- **Nova igra kao uslov za ključnu tačku:** pravilo ima jasno mesto u `TourProgress`, ali `Games.Contracts` je prazan, pa prvo treba dogovor sa Games timom.
- **`TourReadRepository`:** velik je i često menjan, ali čitljiv. Podela bi odstupila od ustaljenog obrasca.

**Usput, ovo nije pitanje održivosti:** turista koji usred ture izgubi pristup više ne osvaja tačke, ali i dalje može da sluša snimke. Proveri sa timom da li je to namerno.

**Obuhvat:** čitani su domen, servisi, upiti i glavni repozitorijum za ture. EF konfiguracije, ostale repozitorijume i klijent nisam detaljno gledao.

## Potez 3

### Korisnik

Sta kaze tekst zadatka, da li trebas da radis izmjene ili samo da odradis analizu?

*Nalijepljen tekst zadatka:*

> Analiza kvaliteta softvera uz agente
> Cilj zadatka je da isprobaš rad sa agentskom tehnologijom van standardnog zahtevi/dizajn/implementacija ciklusa.
> Biraš jednu vrstu analize koju sprovodiš nad svojim repozitorijumom:
>
> * Upotrebljivost korisničkog interfejsa
> * Performanse serverske ili klijentske aplikacije
> * Lakoća održavanja serverske ili klijentske aplikacije
> * Efektivnost automatskih testova da pronađu regresije
> * Bezbednost kompletne aplikacije
>
> Za rešavanje zadatka je potrebno izdvojiti okvirno jedan fokusiran sat da se sprovede sledeći algoritam:
>
> 1. Kažeš agentu da želiš da sprovedeš određenu analizu i tražiš od njega da ti pomogne da preciziraš kakav oblik analize da sprovedeš. Za to te može služiti prompt poput:
>
>
> ```none
> Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.
>
> Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
> Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.
> ```
>
> 2. Po potrebi tražiš dodatna objašnjenja i primere (npr. kroz `/btw`) da razumeš sve što treba. Zatim tražiš da se analiza pokrene za date kriterijume, gde pored identifikovanih problema tražiš i predlog rešenja.
> 3. Kada dobiješ rezultate analize, uhvati se problema koji te najviše interesuje i traži da ti agent detaljnije objasni šta je problem i kako bi rešenje izgledalo. Ovo možeš realizovati kroz više razmena i slobodno usmeri konverzaciju sa svojim idejama vezanim za problem i moguće rešenje.
>
> Na odbrani ćeš asistentu u tri minuta objasniti:
>
> 1. Kakvu si analizu sproveo.
> 2. Šta je bio problem na koji si se fokusirao u koraku 3.
> 3. Šta je rešenje tog problema.

*Nalijepljen tekst zadatka:*

> Šta tražimo u tvom rešenju?
> A. Analiza sprovedena kroz bar tri poteza/ 2 boda
> Na kraju razmene instruiraj agenta da sačuva rezultate analize koristeći sledeći prompt:
>
> ```none
> Sačuvaj kao markdown dokument ovu konverzaciju u direktorijum `docs/analysis/MOJ-GITHUB-UNAME`. Ako je usput generisan interesantan propratni sadržaj (npr. prototipovi ili skripte za analizu), sačuvaj njih odvojeno.
>
> Na kraju formiraj commit na grani analysis/MOJ-GITHUB-UNAME i uradi push. Zatim ispiši ovde u konzolu punu adresu commita na centralnom repozitorijumu. Primer: https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12
> ```
>
> U nastavku navedi link do commita na GitHubu koji uključuje naziv repozitorijuma i heš kod commita. Primer: `https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12`.

### Agent

**Samo analiza. Tekst zadatka ne traži izmjene koda.** Traži tri koraka:

1. Precizirati kakva se analiza radi. *(urađeno)*
2. Pokrenuti je, uz identifikovane probleme i **prijedloge** rješenja. *(urađeno)*
3. Izabrati jedan problem i kroz razgovor razjasniti šta je problem i **kako bi rješenje izgledalo**. *(slijedi)*

Na kraju tražiš da sačuvam razgovor u `docs/analysis/<tvoj-github-username>`, napravim commit na grani `analysis/<tvoj-github-username>` i uradim push, pa predaš link na commit. Prototipovi i skripte se pominju samo kao propratni sadržaj, „ako je usput generisan“.

Zato dugme „Popravi 1 i 2“, koje sam ranije ponudio, ide preko onoga što zadatak traži. Ništa nisam mijenjao, a taj prompt za čuvanje i push neću pokretati dok ga ne zatražiš.

**Za korak 3 predlažem nalaz 1** (pravilo „besplatna ili kupljena tura“ na tri mjesta). Lako se objasni u tri minute na odbrani: isto znanje je na tri mjesta, promjena pristupa traži tri izmjene, a rješenje je jedna metoda na `Tour`. Ako ti odgovara, napiši „objasni nalaz 1“, pa prolazimo kroz problem, skicu rješenja i njegove mane.

## Potez 4

### Korisnik

objasni nalaz 1

### Agent

#### Problem

Isto pravilo, „turi se može pristupiti ako je besplatna ili kupljena“, napisano je na tri mjesta:

```cs
// TourExecutionStarter: pokretanje ture
if (tour.Price?.IsFree != true && !hasPurchased)

// TourProgress: osvajanje ključne tačke
if (tour.Price?.IsFree != true && !hasPurchased)

// TourReviewer: pisanje recenzije
if (tour.Price?.IsFree != true && !hasPurchased && executions.Count == 0)
```

Fajlovi: [TourExecutionStarter.cs:12](../../../backend/Modules/Exploration/Exploration.Domain/TourExecutions/TourExecutionStarter.cs#L12), [TourProgress.cs:15](../../../backend/Modules/Exploration/Exploration.Domain/TourExecutions/TourProgress.cs#L15), [TourReviewer.cs:38](../../../backend/Modules/Exploration/Exploration.Domain/Reviews/TourReviewer.cs#L38).

**Danas sve radi ispravno.** Problem nastaje tek pri izmjeni. Zamisli nov zahtjev: „autor smije proći svoju turu bez kupovine“. Treba izmijeniti sva tri mjesta. Ako se zaboravi `TourProgress`, autor pokrene turu, ali mu se nijedna tačka ne računa. Kompajler to ne prijavljuje.

#### Rješenje

Pravilo dobija jedno mjesto, na turi, jer zavisi od njene cijene:

```cs
// Tour.cs
public bool IsAccessible(bool hasPurchased)
{
    return Price?.IsFree == true || hasPurchased;
}
```

```cs
// TourExecutionStarter i TourProgress
if (!tour.IsAccessible(hasPurchased))

// TourReviewer
if (!tour.IsAccessible(hasPurchased) && executions.Count == 0)
```

- **Ponašanje ostaje isto**, pa postojeći testovi treba da prođu bez izmjena. Nisam ih pokretao.
- **`executions.Count == 0` ostaje u `TourReviewer`.** To je posebno pravilo: ranija sesija dokazuje pristup i kad kupovina prestane da važi.
- **Poruke o grešci ostaju različite**, jer svako mjesto korisniku govori nešto drugo.
- **Obrazac već postoji u projektu:** agregat smije imati metodu bez sporednih efekata koju drugi koriste kao provjeru.

Ako pravilo za autora stigne, metoda dobija parametar `userId`, a kompajler tada pokaže sve pozive koje treba dopuniti.

#### Mane

- Dobitak je skroman: radi se o tri reda, pa se može braniti i stav da ih ne treba dirati.
- Social ima svoju verziju (`isTourFree || hasPurchased`). Ova metoda je ne rješava, jer Social ne smije koristiti domen Explorationa. Za to bi trebala izmjena kontrakta i dogovor timova.

Zašto se kopije pravila vremenom raziđu objašnjava [lekcija o taktičkim obrascima](../../../docs/knowledge-base/server/2-arhitektura-modula/1-domenski-sloj/1-takticki-obrasci.md).

**Pitanje za tebe, koje može doći i na odbrani:** zašto `IsAccessible` prima `hasPurchased` kao parametar, umjesto da `Tour` sam pita Payment?

## Potez 5

### Korisnik

jer domen ne smije zavisiti od drugog modula

### Agent

**Tačno.** Samo preciznije: modul smije zavisiti od `Contracts` drugog modula, ali to ne smije njegov **domenski sloj**, koji po pravilima projekta zavisi jedino od `Shared.Domain`. Zato aplikacioni servis pita `IPaymentApi`, a domenu preda samo odgovor kao `bool`.

Drugi razlog je testiranje. S parametrom `bool` pravilo se provjerava jediničnim testom, bez baze i bez Paymenta. Kad bi `Tour` sam pitao Payment, imao bi i pravilo i saradnika, a to je [hibridna klasa](../../../docs/knowledge-base/testovi/3-mapa-testiranja-serverskih-komponenti.md), koju je teško testirati.

#### Za odbranu, u tri rečenice

1. **Analiza:** lakoća održavanja serverskog modula Exploration, kroz pitanje koje realne izmjene bi bile skupe ili rizične.
2. **Problem:** pravilo o pristupu turi zapisano je na tri mjesta, pa izmjena može lako promašiti jedno, a kompajler to ne prijavi.
3. **Rješenje:** metoda `IsAccessible(bool hasPurchased)` na `Tour`, koju koriste sva tri mjesta, dok dodatni uslov za recenziju ostaje u `TourReviewer`.

Time su prošla sva tri koraka iz zadatka. Ako nemaš dodatnih pitanja, pošalji prompt za čuvanje iz teksta zadatka, sa svojim GitHub korisničkim imenom umjesto `MOJ-GITHUB-UNAME`. U gitu se potpisuješ kao `Mirsaaaa`, ali provjeri da li ti je to i ime na GitHubu.
