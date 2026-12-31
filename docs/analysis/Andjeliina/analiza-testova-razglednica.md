# Da li testovi razglednica štite od regresija?

- **Vrsta analize:** efektivnost automatskih testova da pronađu regresije
- **Obim:** serverski deo razglednica u modulu Exploration
- **Analiziran kod:** grana `exploration/tabla-i-statistika-razglednica`, komit `d612f7e`
- **Datum:** 31. 12. 2026.

Dokument sadrži poruke razgovora sa agentom (Claude Code). Izostavljeni su međukoraci i izlazi komandi, a veze ka datotekama su prilagođene ovom direktorijumu.

Propratni sadržaj:

- [rezultati.md](rezultati.md): ishod za svaku od 28 namernih grešaka
- [skripte/](skripte/README.md): skripte kojima su greške ubačene i testovi pokrenuti
- [testovi-podele-na-nedelje.patch](testovi-podele-na-nedelje.patch): dva dodata testa (komit `fb88eae`)

## 1. Izbor i preciziranje analize

### Moja poruka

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

### Odgovor agenta

Predlažem analizu **efektivnosti automatskih testova da pronađu regresije**, i to samo za modul Exploration. Tu si pisala veliki deo koda, pa ćeš nalaze lako odbraniti. Modul ima oko 340 test metoda, što je dovoljno za ozbiljne nalaze, a staje u sat vremena. Ovo je tek korak 1: analizu još nisam pokrenula.

#### Glavno pitanje

Pokrivenost kaže da je red *izvršen*, a ne da bi neko primetio da je pogrešan. Zato za svako važno pravilo pitamo: **ako ga neko sutra pokvari, koji test pada?** Ako nijedan, to je nalaz.

#### Šta konkretno gledamo

| # | Kriterijum | Pitanje |
|---|---|---|
| 1 | **Nezaštićena pravila** | Da li za svako pravilo u domenu (svaki `throw`, uslov i proračun) postoji test koji pada kad ga uklonimo? |
| 2 | **Granice** | Da li se testira tačna granica (≤ ili <), ili samo vrednosti daleko od nje? |
| 3 | **Snaga provera** | Da li test proverava stvarni ishod, ili samo statusni kod? Kod odbijanja: da li proverava i da se ništa nije upisalo? |
| 4 | **Lažni alarmi** | Da li test pada iako je ponašanje ispravno, npr. zbog teksta poruke ili novog reda u početnim podacima? |
| 5 | **Suvišni testovi** | Koji testovi proveravaju trivijalno ili isto što i drugi, pa samo dižu broj? |

Prva tri su najvažnija jer direktno mere zaštitu od regresija.

#### Primeri iz tvog modula

- **Dobar test:** nastavak ture je dozvoljen do 7 dana. `TourExecutionTests` proverava tačno 7 dana (prolazi) i 7 dana plus najmanji delić vremena (odbija se). Ako neko zameni `>` sa `>=`, test pada.
- **Moguća rupa:** `TourExecution.CompleteKeyPoint` odbija ključnu tačku koja je već kompletirana. U testovima za `TourExecution` nisam našla test za to pravilo. U analizi bih proverila da li ga štiti neki drugi test.

#### Kako dokazujemo nalaz

Van baze znanja: tehnika se zove **mutaciono testiranje**. Namerno unesemo malu grešku (npr. obrišemo uslov) i pokrenemo testove. Ako neki padne, pravilo je zaštićeno. Ako svi prođu, imamo dokaz rupe, a ne samo mišljenje.

Postoje alati za ovo, ali bi to bila nova zavisnost u projektu. Zato bih ručno isprobala 10–15 grešaka na najvažnijim pravilima i svaku odmah vratila. Za integracione testove moraju da rade PostgreSQL i Neo4j.

#### Šta dobijaš

Dobijaš listu nalaza poređanu po riziku. Za svaki piše koje pravilo je u pitanju, koja greška bi prošla neprimećeno i koji test je rešenje. Iz nje biraš jedan problem za korak 3 i odbranu.

Izostavila bih brzinu testova, frontend (nema testova) i sam procenat pokrivenosti, jer ne odgovaraju na glavno pitanje.

## 2. Pokretanje analize i rezultati

### Moja poruka

> Samo razglednice
> Isti kriterijumi, samo nad kodom razglednica; brže, ali manje nalaza

### Odgovor agenta

Testovi razglednica su uhvatili **12 od 28** namernih grešaka. Preostalih 16 je prošlo svih 372 testa modula. Greške sam birala ručno i ciljala sumnjiva mesta, pa to nije procenat kvaliteta svih testova.

Radila sam u privremenoj kopiji, koju sam obrisala. Tvoj kod nije menjan.

#### Nalazi, po riziku

