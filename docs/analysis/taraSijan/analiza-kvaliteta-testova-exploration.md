# Analiza kvaliteta automatskih testova: modul Exploration

Pitanje analize: da li imamo samo visoku pokrivenost koda ili testove koji stvarno štite od regresije.

## 1. Šta smo odlučili da analiziramo

Cilj testiranja je održiv rast, a ne broj testova. Zato analiza odgovara na jedno pitanje: ako neko pokvari ponašanje, hoće li neki test pasti, i ako neko samo preuredi kod, hoće li test pasti bez razloga. Pet konkretnih tačaka:

1. **Zaštita od regresija.** Pada li test kad se pravilo pokvari? Pokrivenost to ne meri, jer kaže samo da je red izvršen.
2. **Kvalitet provera.** Testovi bez provere, provera samo statusnog koda, provera teksta poruke umesto vrste greške.
3. **Otpornost na refaktorisanje.** Testovi vezani za detalje implementacije.
4. **Nivo na kojem test stoji.** Pravilo agregata treba da ima jedinični test, koordinacija integracioni; trivijalan kod ne treba test.
5. **Cena održavanja.** Brzina, deljeno stanje, ponavljanje podešavanja.

Van baze znanja: najjači način za prvu tačku je mutaciono testiranje, gde se kod namerno kvari i gleda da li neki test pada. Alat za .NET (Stryker.NET) bi bila nova tehnologija u projektu, pa je urađena ručna varijanta na uzorku od 17 pravila.

## 2. Obim modula

- 265 testova: oko 110 jediničnih i oko 155 integracionih. Domen je pokriven jediničnim testovima, koordinacija integracionim.
- Nijedan test nema nula provera. Tekst poruke greške se ne proverava ni u jednom testu.
- 53 integraciona testa proveravaju samo statusni kod. Oko 40 su odbijanja zbog uloge (anonimni korisnik, administrator), koja je projekat tražio. Zato oko petine broja testova čini isti obrazac ponovljen po komandi i broj testova nije mera zaštite.

## 3. Pokrivenost

Izmereno alatom za pokrivenost nad celim skupom testova modula (296 testova prolazi):

| Projekat | Linije | Grananja |
|---|---|---|
| Exploration.Api | 87% | 100% |
| Exploration.Application | 89% | 66% |
| Exploration.Domain | 94% | 89% |
| Exploration.Infrastructure | 98% | 88% |

Visoka pokrivenost linija, niža u granama. Sama po sebi ne odgovara na pitanje o zaštiti, pa smo kvarili pravila.

## 4. Ručno kvarenje pravila (17 proba)

Svaki kvar je urađen jedan po jedan, uz pokretanje svih testova modula i vraćanje koda posle svake probe.

| Kvar pravila | Ishod |
|---|---|
| Objava ture dozvoljena samo za nacrt (provera uklonjena) | uhvaćen |
| Najmanji broj ključnih tačaka za objavu (`<` u `<=`) | uhvaćen |
| Najmanja dužina opisa za objavu (`<` u `<=`) | uhvaćen |
| Arhiviranje briše vreme objave (uklonjeno) | uhvaćen |
| Autor ture se u četu može utišati (provera uklonjena) | **prošao neopaženo** |
| Recenzija traži više od najmanjeg procenta (`>` u `>=`) | uhvaćen |
| Rok neaktivnosti za recenziju (`>` u `>=`) | uhvaćen |
| Plaćena tura se pokreće bez kupovine | uhvaćen |
| Doseg tačke pri tačno 50 m (`<=` u `<`) | **prošao neopaženo** |
| Cena veća od nule (`<=` u `<`) | uhvaćen |
| Tuđa tura se tretira kao svoja (servis ture) | uhvaćen |
| Tuđa tura se tretira kao svoja (servis ključnih tačaka) | uhvaćen |
| Zona: najmanji broj upita (`>=` u `>`) | uhvaćen |
| Zona: prosek rezultata (`<` u `<=`) | **prošao neopaženo** |
| Pokrivena zona: početna tačka sa 2. umesto 1. ključne tačke | prošao neopaženo, ali proba je bila nepotpuna (vidi 5) |
| „Pre / posle": prva objavljena tura (`Min` u `Max`) | uhvaćen |
| Tura iz zone: zamenjeni red i kolona | uhvaćen |

Uhvaćeno je 13 od 17. Rezultat važi za ovaj uzorak, a ne kao procenat kvaliteta celog modula.

## 5. Ispravka sopstvenog nalaza

Kvar „početna tačka sa 2. ključne tačke" nije bio ispravno napravljen: zamenjeno je čitanje samo geografske širine, a u probnim turama su širine prve i druge tačke iste. Zato test nije imao šta da primeti, i nalaz nije dokaz rupe. Ispravna proba (zamena na obe linije) je prekinuta pre ishoda, pa ostaje neproverena.

## 6. Diskusija: autor u četu ture

Prvobitni zaključak bio je da pravilo „autor ne sme da bude utišan" nema test. Provera koda je to ispravila:

- Server pravilo nameće: `TourChatService.MuteAsync` poziva `Chat.Mute`, koji odbija utišavanje privilegovanog učesnika (autor ture je privilegovan). Pravilo ima jedinični test u `Shared.UnitTests` (`ChatModerationTests`), pa je zaštićeno.
- Metoda `Tour.CanBeMutedInChat` ne nameće ništa, nego puni polje `AuthorCanBeMuted` koje klijent koristi za prikaz dugmeta „Utišaj". Nijedan test u Exploration modulu to polje ne proverava.
- Šteta pri kvaru te metode je mala: dugme bi se pojavilo uz autorove poruke, klik bi vratio grešku sa servera, a autor se i dalje ne bi mogao utišati.

Odluka: napisati test, uprkos maloj vrednosti.

## 7. Napisano i predloženo

**Napisano:** jedinični test `Author_of_a_published_tour_cannot_be_muted_in_its_chat` u `Unit/Tours/TourTests.cs`. Prolazi na ispravnom kodu, a pada kad se provera `userId != AuthorId` ukloni.

**Predloženo, ne napisano:**
- Integracioni test da zona sa prosekom rezultata tačno 3 nije istaknuta (granica pravila isticanja zone, uz nov seed).
- Ponoviti ispravnu probu za početnu tačku pokrivene zone pre pisanja bilo kakvog testa; verovatno je pravilo već zaštićeno.

Doseg tačke pri tačno 50 m je granica na realnom broju koja se praktično ne može testirati i ocenjena je kao zanemarljiva.

## 8. Zaključci

- Brojke u modulu su bolje nego što pokrivenost sugeriše: većina pravila je zaštićena, ali kvar može da prođe tamo gde je metoda izvršena a ništa ne proverava.
- Novije pravila (zone) imaju slabije granice nego starija pravila domena.
- Broj testova ne treba čitati kao meru, jer petinu čine isti odbijeni zahtevi po ulozi.
- Ograničenja: samo 17 kvarova, jedan modul, nijedan klijentski test (klijent nema testove po pravilima projekta).
