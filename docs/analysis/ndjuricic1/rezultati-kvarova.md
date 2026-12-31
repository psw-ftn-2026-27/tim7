# Rezultati ciljanih kvarova

Svaki kvar je uključen zasebno, pa je pokrenuto svih 212 testova Payment modula. K1 do K6 su kontrolni.

| Oznaka | Kvar | Ishod |
|---|---|---|
| K1 | uplata se ne cuva | uhvaćen |
| K2 | odobrenje se ne cuva | uhvaćen |
| K3 | odustajanje se ne cuva | uhvaćen |
| K4 | kupovina sopstvene ture | uhvaćen |
| K5 | provera stanja pri placanju (Spend i dalje stiti) | **preživeo** |
| K6 | storno bez roka | uhvaćen |
| A1 | dodavanje u korpu se ne cuva | **preživeo** |
| A2 | uklanjanje iz korpe se ne cuva | **preživeo** |
| A3 | placanje korpe se ne cuva | **preživeo** |
| A4 | sigurna kupovina se ne cuva | **preživeo** |
| A5 | zakljucenje sigurnih kupovina se ne cuva | **preživeo** |
| A6 | ukljucivanje sigurne kupovine se ne cuva | **preživeo** |
| A7 | iskljucivanje se ne cuva | **preživeo** |
| A8 | izmena popusta se ne cuva | **preživeo** |
| A9 | brisanje popusta se ne cuva | **preživeo** |
| A10 | pocetak popusta ne menja korpe | **preživeo** |
| A11 | kraj popusta ne menja korpe | **preživeo** |
| A12 | kreiranje popusta se ne cuva | **preživeo** |
| A13 | prihvacena promocija se ne cuva | **preživeo** |
| W1 | korpa ignorise aktivan popust | **preživeo** |
| W2 | tura iz sigurne kupovine moze da se plati ponovo | **preživeo** |
| W3 | ugovor: obicno kupljena tura nije dostupna | **preživeo** |
| W4 | ugovor: lista kupljenih bez obicnih kupovina | **preživeo** |
| W5 | bilo ko povlaci tudj zahtev | **preživeo** |
| W6 | bilo ko zavrsava tudj popust | **preživeo** |
| W7 | prikaz korpe: ukupna cena 0 | **preživeo** |
| W8 | ponuda: pogresno raspolozivo stanje | **preživeo** |
| D1 | placanje prazne korpe | **preživeo** |
| D2 | granica: tacno dovoljno EC se odbija | **preživeo** |
| D3 | granica: sigurna kupovina sa tacno dovoljno EC | **preživeo** |
| D4 | granica: rok za storno 1h umesto 24h | **preživeo** |
| D5 | popust 0% ili 150% | **preživeo** |
| D6 | popust u proslosti | **preživeo** |
| D7 | popust bez proizvoda | **preživeo** |
| D8 | bilo ko menja tudj popust | **preživeo** |
| D9 | bilo ko brise tudj popust | **preživeo** |
| D10 | bilo ko prekida tudj popust | **preživeo** |
| D11 | izmena popusta dozvoljava preklapanje | **preživeo** |
| D12 | izmena popusta se sudara sama sa sobom | **preživeo** |
| D13 | upozorenje 1h umesto 24h pre roka | **preživeo** |
| D14 | autorove kupovine se broje kao prodaja | **preživeo** |
| D15 | predlog promocije broji i kupovine | **preživeo** |

# Isključivanje svakog jednolinijskog `if`-a u domenu

Od 73 uslova uhvaćeno je 52: 51 jediničnim testovima i još jedan integracionim (tuđ proizvod u `SalesCalculator`). Preživeo je 21:

| Fajl | Uslov |
|---|---|
| TopUpApproval | zahtev nije na čekanju (štiti i `TopUpRequest`) |
| OrderItem | prazan naziv; cena <= 0; snižena cena <= 0 |
| ShoppingCart | stavka nije u korpi |
| CartCheckout | prazna korpa; vlasnik bez novčanika; nedovoljno EC (štiti i `Wallet.Spend`) |
| SafePurchaseCheckout | kupovina nije zaključena |
| Discount | bez proizvoda; procenat van 1 do 99; početak u prošlosti |
| DiscountedProduct | prazan naziv |
| SafePurchase | puna cena <= 0 |
| RequestedTour | prazan naziv |
| Reservation | negativan iznos |
| Transaction | uplata za entitet; iznos <= 0 za kupovinu i zaradu |
| Wallet | uplata ne pripada novčaniku; rezervacija veća od raspoloživog; rezervacija ne postoji |
