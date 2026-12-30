# Isprobavanje veštine psw-odrzivost

Veština je instrukcija agentu, pa se ne proverava automatskim testom, već pregledom stvarnih pull request-ova. Za svaki pull request zapisujemo primedbe koje je agent dao, a član tima ocenjuje svaku:

- **korisna**: tvrdnja je tačna i član tima bi zbog nje promenio kod;
- **lažno upozorenje**: tvrdnja nije tačna, ili je kod namerno takav po pravilu projekta.

Instrukcije se dorađuju na osnovu ocena, a zatim se ponovo pregledaju sva tri pull request-a.

## Izabrani pull request-ovi

| PR | Grana | Zašto baš ovaj | Izmenjenih datoteka (bez migracija) |
|---|---|---|---|
| #128 | `exploration/proba-glasa-naracije` | mali, server i klijent | 7 |
| #111 | `social/kategorije-bloga` | srednji, server i klijent | 32 |
| #115 | `games/licni-ciljevi` | veliki, nova funkcionalnost na oba sloja | 46 |

Brojevi linija važe za poslednji commit grane, a ne za današnji `development`.

## Prvi krug

Primedbe je dao isti agent koji je pisao instrukcije, u istom razgovoru. Zato ovaj krug pokazuje da li pravila daju smislene primedbe, ali ne i da li ih agent razume bez tog predznanja. To pokazuje tek pokretanje `/psw-odrzivost <grana>` u novom razgovoru.

### #128 `exploration/proba-glasa-naracije`

2 obavezne primedbe, 2 predloga.

| # | Oznaka | Primedba | Ocena | Obrazloženje |
|---|---|---|---|---|
| 1 | obavezno | **Dupliran kod**, `my-tour-detail.ts:134`: `voicePreviewUrl` ponavlja logiku iz `recordingUrl` (linija 117), koja učitan zvuk pretvara u lokalnu adresu. Smernica: jedna funkcija koja prima `blob`, a zovu je oba polja. | korisna, prestroga oznaka | ponavljanje je tačno uočeno, ali je premalo da zaustavi granu |
| 2 | obavezno | **Dupliran kod**, `my-tour-detail.ts:263`: `previewVoice` sastavlja glas i brzinu iz forme isto kao `saveVoice` (linija 270). Smernica: jedna privatna metoda koja vraća izabrana podešavanja. | korisna, prestroga oznaka | ponavljanje je tačno uočeno, ali je premalo da zaustavi granu |
| 3 | predlog | **Nejasno ime**, `NarrationAuthoringQueries.cs:73`: proba glasa se vraća kao `RecordingFileDto`, a proba nije snimak. Konstanta je na istoj grani već preimenovana u `AudioContentType`. Smernica: ime koje pokriva i snimak i probu. | korisna |  |
| 4 | predlog | **Nejasno ime**, `my-tour-detail.ts:124`: `previewing` zvuči kao da/ne, a čuva glas i brzinu poslednje probe. Smernica: ime koje kaže da su to podešavanja. | korisna |  |

### #111 `social/kategorije-bloga`

3 obavezne primedbe, bez predloga.

| # | Oznaka | Primedba | Ocena | Obrazloženje |
|---|---|---|---|---|
| 1 | obavezno | **Dupliran kod**, `blog-card.ts:19`, `blog-detail.ts:30`, `my-blog-detail.ts:30`: ista tabela naziva kategorija i isti `categoryNames` postoje tri puta, a isti nazivi su još i u tri HTML šablona. Nova kategorija traži izmenu na svim tim mestima. Smernica: tabela naziva na jednom mestu u modulu. | korisna | ko doda kategoriju, lako zaboravi ostale kopije |
| 2 | obavezno | **Dupliran kod**, `create-blog.ts:48` i `my-blog-detail.ts:100`: ista metoda `categories()`, uz ista polja forme, isti `fieldset` i isti SCSS. Smernica: izbor kategorija kao jedna prikazna komponenta za obe stranice. | korisna | ko menja izbor kategorija na jednoj stranici, lako zaboravi drugu |
| 3 | obavezno | **Dupliran kod**, `blog-list.ts:33` i `blog-list.ts:49`: oba čitanja na isti način sastavljaju parametre za kategoriju, stranicu i veličinu stranice. Smernica: jedna metoda koja pravi zajedničke parametre. | korisna | ko doda parametar u jedno čitanje, lako zaboravi drugo |

### #115 `games/licni-ciljevi`

