# Razgovor

Doslovan tekst poruka. Izlazi alata nisu uključeni; pozivi alata su navedeni samo opisom.

# Korisnik

imam ovaj zadatak



Analiza kvaliteta softvera uz agente
Cilj zadatka je da isprobaš rad sa agentskom tehnologijom van standardnog zahtevi/dizajn/implementacija ciklusa.

Biraš jednu vrstu analize koju sprovodiš nad svojim repozitorijumom:

Upotrebljivost korisničkog interfejsa
Performanse serverske ili klijentske aplikacije
Lakoća održavanja serverske ili klijentske aplikacije
Efektivnost automatskih testova da pronađu regresije
Bezbednost kompletne aplikacije
Za rešavanje zadatka je potrebno izdvojiti okvirno jedan fokusiran sat da se sprovede sledeći algoritam:

Kažeš agentu da želiš da sprovedeš određenu analizu i tražiš od njega da ti pomogne da preciziraš kakav oblik analize da sprovedeš. Za to te može služiti prompt poput:
Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.

Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.
Po potrebi tražiš dodatna objašnjenja i primere (npr. kroz /btw) da razumeš sve što treba. Zatim tražiš da se analiza pokrene za date kriterijume, gde pored identifikovanih problema tražiš i predlog rešenja.
Kada dobiješ rezultate analize, uhvati se problema koji te najviše interesuje i traži da ti agent detaljnije objasni šta je problem i kako bi rešenje izgledalo. Ovo možeš realizovati kroz više razmena i slobodno usmeri konverzaciju sa svojim idejama vezanim za problem i moguće rešenje.
Na odbrani ćeš asistentu u tri minuta objasniti:

Kakvu si analizu sproveo.
Šta je bio problem na koji si se fokusirao u koraku 3.
Šta je rešenje tog problema.

# Agent

Pre nego što predložim vrstu analize, na brzinu ću pogledati repozitorijum, da predlog bude zasnovan na vašem kodu.

> *Alat Bash: Survey module sizes, test counts, largest files, and the user's own areas*

> *Alat Bash: Read the lesson index and backend testing conventions*

Predlažem **efektivnost automatskih testova**, suženo na serverski deo modula Exploration.

- **Najviše si radila tu.** Prema git istoriji, većina tvojih izmena je u ovom modulu, pa ćeš nalaze lakše proceniti i odbraniti.
- **Ima materijala.** Modul ima oko 340 testova, pa se s razlogom može pitati da li oni stvarno štite kod ili samo podižu pokrivenost.
- **Nalaz može da se dokaže.** Pokvarimo pravilo u kodu i pustimo testove. Ako svi prođu, našli smo rupu. Kod upotrebljivosti ili lakoće održavanja nalazi su više stvar procene.

Klijent bih izostavio: ima samo jedan `.spec.ts` fajl, pa bi se analiza svela na „testova nema“.

## Šta konkretno analizirati

Pokrivenost govori samo da se linija **izvršila**, a ne da bi test **primetio** da je pogrešna. Zato gledamo:

1. **Zaštita od regresija:** da li neki test padne kada pokvarimo pravilo? Na primer, `>` postane `>=`, uslov se obriše ili se izostavi provera vlasnika.
2. **Kvalitet provera:** da li test proverava ishod ili samo status 200? Kod odbijenog zahteva, da li proverava i da je stanje u bazi ostalo isto?
3. **Granice i odbijanja:** da li su pokrivene tačne granice (npr. dozvoljena udaljenost od ključne tačke), tuđi resursi i pogrešan redosled koraka?
4. **Otpornost na refaktorisanje:** da li bi test pao iako se ponašanje nije promenilo, jer je vezan za unutrašnju strukturu?
5. **Raspored testova:** da li je pravilo testirano na najnižem nivou na kom živi, kako traži `backend/AGENTS.md`, ili ima dupliranja i rupa?

Najvažniji su kriterijumi 1–3, jer direktno odgovaraju na pitanje da li testovi hvataju greške. Za kriterijume 2 i 4 pročitaj lekciju `docs/knowledge-base/testovi/2-aspekti-kvaliteta-testa.md`.

Van baze znanja:
Namerno kvarenje koda radi provere testova zove se **mutaciono testiranje**. Svaka mala izmena je *mutant*. Ako neki test padne, mutant je „ubijen“, a ako svi prođu, „preživeo“ je i pokazuje šta testovi ne štite. Radili bismo ga ručno, bez nove biblioteke.

