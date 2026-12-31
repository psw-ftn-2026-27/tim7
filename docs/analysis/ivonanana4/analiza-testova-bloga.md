# Da li testovi čuvaju pripremljen blog nakon ture?

- **Vrsta analize:** efektivnost automatskih testova da pronađu regresije
- **Obim:** serverski deo jedne funkcionalnosti modula Social, „Pripremljen blog nakon završene ture“
- **Analiziran kod:** grana `social/blog-na-mapi`, commit `9a6f3e8`
- **Datum:** 31. 12. 2026.

Dokument je sažetak razgovora sa agentom (Claude Code). Poruke studentkinje su prepričane, a rezultati su prepisani iz pokretanja testova.

## Rezultat ukratko

Bez kvara prolazi svih 335 testova modula. Od 28 namerno napravljenih kvarova testovi su primetili 13, a 15 nisu. Najslabije su zaštićeni raspoređivanje slika i sve što istraživač vidi pre objave.

## Potez 1: šta tačno analizirati

Studentkinja je nalepila tekst zadatka. Agent je predložio testove njene poslednje funkcionalnosti i cilj razložio na četiri pitanja:

1. **Da li testovi primete pokvareno pravilo?** Pokrivenost kaže samo da se red izvršio, a ne da neko proverava ishod.
2. **Koja pravila nemaju test?** Čitanjem su izdvojena tri sumnjiva mesta: redosled slika, premeštanje slike sa tačke na tačku i spisak blogova koji čekaju.
3. **Da li test proverava ono što mu piše u nazivu?**
4. **Da li bi test pao i kad greške nema?** Na primer, zato što proverava tačan tekst poruke.

Izvan obima su procenat pokrivenosti, brzina, klijent (za njega se testovi po dogovoru ne pišu) i drugi moduli.

## Potez 2: merenje

Studentkinja je odobrila analizu. Agent je na kopiji koda kvario po jedno pravilo i pokretao testove (engl. *mutation testing*). Nije uveden nov alat: kvarove ubacuje mala skripta, a uključuje ih promenljiva okruženja.

| Kvar | Šta je pokvareno | Testovi |
|---|---|---|
| K01 | Blog bez slike i rečenice može da se objavi | primetili |
| K02 | Rečenica se ne računa kao sadržaj | primetili |
| K03 | Objavljen pripremljen blog može da se menja | primetili |
| K04 | Pripremljen blog posle objave ostaje „čeka“ | primetili |
| K05 | Slika uvek ide na kraj, bez obzira na izabrano mesto | **nisu** |
| K06 | Ne proverava se da li mesto slike postoji | **nisu** |
| K07 | Premeštena slika ostaje i na staroj tački | **nisu** |
| K08 | Slika skinuta sa tačke nestaje | **nisu** |
| K09 | Može da se stavi slika koju blog nema | **nisu** |
| K10 | Nove slike brišu ranije neraspoređene | **nisu** |
| K11 | Rečenica od samih razmaka važi kao sadržaj | **nisu** |
| K12 | Slike izbačene tačke vraćaju se među neraspoređene | primetili |
| K13 | Slika za nepostojeću tačku ide na prvu tačku | primetili |
| K14 | Naslov može da bude prazan | **nisu** |
| K15 | Blog objavi mesto tačke koja nije javna | primetili |
| K16 | Blogu od ture ne može da se promeni naslov, jer nema opis | primetili |
| K17 | Istraživač može da menja tuđ pripremljen blog | primetili |
| K18 | Prva izmena se ne sačuva | primetili |
| K19 | Objavljen blog se ne sačuva | primetili |
| K20 | Pri nastanku bloga sve tačke postanu javne | **nisu** |
| K21 | Istraživač može da vidi tuđ pripremljen blog | primetili |
| K22 | Objavljen blog ostaje na spisku koji čeka | **nisu** |
| K23 | Blog nestane sa spiska posle prve izmene | **nisu** |
| K24 | Pripremljen blog je prazan dok se ne sačuva prva izmena | **nisu** |
| K25 | Tačke pripremljenog bloga su obrnutim redom | **nisu** |
| K26 | Odeljci objavljenog bloga su obrnutim redom | primetili |
| K27 | Stari blog bez odeljaka obara čitanje | **nisu** |
| K28 | Čišćenje ne zna za slike na tačkama pripremljenog bloga, pa bi ih obrisalo | **nisu** |