4 obavezne primedbe, 1 predlog.

| # | Oznaka | Primedba | Ocena | Obrazloženje |
|---|---|---|---|---|
| 1 | obavezno | **Dupliran kod**, `goal-card.ts:19` i `goal-form.ts:56`: `title` i `typeLabel` na isti način prevode vrstu cilja i vrstu izazova u tekst. Smernica: jedna funkcija za naziv cilja koju zovu obe komponente. | korisna | ko promeni naziv na jednom mestu, lako zaboravi drugo |
| 2 | obavezno | **Odstupanje od obrasca**, `edit-goal.ts:38`: `effect()` popunjava formu iste stranice, a `frontend/AGENTS.md` ga dozvoljava samo kada signal pokreće nešto izvan stabla komponenti. Smernica: formu popuniti pri ulasku u izmenu, kao `startEditDetails` u `edit-quiz.ts`, ili je napraviti tek kada cilj stigne. | korisna | pravilo je zapisano u `frontend/AGENTS.md` |
| 3 | obavezno | **Odstupanje od obrasca**, `games-api-types.ts:220`: `GoalChallengeKind` je na serveru `ChallengeKind`, a `frontend/AGENTS.md` za preslikane tipove kaže „no renames”. Smernica: isto ime kao na serveru. | korisna | pravilo je zapisano u `frontend/AGENTS.md` |
| 4 | obavezno | **Dupliran kod**, `GoalReadRepository.cs:21` i `:30`: ista projekcija u `GoalDto` stoji u `GetActiveByUserAsync` i `GetByUserAsync`. Smernica: privatna metoda za projekciju, kao `ProjectToDtos` u `BlogReadRepository`. | korisna, prestroga oznaka | novo polje u `GoalDto` ne prolazi prevođenje dok se ne izmene obe kopije, pa se druga ne može zaboraviti |
| 5 | predlog | **Magični broj**, `goal-card.ts:34` i `goal-form.ts:36`: 60000 i 1440 traže od čitaoca da računa milisekunde i minute. Smernica: imenovane konstante. | korisna |  |

**Ishod prvog kruga:** svih 12 primedbi je korisno i nema lažnih upozorenja. Tri od devet obaveznih imale su prestrogu oznaku, sve tri zbog dupliranog koda.

## Provera garancija

| Garancija | Prvi krug |
|---|---|
| Nijedna obavezna primedba nije lažno upozorenje | ispunjeno, ali su tri imale prestrogu oznaku |
| Sve primedbe su na kodu koji je PR dodao ili izmenio | ispunjeno |
| Najviše 10 primedbi, uz tačan broj neprikazanih | nije provereno: nijedan PR nije dao više od 5 primedbi |
| Nijedna primedba nije o temama koje pokrivaju `psw-dizajn`, arhitektonski testovi i linter | ispunjeno; pogrešno uvučen HTML u #111 je izostavljen kao formatiranje |

## Izmene instrukcija

| Izmena | Primedbe koje su je izazvale |
|---|---|
| Dupliranje je obavezno samo ako se pri izmeni jedne kopije druga lako zaboravi, a ništa na to ne upozori. Ako prevodilac traži izmenu obe kopije, ili su kopije nekoliko linija koje samo čitaju ili pretvaraju vrednost, dupliranje je predlog. | #128: 1 i 2; #115: 4 |
| Uz obavezno dupliranje, razlog navodi izmenu koja bi se zaboravila. | #111: 1, 2 i 3 |
| Za već spojenu granu poslednji red kaže da je pregled samo informativan, umesto da traži ispravke. | ispis za #115, gde je savet za ispravku bio upućen nekome ko nije autor |
| Ponovljen uslov, spisak ili skup parametara je obavezan i kada je kratak. Predlog ostaje samo za čitanje ili pretvaranje jedne vrednosti i za čitanje istih polja forme. | čist pregled za #111: 3 i za #128: `needsGenerating` |
| Broj izmenjenih datoteka ne uključuje generisane. | #111: jedan pregled je naveo 32, a drugi 35 datoteka, sa migracijama |

## Drugi krug, posle dorade

Dorađeno pravilo je primenjeno na sve primedbe iz prvog kruga, a pretragom su ponovo provereni mrtav i zakomentarisan kod. Datoteke nisu ponovo čitane u celini, pa ovaj krug potvrđuje oznake, ali ne i da nema novih primedbi. Promenile su se samo oznake dupliranja.