| # | Greška koju niko ne bi primetio | Zašto prolazi | Rešenje |
|---|---|---|---|
| 1 | **Statistika puca za period koji se završava nedeljom**, ili su nedelje pogrešno podeljene | Jedini test podele koristi današnji datum i uvek tačno dve nedelje | Dva jedinična testa sa fiksnim datumima |
| 2 | **Turista dobija nacrt za tačku koju nije kompletirao**, zajedno sa celom pričom | Nacrt se testira samo za kompletiranu tačku | Integracioni test: nekompletirana tačka vraća 400 |
| 3 | **Fotografija, poruka ili izabrani odlomak se izgube** pri pravljenju razglednice | Svi testovi pravljenja šalju praznu formu | Integracioni test sa sva tri polja, uz proveru baze |
| 4 | **Automatsko čišćenje briše fotografije sa razglednica** | Nijedan test ne proverava da modul prijavljuje te slike kao korišćene | Integracioni test za `ExplorationImageUsage` |
| 5 | Tabla prikazuje razglednice pogrešnim redom | Test poredi sadržaj, ali ne i redosled | Provera redosleda, uz različita vremena nastanka |
| 6 | Najpopularnije tačke: spajaju se dve sa istim imenom, ili je redosled pri istom broju slučajan | Test ima samo različita imena i brojeve | Jedinični test za oba slučaja |

Preostale tri greške su manje važne. Dve su u proverama turiste i ture u `PostcardMaker`, a te podatke već filtrira upit iz baze. Treća je razlika između velikih i malih slova u odlomku.

#### Šta je dobro

- **Granice** od 200 i 300 znakova su precizno testirane, kao i emoji na granici.
- **Otvaranje razglednice** je zaštićeno: broji se samo prvo, a autorovo se ne računa.
- **Pristup tuđim podacima** je pokriven za tablu i statistiku.
- **Lažni alarmi i suvišni testovi:** nisam našla ozbiljan problem.

#### Moj predlog za korak 3: nalaz 1

Lako se objašnjava za tri minuta, a poenta je jasna: **test izvršava kod za podelu na nedelje, ali ga skoro ne štiti**. Isprobala sam tri greške u `StatisticsPeriod.Weeks()`:

- Dve bi postojeći test uhvatio **samo kad se pokrene nedeljom**.
- Treću, pogrešnu dužinu svake nedelje posle prve, ne bi uhvatio nijednog dana.

U kopiji sam napisala dva testa sa fiksnim datumima. Prolaze na ispravnom kodu i zajedno hvataju sve tri greške, svakog dana.

## 3. Problem u fokusu: podela na nedelje

### Moja poruka

> Podela na nedelje
> Detaljno objašnjavam problem i rešenje, još bez izmena u projektu

### Odgovor agenta

**Ukratko:** kod za podelu na nedelje je ispravan, ali ga test skoro ne štiti. Ako ga neko sutra pokvari, testovi će šest od sedam dana u nedelji i dalje prolaziti.

#### Šta kod radi

Autor bira period, a statistika broji razglednice po nedeljama. [`StatisticsPeriod.Weeks()`](../../../backend/Modules/Exploration/Exploration.Domain/Postcards/StatisticsPeriod.cs) deli period na nedelje od ponedeljka do nedelje, dok prva i poslednja mogu biti kraće. Na primer, od 1. do 20. decembra 2026. (utorak do nedelje):

| Nedelja | Od | Do |
|---|---|---|
| 1 | uto 1. 12. | ned 6. 12. |
| 2 | pon 7. 12. | ned 13. 12. |
| 3 | pon 14. 12. | ned 20. 12. |

#### Šta nije u redu sa testom

Test [`Week_without_postcards_has_zero`](../../../backend/Modules/Exploration/Exploration.Tests/Unit/Postcards/PostcardStatisticsCalculatorTests.cs) uvek uzima period **od pre sedam dana do danas**. Razlog je razumljiv: razglednica pri nastanku sama uzima trenutno vreme. Posledice su dve:

1. **Period uvek ima tačno dve nedelje.** Puna nedelja u sredini nikad se ne pojavi.
2. **Posebni slučajevi zavise od dana pokretanja.** Period počinje ili se završava nedeljom samo ako je danas nedelja.

#### Tri greške koje prolaze

| Izmena u kodu | Posledica | Kada je stari test hvata |
|---|---|---|
| `>` postane `>=` u uslovu petlje | Pravi se nedelja koja počinje 21. 12, a završava se 20. 12. Konstruktor je odbija, pa autor dobija grešku umesto statistike. | samo nedeljom |
| Obriše se `% 7` | Period koji počinje nedeljom dobija prvu „nedelju“ od osam dana. | samo nedeljom |
| `daysUntilSunday = 6` postane `7` | Svaka puna nedelja posle prve traje osam dana. | nikad |