Propusti su provereni na dva načina:
- Sa svih 15 neprimećenih kvarova uključenih odjednom i dalje prolazi svih 335 testova.
- Za svaki je napisan probni test koji bez kvara prolazi, a sa njim pada. To znači da nijedan od njih nije bezazlena izmena.

## Potez 3: šta rezultat znači

Studentkinja je prepustila agentu da sam dovrši analizu, pa su uzroci i redosled ispod **predlog agenta**.

### Zašto su rupe baš tu

- **Testovi prate spisak pravila, a ne ponašanje.** Premeštanje slike je u specifikaciji korak u odeljku „Ponašanje“, ali nije među pravilima P1 do P8. Zato nije ni došlo na spisak testova (K05 do K10).
- **Čitanje pre objave ima test samo za odbijanje.** Proverava se da istraživač ne vidi tuđ blog, a nigde da vidi svoj (K22 do K25).
- **Test proverava jednu kariku, a ne prenos između njih.** Agregat ispravno sakriva mesto tačke koja nije javna (K15), ali niko ne proverava da taj podatak uopšte stigne iz modula Exploration (K20).
- **Naziv obećava više od provere.** Test `Explorer_publishes_the_prepared_blog_so_it_is_among_the_published_blogs_and_no_longer_waits` proverava status u bazi, a ne spisak koji istraživač vidi. Zato K22 prolazi.

### Šta je dobro

- Svi kvarovi koji se tiču pristupa tuđem blogu i zabrane izmene posle objave su primećeni.
- Nijedan od pregledanih testova funkcionalnosti ne proverava tekst poruke, pa ne bi pali zbog preformulisane poruke.

### Kojim redom popravljati

1. **K20:** mesto tačke koja nije javna završilo bi u blogu koji svi čitaju, a time i deo ture koja se plaća. Dovoljna je jedna provera više u postojećem testu `First_change_creates_the_prepared_blog_of_a_completed_tour`.
2. **K28:** korisnik bi trajno izgubio slike. U dizajnu je odlučeno da se to proverava ručno, ali ručna provera ne štiti od kasnije izmene.
3. **K22 do K25:** jedan integracioni test spiska i jedan test čitanja sopstvenog pripremljenog bloga čuvali bi glavno obećanje funkcionalnosti.
4. **K05, K07, K08 i K09:** kratki jedinični testovi za premeštanje slika.
5. **K27:** ova greška se stvarno desila tokom razvoja i nađena je ručno, a posle ispravke nije dodat test.

K06, K10, K11 i K14 imaju manju posledicu, pa mogu da sačekaju. Cilj nije da svaki kvar ima svoj test, nego da test postoji tamo gde bi greška skupo koštala.

## Ograničenja

- Mesta za kvarove je birao agent, pa odnos 13 od 28 nije ocena celog modula.
- Nije kvarena prijava ni provera uloge, pa analiza ne govori o testovima za neprijavljenog korisnika i administratora.
- Nije kvaren deo u modulu Exploration, koji daje završene prolaske i obiđene tačke.
- Kod funkcionalnosti nije menjan. Predloženi testovi još nisu dodati.

## Propratni sadržaj

- `skripte/pokvari.py` ubacuje kvarove u kopiju koda.
- `skripte/pokreni.sh` pokreće testove za zadate kvarove.
- `prototipovi/ProbaPravila.cs` i `prototipovi/ProbaServera.cs` su probni testovi za 15 neprimećenih kvarova. Nisu deo projekta i ne prevode se sa njim.