| PR | Obavezno | Predlozi | Šta se promenilo |
|---|---|---|---|
| #128 | 0 | 4 | primedbe 1 i 2 su sada predlozi, pa je grana sa stanovišta održivosti spremna |
| #111 | 3 | 0 | bez promene; za svaku je navedena izmena koja bi se zaboravila |
| #115 | 3 | 2 | primedba 4 je sada predlog |

Oznake se sada poklapaju sa ocenama tima.

## Čist pregled

Veština je pokrenuta u novim razgovorima, bez znanja o ocenama. Pregledi za #128 i #111 koristili su verziju iz drugog kruga, a pregled za #115 poslednju verziju, sa pravilom o spojenoj grani i pojašnjenim dupliranjem. Lažnih upozorenja nije bilo.

### #128 `exploration/proba-glasa-naracije`

| Primedba | Zapis | Čist pregled | Ocena |
|---|---|---|---|
| `voicePreviewUrl` ponavlja `recordingUrl` | predlog | predlog | korisna |
| `previewVoice` i `saveVoice` isto čitaju formu | predlog | predlog | korisna |
| `RecordingFileDto` za probu glasa | predlog | predlog | korisna |
| ime `previewing` | predlog | nije nađena | korisna |
| `narration-section.ts:36`: `needsGenerating` ponavlja uslov iz `PointsToGenerate` u `TourNarrator.cs:49` | nije nađena | predlog | korisna; po pojašnjenom pravilu obavezna |

### #111 `social/kategorije-bloga`

| Primedba | Zapis | Čist pregled | Ocena |
|---|---|---|---|
| nazivi kategorija na više mesta | obavezno | obavezno | korisna |
| izbor kategorija u dve stranice | obavezno | obavezno | korisna |
| parametri u `blog-list.ts` | obavezno | predlog | korisna; po pojašnjenom pravilu obavezna |
| `Blog.cs:162` i `BlogReadRepository.cs:52`: oznake „rule P2” i „rule P4” u istom modulu već znače druga pravila | nije nađena | predlog | korisna |
| `blog-list.ts:39` i `:56`: `'20'` umesto konstante `PAGE_SIZE`, kao u `club-list.ts` | samo u sklopu primedbe o parametrima | predlog | korisna |

Ponovljen pregled sa pojašnjenim pravilom dao je tri obavezne primedbe, iste kao zapis, i nijedan predlog. Parametri u `blog-list.ts` su sada obavezni, a poslednji red kaže da je grana već spojena. Dva predloga iz prethodnog čistog pregleda (oznake „rule P2” i „rule P4”, `PAGE_SIZE`) ovog puta nisu nađena.

### #115 `games/licni-ciljevi`

| Primedba | Zapis | Čist pregled | Ocena |
|---|---|---|---|
| nazivi ciljeva na više mesta | obavezno | obavezno | korisna |
| `GoalChallengeKind` umesto `ChallengeKind` | obavezno | obavezno | korisna |
| brojevi 60000 i 1440 | predlog | predlog | korisna |
| `effect()` u `edit-goal.ts:38` | obavezno | nije nađena | korisna |
| projekcija u `GoalReadRepository.cs` | predlog | nije nađena | korisna |
| `GoalRepository.cs:24` i `GoalReadRepository.cs:19`: uslov „aktivan cilj korisnika” napisan dvaput | nije nađena | obavezno | korisna |
| `create-goal.html:1` i `edit-goal.html:1`: vrh stranice bez `.page-header` i oznake modula, protivno `frontend/src/styles/README.md` | nije nađena | obavezno | korisna |
| `create-goal.scss:1` i `edit-goal.scss:1`: lokalna kopija klase `.narrow`, protivno istom README-u | nije nađena | obavezno | korisna |
| `Goal.cs:49`: `Expire` ne koristi parametar `now` | nije nađena | obavezno | korisna |

Poslednji red za spojenu granu ispisan je kako treba.

### Zaključak

Primedbe su tačne, ali jedan pregled ne nalazi sve: čist pregled je propustio `effect()`, a pregled iz prvog kruga četiri obavezne primedbe. Zato „spremna” znači da ovaj pregled nije našao obaveznu primedbu, a ne da je nema.

## Šta još nije provereno

- Brojanje datoteka posle poslednje izmene instrukcija, i #128 sa poslednjom verzijom.
- Granica od 10 primedbi i broj neprikazanih, jer nijedan od tri pull request-a nije dao dovoljno primedbi.
