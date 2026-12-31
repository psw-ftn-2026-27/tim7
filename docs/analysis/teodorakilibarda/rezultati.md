# Efektivnost testova modula Exploration

Analiza je rađena nad commitom `cd8d2d5`, za `Tour`, izvođenje ture i prateće servise. U kopiju koda ubačeno je
20 namernih grešaka (mutanata). Testovi su uhvatili 5, a 15 je preživelo. Mutanti su birani na sumnjivim
mestima, pa odnos 5/20 nije ocena celog modula. Mutanti koje su uhvatili jedinični testovi nisu puštani
kroz integracione, a servisni (S) su puštani samo kroz integracione.

| Oznaka | Izmena | Ishod | Tumačenje |
|---|---|---|---|
| D01 | ključna tačka se priznaje na 60 m umesto na 50 m | uhvaćen | |
| D03 | ista ključna tačka može da se završi dvaput | preživeo | nedostižno kroz aplikaciju |
| D04 | ključna tačka se završava i u neaktivnoj sesiji | preživeo | nedostižno kroz aplikaciju |
| D05 | završena sesija prihvata izmene kao aktivna | preživeo | nedostižno kroz aplikaciju |
| D06 | nastavljanje se odbija tačno posle 7 dana | uhvaćen | |
| D07 | pri nastavljanju se gubi period stare sesije | preživeo | samo stari podaci bez putanje |
| D08 | period stare sesije počinje od sada | preživeo | samo stari podaci bez putanje |
| D09 | objava bez vremena prevoza | preživeo | **rupa** |
| D10 | minimalan opis 50 umesto 100 znakova | preživeo | **rupa** |
| D11 | objava sa jednom ključnom tačkom | uhvaćen | |
| D12 | ponovno aktiviranje bez pravila za objavu | preživeo | nedostižno: arhivirana tura već ispunjava pravila |
| D13 | priznaje se sopstvena razglednica | uhvaćen | |
| S01 | pokretanje: tura nikad nije kupljena | preživeo | **rupa** |
| S02 | pokretanje: tura je uvek kupljena | preživeo | **rupa** |
| S03 | nastavljanje: tura nikad nije kupljena | preživeo | **rupa** |
| S04 | provera pozicije: tura nikad nije kupljena | preživeo | **rupa** |
| S05 | nastavljanje: tura je uvek kupljena | uhvaćen | |
| S06 | najstarija sesija umesto najnovije | preživeo | **rupa** |
| S07 | ponovno aktiviranje ne otključava čet | preživeo | **rupa** |
| S08 | ponovno aktiviranje ne proverava naraciju | preživeo | **rupa** |

## Problem u fokusu: provera kupovine

Jedinični testovi sami prosleđuju `hasPurchased`, pa ne primećuju kada servis prosledi pogrešnu vrednost.
Nijedan integracioni test izvođenja ture nema turista koji je kupio turu.

Rešenje su četiri integraciona testa sa kupovinom u početnim podacima. U `prototip/predlozeni-testovi.patch`
su ti testovi i dva jedinična, za D09 i D10. Prolaze na ispravnom kodu i padaju na mutantima D09, D10, S01, S02,
S03, S04 i S06. Prototip u uspešnim slučajevima proverava samo status, pa pre ugradnje treba dodati proveru baze.
On otvara `Payment.Infrastructure` za `Exploration.Tests`, što traži dogovor sa timom za Payment i platformskim timom.

Rešenja za S07 i S08 nisu isprobana.

## Otvoreno pitanje

`Tourist_gets_the_statistics_of_only_their_own_ended_sessions` je jednom pao bez ijednog mutanta (razdaljina
0,4078 umesto 0,2719), a zatim je prošao 12 puta zaredom. Uzrok nije nađen; pokušaj sa izjednačenim vremenima
tačaka nije ponovio grešku.
