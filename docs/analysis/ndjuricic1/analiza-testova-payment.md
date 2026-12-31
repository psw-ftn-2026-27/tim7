# Analiza: koliko testovi Payment modula štite od regresija

Zapis razgovora sa agentom (Claude Code), 31.12.2026. Odgovori agenta su neznatno skraćeni, izostavljeni su tehnički koraci (komande i međuporuke), a tekst zadatka je naveden samo ukratko.

**Ukratko**
- **Analiza:** da li testovi Payment modula otkrivaju namerno ubačene greške.
- **Izabrani problem:** plaćanje korpe može da prestane da se čuva u bazi, a svih 212 testova i dalje prolazi.
- **Predlog rešenja:** plaćena demo tura u Exploration modulu i jedan integracioni test uspešnog plaćanja. Isprobano u kopiji, nije uneto u kod.

**Prilozi**
- [rezultati-kvarova.md](rezultati-kvarova.md): ishod svakog kvara
- [prototip/placena-demo-tura.patch](prototip/placena-demo-tura.patch): isprobano rešenje
- [skripte/](skripte/README.md): skripte kojima su kvarovi pravljeni

---

## Potez 1: šta uopšte analizirati

### Student

> Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.
>
> Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
> Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.

### Agent

Pitanje za celu analizu je: **ako neko sutra pokvari ovo ponašanje, da li će neki test pasti, i to iz pravog razloga?** Pokrivenost na to ne odgovara, jer samo beleži da je red izvršen. Koristi se u jednom smeru: niska otkriva rupu, a visoka ne dokazuje ništa.

**Šta analizirati, po važnosti**

1. **Da li je važno ponašanje uopšte testirano?** Polazi se od koda, ne od testova: popišu se domenska pravila i komande, pa se za svaku traži test. Ko čita samo postojeće testove, ne vidi one koji nedostaju. *Primer:* za plaćanje korpe postoje samo odbijanja. Uspešno plaćanje proverava samo jedinični test, pa greška u čuvanju može da prođe neopaženo.
2. **Da li bi provere uhvatile grešku?**
   - Komanda: proverava se i odgovor i upisano stanje u bazi, a ne samo statusni kod.
   - Odbijanje: proverava se da se ništa nije promenilo.
   - Granice: za pravilo „najmanje 100“ testiraju se 99 i 100, a ne 5 i 500.
   - Test odbijanja može da prođe jer je zahtev odbijen zbog *nečeg drugog*.
3. **Da li test pada samo kada treba?** Test vezan za detalje implementacije (tekst poruke, redosled poziva) pada pri refaktorisanju, pa tim prestane da mu veruje. Isto važi za testove zavisne od trenutnog vremena ili redosleda izvršavanja.
4. **Da li je test na pravom nivou i vredan održavanja?** Pravila idu u jedinične testove, a koordinacija u integracione. Test trivijalnog koda i ponovljena provera istog pravila dižu brojke, a ne zaštitu.

**Kako to dokazati**

Čitanje testova daje samo procenu.

Van baze znanja: jači dokaz daje **mutaciono testiranje**. Namerno se pokvari kod (`<` u `<=`, obrisan uslov, izostavljeno čuvanje), pa se pokrenu testovi. Ako svi prođu, našli smo rupu.

**Kako usmeriti pažnju agenta**
- Suziti obim: ima preko 1.000 test metoda. Krenuti od koda gde greška najviše košta: novac, prava pristupa, prelazi stanja, veze među modulima.
- Tražiti dokaz: svaki nalaz navodi test ili kod i konkretnu izmenu koja bi prošla neopaženo.
- Zadati merilo: odeljak „Testing“ u `backend/AGENTS.md` i lekcija o aspektima kvaliteta testa.
- Ne tražiti jednu ocenu, nego spisak rupa po riziku.
- Odvojiti frontend, koji ima samo jedan test fajl.

**Predlog:** početi od modula Payment. Da li ti odgovara?

---

## Potez 2: analiza Payment modula

### Student

> Može, kreni od Payment modula

### Agent

**Nije nabijen coverage, ali testovi ne štite podjednako.** Domenska pravila su solidno zaštićena. Aplikacioni sloj, gde se kupovina stvarno upisuje u bazu, uglavnom nije.

| Provera | Rezultat |
|---|---|
| Postojeći testovi | svih 212 prolazi |
| Pokrivenost | domen 92%, aplikacioni sloj 62% |
| Isključen svaki jednolinijski `if` u domenu, redom | uhvaćeno 52 od 73 (71%) |
| Ciljani kvarovi tamo gde je pri čitanju posumnjano na rupu | uhvaćeno 0 od 36 |

