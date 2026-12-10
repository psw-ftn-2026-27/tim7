# Testna baza podataka

## Kada se primenjuje

Kada integracioni testovi padaju zbog problema sa bazom podataka: greške sa konekcijom, zauzetošću baze ili zbog tabela ili kolona koje nedostaju. Kako se pišu sami testovi objašnjavaju lekcije [Integracioni testovi](../knowledge-base/testovi/4-integracioni-testovi.md) i [Platformski radni okvir za testove](../knowledge-base/testovi/5-platformski-radni-okvir-za-testove.md), a obavezna pravila navodi odeljak Testing u dokumentu `backend/AGENTS.md`.

## Kako sistem radi

Integracioni testovi ne koriste razvojnu bazu `explorer`. Svaki test projekat kroz `ExplorerApiFactory` dobija sopstvenu bazu po imenu `explorer-test-<modul>` (npr. `explorer-test-exploration`):

- Baza se automatski **obara i ponovo kreira jednom po pokretanju testova**, a migracije primenjuje aplikacija pri podizanju test host-a. Sadržaj baze podataka bi zato uvek trebalo da bude svež.
- **Podaci se vraćaju na početno stanje pre svakog testa** (`Reseed`, sa seed podacima modula), pa testovi ne zavise jedni od drugih. `Reseed` prazni i ponovo puni samo tabele modula čiji su testovi, a tabele ostalih modula ne dira.
- Konekcija je ista kao razvojna (`localhost:5432`, `postgres`/`admin`); menja se samo ime baze.

Posledica za svakodnevni rad: u testnu bazu se ništa ne dodaje ručno i ništa se iz nje ne čuva. Slobodno je otvorite u pgAdmin-u da pogledate šta je test ostavio, ali računajte da sledeće pokretanje testova briše sve.

### Graf baza

Modul Identity prihvaćena praćenja čuva i u graf bazi Neo4j. Za nju testovi nemaju posebnu bazu, jer lokalna Neo4j instanca ima samo jednu korisničku bazu:

- Testovi koriste **istu Neo4j instancu kao aplikacija** (`bolt://localhost:7687`, `neo4j`/`admin`).
- **Pre svakog integracionog testa modula Identity graf se briše** i ponovo puni prihvaćenim praćenjima iz seed podataka, pa stanje i dalje ulazi samo kroz seed.
- Testovi ostalih modula podižu celu aplikaciju, pa i oni zahtevaju pokrenut Neo4j, ali graf ne brišu.

Posledica za svakodnevni rad: razvojni graf se sme obrisati u svakom trenutku, kao i razvojna baza. Posle pokretanja testova u grafu ostaju praćenja testnih korisnika, ali to ne treba čistiti ručno. U razvoju aplikacija pri svakom pokretanju prazni graf i u njega prepisuje sva prihvaćena praćenja iz PostgreSQL baze (podešavanje `Neo4j:RebuildOnStartup` u `appsettings.Development.json`), pa je posle ponovnog pokretanja graf ponovo razvojni. Testovi to podešavanje isključuju, jer svi testni projekti istovremeno pokreću aplikaciju nad istim grafom.

## Česti padovi i rešenja

- **Svi integracioni testovi padaju uz grešku o konekciji na `localhost:7687` ili o prijavi u Neo4j** — Neo4j instanca nije pokrenuta ili njena lozinka nije `admin`. Vidite protokol [Podešavanje radne stanice](podesavanje-radne-stanice.md).
- **`Connection refused` na sve integracione testove** — PostgreSQL servis nije pokrenut. Pokrenite ga (Windows: Services → postgresql), pa ponovo pokrenite testove.
- **`28P01: password authentication failed`** — lozinka korisnika `postgres` nije `admin`. Uskladite lozinku kroz pgAdmin; konekcioni string u kodu se ne menja.
- **Pad pri kreiranju baze, baza „is being accessed by other users"** — obaranje baze prekida i zatečene konekcije (`WITH FORCE`), ali konekciju u kojoj vi držite otvorenu transakciju iz pgAdmin-a ili prethodno zaglavljen test proces ume da nadživi to. Zatvorite pgAdmin konekcije na testnu bazu i proverite da nije ostao zombi `dotnet`/`testhost` proces.
- **`relation ... does not exist` ili nedostaje kolona** — kod i migracije nisu usklađeni: izmenili ste model, a niste dodali migraciju, ili je grana koju ste povukli donela model bez svoje migracije. Vidite protokol [Migracije: lokalni rad](migracije-lokalni-rad.md).
- **Test pada samo kada se pokrene ceo skup, pojedinačno prolazi** — neki test je ostavio trag koji `Reseed` ne briše. Prvi mogući uzrok je test koji je upisao redove u tabele drugog modula, npr. pozivom njegove krajnje tačke, jer `Reseed` ne prazni te tabele. Drugi mogući uzrok je test koji poziva domensku metodu direktno nad instancom iz klase početnih podataka (npr. `TourSeed.PublishableRiverside.Publish()`). Instanca je statička i deli je ceo skup testova, pa svaki naredni `Reseed` upisuje izmenjeno stanje. U oba slučaja greška je u testu: podaci koji su testu potrebni dolaze isključivo iz seed-a, a test menja stanje samo kroz krajnju tačku koju ispituje.