## Kako bih sproveo analizu

- **Obim:** izvođenje ture (`TourExecution`) i pravila same ture (`Tour`), umesto celog modula.
- **Postupak:** pregledam testove po kriterijumima, pa ubacim 10–15 mutanata, jednog po jednog, i svaki odmah vratim.
- **Rezultat:** rangirana lista problema sa dokazom i predlogom rešenja, iz koje biraš jedan za odbranu.

Za integracione testove treba da rade PostgreSQL i Neo4j. Trajne izmene koda ne pravim bez dogovora.

Ako ti neki kriterijum nije jasan, pitaj pre pokretanja, jer će te asistent verovatno pitati baš za njih.

Da li da pokrenem ovu analizu nad `TourExecution` i `Tour`, uz privremeno kvarenje koda koje odmah vraćam, ili želiš drugu vrstu analize ili drugi obim?

# Korisnik

moze

# Agent

Krećem: prvo čitam domenski kod i testove, pa biram mutante.

> *Alat Bash: Read the domain code for tour execution and tour*

> *Alat Bash: Read the unit tests for tour execution*

> *Alat Bash: Read integration tests and services, and check that databases are reachable*

> *Alat Bash: Read tour unit tests and the testing conventions*

Već iz čitanja vidim nekoliko sumnjivih mesta. Još da pogledam integracione testove i servise.

> *Alat Bash: Read the rest of the integration tests and the tracking service*

> *Alat Bash: Check databases, read execution seeds, and list related test names*

Obe baze rade. Radi sigurnosti, mutante ću praviti u **odvojenoj kopiji** repozitorijuma, pa se tvoj radni direktorijum uopšte ne menja. Prvo proveravam da svi testovi prolaze bez izmena.

> *Alat Bash: Copy the repo to the scratchpad and run the baseline Exploration tests*

Polazna tačka je čista: 372/372 testa prolaze, ali jedan krug traje oko 75 s. Zato ću mutante puštati paralelno, a prvo proveravam kako da svaka kopija dobije svoju test bazu.

> *Alat Bash: Check how the test database is named and what CPU and memory are available*

> *Alat Bash: Check what tests say about purchases and chat locking*

> *Alat Bash: Build all mutants into the scratch copy and run unit tests against the domain mutants in parallel*

> *Alat Bash: Run all integration tests for the remaining mutants, six at a time on separate databases*

> *Alat Bash: Inspect the failing baseline test and how tests could seed purchases*

> *Alat Bash: List databases, including the temporary ones created by this analysis*

> *Alat Bash: Add proposed tests in the scratch copy, run them against surviving mutants, and repeat the flaky test 12 times*

> *Alat Bash: Expose the payment context in the scratch copy, then verify proposed tests and the tied-timestamp hypothesis*

> *Alat Bash: Drop the temporary databases and confirm the repository is unchanged*

> *Alat Bash: See how far the cleanup got and what it is waiting on*

> *Alat Bash: Confirm the repository is unchanged and collect line references*

Repozitorijum je netaknut. Brisanje baza čeka PostgreSQL checkpoint. Proveravam da li napreduje, jer ne želim da ti ostavim zaglavljen server.

> *Alat Bash: Watch cleanup progress and the PostgreSQL checkpointer for half a minute*

> *Alat Bash: Check whether the temporary databases are now being removed*

Analiza je gotova. Za odbranu predlažem ovaj problem: **testovi ne primećuju kada se pokvari provera da li je tura kupljena.** Na primer, plaćena tura može da postane besplatna za sve, a svih 372 testa i dalje prolazi.

## Šta je urađeno
Ubacila sam 20 mutanata u `Tour`, izvođenje ture i prateće servise. Uhvaćeno je 5, a preživelo 15:

| Preživeli mutanti | Broj |
|---|---|
| Stvarne rupe u testovima | 9 |
| Važe samo za stare podatke, bez snimljene putanje | 2 |
| Aplikacija trenutno ne može da dođe do te greške | 4 |

Mutante sam birala na sumnjivim mestima, pa 5/20 **nije ocena celog modula**.

## Problemi po važnosti

**1. Provera kupovine pri izvođenju ture**

U `TourExecutionTrackingService.cs` sam menjala rezultat poziva `HasPurchasedAsync`:

