# Analiza efektivnosti automatskih testova

**Modul:** Payment (prodaja, promocije i popusti)
**Datum:** 31. 12. 2026.
**Analizirana verzija:** `5616be6` sa grane `development`

Dokument čuva razgovor sa agentom o analizi. Odgovori agenta su sažeti, a poruke studenta su navedene doslovno, osim teksta zadatka koji je student nalepio.

## Potez 1: šta analizirati

**Student** je nalepio tekst zadatka „Analiza kvaliteta softvera uz agente".

**Agent** je predložio efektivnost testova i glavno pitanje: ako neko sutra pokvari kod, da li će neki test pasti? Pokrivenost to ne govori, jer meri samo da li je red izvršen. Kriterijumi:

1. **Zaštita pravila:** svako poslovno pravilo ima test koji pada kad se pravilo prekrši.
2. **Jačina provera:** test proverava tačan rezultat, a ne samo da nije bilo greške.
3. **Granični slučajevi:** nula prodaja, prvi i poslednji dan perioda, izjednačenje.
4. **Uspešan ishod komandi:** proverava se šta je upisano u bazu, a ne samo odbijanja.
5. **Otpornost na refaktorisanje:** test ne pada kad se promeni samo unutrašnjost koda.

Postupak je ručno mutaciono testiranje: kod se namerno pokvari na jednom mestu i pokrenu se testovi. Ako svi prođu, nađena je rupa. Peti kriterijum na ovaj način nije meren.

## Potez 2: rezultati

**Student** je nalepio uputstvo za predaju rezultata, a agent je zatim sproveo analizu.

Bez mutacija prolazi svih 212 testova modula Payment. Od 27 mutacija testovi su otkrili 12, a 15 je prošlo neprimećeno. Mesta je birao agent, pa odnos 12 od 27 nije ocena celog modula.

| Mutacija | Šta je pokvareno | Ishod |
|---|---|---|
| M01 | Predlažu se četiri proizvoda umesto tri | otkrivena |
| M02 | Biraju se najjeftiniji umesto najskupljih | otkrivena |
| M03 | Predloženi popust traje 7 dana umesto 14 | otkrivena |
| M04 | Predloženi popust je 40% umesto 50% | otkrivena |
| M05 | U broj prodaja za predlog ulaze i transakcije koje nisu zarada | **prošla** (verovatno bezopasna) |
| M06 | U broj prodaja za predlog ulaze i prodaje van perioda | otkrivena |
| M07 | Isti kupac se broji više puta | otkrivena |
| M08 | Popust na jednu turu računa se za sve ture | otkrivena |
| M09 | Poslednji dan ne ulazi u period | otkrivena |
| M10 | Obračun prodaje uključuje i kupovine samog autora | **prošla** |
| M11 | Ne proverava se da li popustom upravlja njegov autor | otkrivena |
| M12 | Dozvoljen je popust bez proizvoda | **prošla** |
| M13 | Dozvoljen je popust od 100% | **prošla** |
| M14 | Dozvoljen je početak popusta u prošlosti | **prošla** |
| M15 | Odbija se popust od tačno 14 dana | otkrivena |
| M16 | Popust se pri izmeni „preklapa" sam sa sobom | **prošla** |
| M17 | Preklapanje se računa i za različite proizvode | **prošla** |
| M18 | Izmena popusta ne proverava preklapanje | **prošla** |
| M19 | Prihvaćena promocija se ne čuva | **prošla** |
| M20 | Početak i kraj prihvaćene promocije se ne zakazuju | **prošla** |
| M21 | Kreiran popust se ne čuva | **prošla** |
| M22 | Izmena popusta se ne čuva | **prošla** |
| M23 | Popust se ne briše | **prošla** |
| M24 | Početak kreiranog popusta se ne zakazuje | **prošla** |
| M25 | Upit za predlog vraća pogrešnu cenu | **prošla** |
| M26 | Raniji kraj popusta se ne čuva | otkrivena |
| M27 | Analitika ne učitava popuste | otkrivena |

### Problemi i predlozi

1. **Komande mogu da ne urade ništa, a testovi prolaze** (M19 do M25). Predlog: integracioni test uspešnog scenarija koji posle zahteva čita bazu, i test upita koji proverava cene.
2. **Granice popusta nisu proverene** (M12 do M14). Predlog: jedinični testovi za prazan spisak, 0% i 100%, i početak u prošlosti.
3. **Preklapanje nije dovoljno provereno** (M16 do M18). Predlog: tri jedinična testa za `DiscountPlanning`.
4. **Obračun ne proverava kupovine samog autora** (M10). Predlog: u test novčanika dodati i jednu kupovinu.

## Potez 3: komanda koja ne sačuva popust

**Agent** je predložio problem 1 za fokus i objasnio uzrok: demo ture nemaju cenu, pa testovi modula Payment nemaju turu koja može na popust. Zato za prihvatanje promocije postoje samo testovi odbijanja. Pitao je da li test da napravi pravu turu u modulu Exploration ili da mu se podmetne lažan odgovor, i šta je dobro, a šta loše kod izbora.

**Student:** „podmetnemo lažan odgovor, jer ne zavisimo od Exploration modula"

**Agent** je isprobao dve varijante:

- **A:** test dobija lažan `IExplorationApi` koji vraća jednu plaćenu turu.
- **B:** među demo ture modula Exploration dodaje se jedna plaćena, a test je nalazi kroz pravi ugovor.

| Mutacija | Ranije | A | B |
|---|---|---|---|
| M19: prihvaćen popust se ne čuva | prošla | otkrivena | otkrivena |
| M25: pogrešna cena u predlogu | prošla | otkrivena | otkrivena |
| M20: početak i kraj se ne zakazuju | prošla | prošla | prošla |

Sa oba prototipa i bez mutacija prolaze svi testovi modula Payment (216) i Exploration (283).

- **Prednost A:** test ne zavisi od podataka drugog modula i sam bira cenu.
- **Mana A:** ako Exploration promeni ponašanje, lažna zamena vraća staro, pa test prolazi iako aplikacija ne radi.
- **Pravilo projekta:** `backend/AGENTS.md` dozvoljava zamene samo za spoljne sisteme bez testne verzije, a nikad za klase unutar aplikacije.

**Student** je na predlog da se izabere varijanta B odgovorio: „sve moze"

## Zaključak

Bira se varijanta B. Rešenje nije ugrađeno u aplikaciju, već postoji samo kao prototip.

- Izmena demo podataka je u modulu Exploration, pa se dogovara sa timom koji ga održava.
- Zakazivanje (M20 i M24) ostaje neprovereno, jer testovi modula Payment ne vide zakazane poslove. To je pitanje za platformski tim.
- Prototipovi pokrivaju prihvatanje promocije i upit za predlog. Kreiranje, izmena i brisanje popusta (M21 do M23) traže svoje testove po istom principu.

## Propratni sadržaj

- [`mutacije.py`](mutacije.py): skripta koja ugrađuje prekidače za svih 27 mutacija
- [`prototipovi/VarijantaALaznaZamenaTests.cs`](prototipovi/VarijantaALaznaZamenaTests.cs): testovi sa lažnom zamenom
- [`prototipovi/VarijantaBDemoTuraTests.cs`](prototipovi/VarijantaBDemoTuraTests.cs): testovi sa plaćenom demo turom
- [`prototipovi/varijanta-b-demo-tura.patch`](prototipovi/varijanta-b-demo-tura.patch): plaćena demo tura koja je potrebna varijanti B