Poslednji red potvrđuje konkretne rupe, ali nije ocena celog modula, jer su ta mesta namerno birana. Od 6 kontrolnih kvarova uhvaćeno je 5, a šesti štiti još jedna provera u kodu.

**Rupe po riziku**

1. **Glavni tokovi mogu da prestanu da rade, a testovi ostaju zeleni.** Čuvanje u bazu je izbačeno iz:
   - dodavanja u korpu, uklanjanja iz korpe i plaćanja
   - sigurne kupovine, njenog uključivanja i isključivanja, i automatskog zaključenja
   - kreiranja, izmene i brisanja popusta, i prihvatanja promocije
   - promene cena u korpama na početku i kraju popusta
2. **Prava pristupa.** Neopaženo prolazi da bilo koji autor izmeni, obriše ili prekine tuđ popust, i da korisnik povuče tuđ zahtev za dopunu.
3. **Ugovor prema drugim modulima.** `HasPurchasedAsync` može da vrati „nije kupljeno“ za običnu kupovinu. Testirana je samo sigurna kupovina, a od ovog ugovora zavise Exploration i Social.
4. **Pravila i granice.** Nisu zaštićeni popust od 0% ili 150%, popust u prošlosti, preklapanje pri izmeni popusta, kupovina sa tačno dovoljno EC i rok za storno (1 h umesto 24 h prolazi, jer se testiraju samo „odmah“ i 25 h).

Deo od 21 preživelog `if`-a nije hitan: to su prazni nazivi ili dvostruke zaštite.

**Zašto je nastala najveća rupa**

Demo ture iz Exploration modula su sve besplatne, pa Payment testovi nemaju turu koju mogu da kupe. Zato su za kupovinu i kreiranje popusta napisana samo odbijanja. Zaključenje sigurne kupovine, promena cena u korpama, brisanje popusta, prava pristupa i ugovor nemaju tu prepreku.

**Šta je dobro**
- Uplate, storniranje i odobravanje dopuna proveravaju i odgovor i bazu.
- Testovi ne proveravaju tekst poruka, pa bi trebalo da dobro podnose refaktorisanje.
- Nema testova koje bi trebalo odmah brisati. Brojni testovi za 401 i 403 su korisni, ali stvaraju utisak da je komanda pokrivena i kada uspešan slučaj nedostaje.

**Predlog redosleda**
1. Dodati testove koji nemaju prepreku: prava pristupa, ugovor, granice i pozadinski poslovi.
2. Dogovoriti se sa Exploration i platformskim timom kako testovi dobijaju plaćenu turu.
3. Zatim dodati po jedan uspešan slučaj za svaku nezaštićenu komandu.

---

## Potez 3: izbor problema

### Student

> *(Nalepljen tekst zadatka: posle analize treba izabrati jedan problem, detaljnije ga razumeti i razraditi rešenje.)*

### Agent

Predlog je problem čuvanja kupovine, jer je najozbiljniji nalaz, a uzrok mu je u granici između modula.

**Šta je problem.** `PayAsync` u `TourPurchasingService` učita korpu i novčanike, pozove `CartCheckout.Pay` i sačuva promene. Kada je čuvanje izbačeno, svih 212 testova je prošlo. Korisnik bi dobio potvrdu, a ne bi dobio turu niti bi mu EC bio skinut.

**Zašto testovi ćute.** Jedinični test proverava samo `CartCheckout` u memoriji. Integracioni testovi plaćanja pokrivaju samo odbijanja, jer Payment preko ugovora vidi samo besplatne demo ture.

| Rešenje | Prednost | Mana |
|---|---|---|
| **A. Plaćena demo tura u Exploration modulu** | Mala izmena, a test prolazi kroz pravi ugovor | Zavisi od demo podataka; treba proveriti da li utiče na testove Exploration modula |
| **B. Payment testovi koriste seed Exploration modula** | Precizno, namensko stanje | Seed i `DbContext` su `internal`, pa treba menjati projekte i jače vezati module |
| **C. Lažni `IExplorationApi`** | Najlakše se piše | Pravila projekta to ne dozvoljavaju, a test ne bi primetio da se pravi ugovor pokvario |

Predlog je **A**, uz dogovor sa Exploration timom. Druge dobre teme su prava pristupa nad popustima i granične vrednosti. Koji problem biraš?

---

## Potez 4: razrada rešenja

### Student