Prva je najopasnija jer izgleda kao bezazlena izmena jednog znaka.

#### Rešenje

Metodi `Weeks()` ne trebaju ni razglednica ni današnji datum, već samo dva datuma. Zato je testiramo direktno, sa **fiksnim datumima**:

```cs
[Fact]
public void Full_weeks_run_from_monday_to_sunday_and_a_period_can_end_on_a_sunday()
{
    var period = new StatisticsPeriod(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 20));

    var weeks = period.Weeks();

    weeks.Should().Equal(
        new StatisticsPeriod(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 6)),
        new StatisticsPeriod(new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 13)),
        new StatisticsPeriod(new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 20)));
}

[Fact]
public void Period_that_starts_on_a_sunday_has_that_day_alone_as_its_first_week()
{
    var period = new StatisticsPeriod(new DateOnly(2026, 11, 29), new DateOnly(2026, 12, 2));

    var weeks = period.Weeks();

    weeks.Should().Equal(
        new StatisticsPeriod(new DateOnly(2026, 11, 29), new DateOnly(2026, 11, 29)),
        new StatisticsPeriod(new DateOnly(2026, 11, 30), new DateOnly(2026, 12, 2)));
}
```

Prvi test hvata prvu i treću grešku, a drugi drugu. To sam potvrdila pokretanjem u kopiji.

Stari test ostaje, jer proverava nešto drugo: da nedelja bez razglednica ima nulu. Produkcioni kod se ne menja.

#### Za odbranu

1. **Analiza:** „Proveravala sam da li testovi razglednica stvarno štite od regresija. Agent je u kopiju koda uneo 28 namernih grešaka, a testovi su uhvatili 12.“
2. **Problem:** „Test podele na nedelje je koristio današnji datum. Izvršavao je kod, ali je dve greške hvatao samo nedeljom, a jednu nikad.“
3. **Rešenje:** „Dva jedinična testa sa fiksnim datumima, koji pokrivaju punu nedelju u sredini, kraj u nedelju i početak u nedelju. Hvataju sve tri greške svakog dana.“

**Moguće pitanje:** „Zar pokrivenost ovo ne bi pokazala?“ Ne bi: stari test izvršava svaki red metode `Weeks()`, pa pokrivenost izgleda potpuno. Ona meri šta je izvršeno, a ne šta je provereno.

## 4. Dodavanje testova

### Moja poruka

> Dodaj testove
> Dodajem oba testa u StatisticsPeriodTests i pokrećem ih, bez izmene ostalog koda

### Odgovor agenta

Dodala sam oba testa u [StatisticsPeriodTests.cs](../../../backend/Modules/Exploration/Exploration.Tests/Unit/Postcards/StatisticsPeriodTests.cs). Svi jedinični testovi razglednica prolaze, 24 od 24.

- **`Full_weeks_run_from_monday_to_sunday_and_a_period_can_end_on_a_sunday`** štiti pune nedelje u sredini i period koji se završava nedeljom.
- **`Period_that_starts_on_a_sunday_has_that_day_alone_as_its_first_week`** štiti period koji počinje nedeljom.

Promenjena je samo ta datoteka i izmena nije komitovana. Integracione testove nisam ponovo pokretala, jer dodati testovi ne diraju kod koji oni proveravaju.

Time su sva tri koraka zadatka završena. Na odbrani možeš da otvoriš ovu datoteku i pokažeš rešenje. Ostali nalazi iz analize (nacrt, unos turiste, čišćenje fotografija, redosled na tabli i najpopularnije tačke) i dalje nisu pokriveni testovima.

## 5. Komit

### Moja poruka

> komituj ova dva testa

### Odgovor agenta

Testovi su komitovani na grani `exploration/tabla-i-statistika-razglednica`, kao komit `fb88eae`. U njemu je samo `StatisticsPeriodTests.cs`, sa 25 novih redova.

Poruka komita, u stilu ostalih u repozitorijumu:

> test: Covers the division of a statistics period into weeks with fixed dates, so a regression is caught whatever day the tests run on.

U komitu sam navedena i ja kao koautor (`Co-Authored-By`).

Komit je za sada samo na tvom računaru. Kada želiš da ga pošalješ na GitHub:

```powershell
git push
```

## 6. Čuvanje razgovora

### Moja poruka

> Sačuvaj kao markdown dokument ovu konverzaciju u direktorijum `docs/analysis/MOJ-GITHUB-UNAME`. Ako je usput generisan interesantan propratni sadržaj (npr. prototipovi ili skripte za analizu), sačuvaj njih odvojeno.
>
> Na kraju formiraj commit na grani analysis/MOJ-GITHUB-UNAME i uradi push. Zatim ispiši ovde u konzolu punu adresu commita na centralnom repozitorijumu. Primer: https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12