| Linija | Izmena | Posledica | Testovi |
|---|---|---|---|
| 44 | uvek `true` | plaćenu turu pokreće bilo ko | prolaze |
| 44 | uvek `false` | kupac ne može da pokrene turu | prolaze |
| 78 | uvek `false` | kupac ne može da nastavi turu | prolaze |
| 90 | uvek `false` | kupcu se ne beleži pozicija | prolaze |

- **Uzrok:** jedinični testovi sami prosleđuju `true` ili `false`, a nijedan integracioni test nema turista koji je kupio turu.
- **Prepreka:** `PaymentDbContext` je `internal`, pa testovi modula Exploration ne mogu da upišu kupovinu.
- **Rešenje:** četiri integraciona testa sa kupovinom u početnim podacima.

**2. Test prolazi iz pogrešnog razloga**

`Tour_without_a_transport_time_cannot_be_published` (`TourTests.cs:141`) pravi turu bez vremena prevoza, ali i bez ključnih tačaka. Kad obrišem proveru prevoza, objavu odbije provera ključnih tačaka. **Rešenje:** dodati dve ključne tačke u pripremu testa.

**3. Nastavljanje najnovije sesije**

Ako repozitorijum vrati najstariju umesto najnovije sesije, testovi prolaze. **Rešenje:** test sa kupcem koji ima dve prekinute sesije.

**4. Ponovno aktiviranje ture**

Nije testirano da se čet otključava, ni da zastarela naracija sprečava aktiviranje. **Rešenje:** po jedan integracioni test.

**5. Granica dužine opisa**

Minimum može da padne sa 100 na 50 znakova. **Rešenje:** test sa 99 znakova.

**6. Moguć nestabilan test**

`Tourist_gets_the_statistics_of_only_their_own_ended_sessions` je jednom pao bez ijednog mutanta, a zatim prošao 12 puta zaredom. Uzrok nisam našla.

## Šta je provereno
Predložene testove za probleme 1, 2, 3 i 5 napisala sam u kopiji: prolaze na ispravnom kodu i padaju na odgovarajućim mutantima. Rešenje za problem 4 nisam isprobala.

Tvoj repozitorijum nije menjan. Brisanje mojih privremenih baza (`explorer-mut-*`) još traje u pozadini jer PostgreSQL sporo upisuje podatke.

## Sledeći korak
Za problem 1 treba dodati `InternalsVisibleTo` za `Exploration.Tests` u `Payment.Infrastructure.csproj`. To vezuje testove za unutrašnjost tuđeg modula, pa treba dogovor sa timom za Payment i platformskim timom. Razmisli i zašto jedinični testovi za `TourExecutionStarter` ovo ne mogu da uhvate, jer je to dobro pitanje za odbranu.

Hoćeš li da detaljnije prođemo problem 1, ili te više zanima neki drugi?

> *Alat Bash: Confirm only the original databases remain and the repository is clean*

Brisanje je završeno: sve moje privremene baze su uklonjene, tvoje su i dalje tu, a repozitorijum je bez izmena.

Ostaje izbor problema za odbranu. Hoćeš li da detaljnije prođemo problem 1 (provera kupovine), ili te više zanima neki drugi?

# Korisnik

Ostaje izbor

# Agent

Moj predlog je **problem 1, provera kupovine**. Posledica je svima jasna (plaćena tura postaje besplatna), a problem pokazuje i zašto mnogo testova ne znači dobru zaštitu. Problem 2 je dobra rezerva: jednostavniji je i rešava se sa dve linije, ali ima manje materijala za razgovor.

## Problem 1 detaljnije

Pokretanje ture ima dva koraka:

1. **Servis pita Payment:** `hasPurchased = await _paymentApi.HasPurchasedAsync(...)`
2. **Domen odlučuje:** `TourExecutionStarter.Start(..., hasPurchased, ...)` odbija turu koja nije ni besplatna ni kupljena.

Jedinični testovi dobro pokrivaju korak 2, ali **sami upisuju** `true` ili `false`. Zato ne mogu da primete da servis prosleđuje pogrešnu vrednost. To može da uhvati samo integracioni test, a postojeći testovi uspešnog pokretanja koriste besplatne ture, kod kojih ta vrednost ne utiče na ishod.

## Rešenje

Četiri integraciona testa:

| Turista | Akcija | Očekivano |
|---|---|---|
| kupio turu | pokreće je | uspeh, sesija je upisana |
| nije kupio | pokreće je | 400, ništa nije upisano |
| kupio turu | nastavlja najnoviju sesiju | uspeh, sesija je aktivna |
| kupio turu | šalje poziciju | uspeh, pozicija je upisana |