> Biram plaćanje korpe, razradi rešenje sa plaćenom demo turom

### Agent

Rešenje je isprobano u privremenoj kopiji.

| Provera | Rezultat |
|---|---|
| Payment, sa novim testom | svih 213 prolazi |
| Payment, kada se izbaci čuvanje plaćanja | **pada samo novi test** |
| Exploration, sa plaćenom turom | svih 283 prolazi |
| Social, sa plaćenom turom | 292 od 300 prolazi; istih 8 pada i bez izmene |

Za Social je najverovatniji uzrok ugašeni Neo4j. Testovi za Games i Identity nisu pokretani, pa njih treba da potvrdi CI.

**1. Izmena u Exploration modulu (jedan red)**

U `ExplorationModuleInitializer.cs` tura „Biciklom preko Fruške gore“ postaje plaćena:

```csharp
fruskaGora.Publish(new TourPrice(false, 40m));
```

Tura o Petrovaradinskoj tvrđavi mora da ostane besplatna, jer se na nju oslanjaju testovi Payment i Social modula.

**2. Novi test u Payment modulu**

Pomoćna metoda `FindPaidDemoTourAsync` nalazi turu preko ugovora, kao što postojeći testovi već rade sa besplatnom.

```csharp
var tour = await FindPaidDemoTourAsync();
var price = tour.Amount!.Value;
var cart = new ShoppingCart(WellKnownUsers.Explorer);
cart.AddItem(tour.TourId, tour.Name, price, null, tour.AuthorId);
var buyerWallet = new Wallet(cart.UserId);
buyerWallet.Deposit(WellKnownUsers.Administrator, price + 10);
Factory.Reseed<PaymentDbContext>([cart, buyerWallet, new Wallet(tour.AuthorId)]);
var client = Factory.CreateClientFor(cart.UserId, "explorer");

var response = await client.PostAsync("/api/payment/cart/payment", null);
```

Zatim proverava odgovor i četiri posledice u bazi: token sa plaćenom cenom, kupcu ostaje 10 EC, autor dobija cenu, korpa je prazna. Ceo test je u [patch fajlu](prototip/placena-demo-tura.patch).

**Zašto baš ovako**
- Cena se čita iz ture, pa test ne pada ako Exploration promeni 40 u 60.
- Test ide kroz pravi ugovor, pa otkriva i grešku na spoju dva modula.
- Ista tura otključava i ostale uspešne slučajeve: dodavanje u korpu, sigurnu kupovinu, popuste i promocije.

**Mane**
- Test zavisi od naziva demo ture. Ako ga neko promeni, test pada iako plaćanje radi.
- Izmena je u tuđem modulu, pa je potreban dogovor sa Exploration timom.
- Demo ture se dodaju samo u praznu bazu, pa će je kolege lokalno videti tek kada bazu naprave ponovo.

**Otvoreno pitanje:** test pokriva korpu sa jednom turom. Koju grešku u `Pay` ne bi primetio, a otkrila bi je korpa sa dve ture različitih autora?

---

## Potez 5: odluka

### Student

> Neka ostane samo predlog u dokumentu analize

### Agent

Kod aplikacije i testova nije menjan. Rešenje je sačuvano kao predlog u ovom dokumentu i u patch fajlu.

---

## Potez 6: odgovor na otvoreno pitanje

Pitanje iz poteza 4: koju grešku bi otkrila tek korpa sa dve ture različitih autora?

### Student

> greška bi bila da sav novac ode jednom autoru

### Agent

Tačno. U petlji u `CartCheckout.Pay` svaka stavka ide svom autoru:

```csharp
ownerWallets.First(wallet => wallet.UserId == item.OwnerId).Earn(item.EntityId, item.Price(), now);
```

Ako bi neko to skratio u `ownerWallets.First().Earn(...)`, prvi autor bi dobio sav novac. Sa jednom turom postoji samo jedan autor, pa je `First()` slučajno uvek pravi i test prolazi.

Test koji ovo otkriva treba da:
- ima dve ture **različitih autora**
- proverava **stanje svakog autora posebno**, jer bi zbir i dalje bio tačan
- koristi **različite cene**, npr. 40 i 25, jer sa istim cenama ne bi primetio da su autori zamenili zarade

Mesto mu je u jediničnim testovima (`CartCheckoutTests`): raspodela novca je domensko pravilo, pa ne traži ni bazu ni drugu demo turu. Integracioni test sa jednom turom ostaje da dokaže da se kupovina stvarno čuva.

Ovaj test je samo predlog i nije isproban.