Testovi koje sam isprobala u kopiji kod uspešnih slučajeva proveravaju samo status. Za pravu verziju treba dodati i proveru baze, kako traži `backend/AGENTS.md`.

Kupovina bi se upisivala kao `PurchaseToken` u početne podatke. Za to je potreban pristup za `PaymentDbContext`, uz dogovor sa timom za Payment i platformskim timom.

## Šta da kažeš na odbrani

> Analizirala sam da li testovi modula Exploration stvarno štite od regresija. Namerno smo kvarili kod i gledali da li će neki test pasti. Od 20 izmena, 15 je prošlo neprimećeno, a 9 od njih su stvarne rupe.
>
> Fokusirala sam se na proveru kupovine. Kada servis uvek kaže da je tura kupljena, svako može da pokrene plaćenu turu, a svih 372 testa prolazi. Jedinični testovi proveravaju pravilo, ali ne i da servis pravilu daje tačan podatak.
>
> Rešenje su četiri integraciona testa sa kupovinom u bazi. Isprobali smo ih u kopiji projekta: prolaze na ispravnom kodu, a padaju kad ga pokvarimo.

Pre odbrane probaj svojim rečima da odgovoriš: **zašto ne bismo samo dodali još jediničnih testova za `TourExecutionStarter`?** Napiši mi odgovor, pa ću ti reći da li nešto nedostaje.

# Korisnik

jer jedinični testovi sami upisuju hasPurchased, ne proveravaju servis

# Agent

Tačno, to je suština. Koliko god jediničnih testova dodala, svaki bi sam upisao `hasPurchased`, pa greška u servisu ostaje nevidljiva.

Za potpun odgovor dodaj još jednu rečenicu: **pravilo u domenu je već dobro testirano, a rupa je u spoju servisa, modula Payment i domena, koji proverava integracioni test.**

Asistent bi mogao da pita i ovo:

- **Zašto ne jedinični test servisa sa lažnim `IPaymentApi`?** `backend/AGENTS.md` traži da se aplikacioni servisi testiraju integraciono, kroz HTTP. Lažna zamena je dozvoljena samo za spoljne sisteme, a Payment je deo iste aplikacije. Uz to, lažni Payment ne bi pokazao da li prava provera kupovine radi.
- **Zašto to nije primećeno ranije?** Postojeći testovi uspešnog toka koriste besplatne ture, a `PaymentDbContext` je `internal`, pa testovi modula Exploration ne mogu lako da upišu kupovinu.
- **Da li u aplikaciji sada postoji greška?** Ovom analizom je nismo našli. Kod trenutno prosleđuje tačnu vrednost, ali testovi ne bi upozorili kada bi to neko pokvario.
- **Koja je mana rešenja?** Testovi modula Exploration postaju zavisni od unutrašnjosti modula Payment, pa njegova izmena može da ih obori. Zato je potreban dogovor sa tim timom.

Time su pokrivena sva tri pitanja iz zadatka: analiza, problem i rešenje. Zadatak ne traži da rešenje bude i ugrađeno u projekat. Ako ipak želiš nešto da ugradiš, najlakši je problem 2: dve linije u `TourTests.cs`, bez dogovora sa drugim timovima.

# Korisnik

Na kraju razmene instruiraj agenta da sačuva rezultate analize koristeći sledeći prompt:

Sačuvaj kao markdown dokument ovu konverzaciju u direktorijum `docs/analysis/MOJ-GITHUB-UNAME`. Ako je usput generisan interesantan propratni sadržaj (npr. prototipovi ili skripte za analizu), sačuvaj njih odvojeno.

Na kraju formiraj commit na grani analysis/MOJ-GITHUB-UNAME i uradi push. Zatim ispiši ovde u konzolu punu adresu commita na centralnom repozitorijumu. Primer: https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12
U nastavku navedi link do commita na GitHubu koji uključuje naziv repozitorijuma i heš kod commita. Primer: https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12.

# Agent

Prvo proveravam tvoje GitHub ime, udaljeni repozitorijum i da li su kolege već sačuvale svoje analize.

> *Alat Bash: Check GitHub login, remote, existing analysis branches, and analysis files*

Korisničko ime ne mogu da pročitam preko `gh`, jer nije instaliran. Tražim ga u git podešavanjima i u podacima o tvom već objavljenom commitu.

> *Alat Bash: Look up the user's GitHub login from git config and the public commit*
