# Bekap i vraćanje podataka

## Kada se primenjuje

Kada platformski tim podešava bekap na serveru, kada vam treba bekap van dnevnog rasporeda ili kada podatke iz bekapa vraćate na prazno okruženje, na primer posle gubitka servera.

## Kako bekap radi

Jedan bekap je fascikla sa dve datoteke: `database.dump` je snimak PostgreSQL baze, a `files.tar` sadrži otpremljene slike i snimke naracije. Neo4j ne ulazi u bekap, jer back-end prazan graf praćenja sam popunjava iz PostgreSQL-a.

| Vrsta | Kada nastaje | Koliko se čuva | Kopija van servera |
|---|---|---|---|
| `daily` | automatski, jednom dnevno | poslednjih 7 | da, takođe poslednjih 7 |
| `on-demand` | kada ga pokrenete | dok ga ne obrišete | ne |
| `pre-release` | automatski, pre isporuke nove verzije | samo poslednji | ne |

Bekapi su na serveru u fascikli `~/explorer-backups`, izvan kopije repozitorijuma. Kopije van servera su u Hetzner Storage Box-u, u istoimenoj fascikli.

Kada neki korak ne uspe, svi posle njega se preskaču i tim dobija mejl sa vremenom i razlogom. Ako je ceo server ugašen, mejl ne stiže, pa povremeno pogledajte datum poslednjeg bekapa.

Bekapi sadrže lične podatke korisnika. Ne šaljite ih mejlom, ne postavljajte ih u repozitorijum i ne ostavljajte ih na svom računaru.

Datoteka `.env` ne ulazi u bekap. Njene vrednosti čuvajte na još jednom mestu kome pristupa samo tim, jer bez nje ne možete da pristupite ni Storage Box-u.

## Podešavanje, jednom po serveru

Sve komande se pokreću na serveru, iz korena kopije repozitorijuma, uvek istim nalogom. Taj nalog mora da sme da pokreće `docker`. U komandama `<korisnik>` i `<host>` zamenite podacima Storage Box-a, na primer `u12345` i `u12345.your-storagebox.de`.

1. U Hetzner konzoli napravite Storage Box i u njegovim podešavanjima (*Change settings*) uključite *SSH support*. Pristup dajte samo članovima tima.
2. Proverite da server ima potrebne programe. Komanda ispisuje četiri putanje; ako neka nedostaje, instalirajte taj program:

   ```
   command -v rsync curl ssh flock
   ```

3. Napravite SSH ključ bez lozinke, jer noću nema ko da je unese. Ako `~/.ssh/id_ed25519` već postoji i nema lozinku, preskočite ovaj korak:

   ```
   ssh-keygen -t ed25519 -N "" -f ~/.ssh/id_ed25519
   ```

4. Dodajte ključ u Storage Box. Pri prvom povezivanju uporedite ispisani otisak sa otiscima u [Hetzner dokumentaciji](https://docs.hetzner.com/storage/storage-box/general/), pa ga prihvatite i unesite lozinku Storage Box-a:

   ```
   cat ~/.ssh/id_ed25519.pub | ssh -p 23 <korisnik>@<host> install-ssh-key
   ```

5. Napravite fasciklu za kopije. Komanda više ne sme da traži lozinku:

   ```
   ssh -p 23 <korisnik>@<host> mkdir explorer-backups
   ```

   Proverite i da Storage Box dozvoljava brisanje fascikle, jer skripta tako uklanja stare kopije. Druga komanda ne sme da prijavi grešku:

   ```
   ssh -p 23 <korisnik>@<host> mkdir explorer-backups/proba
   ssh -p 23 <korisnik>@<host> rm -r explorer-backups/proba
   ```

6. U `.env` popunite `BACKUP_ALERT_EMAIL`, `STORAGE_BOX_HOST` i `STORAGE_BOX_USER`. Za slanje mejla koriste se postojeće `SMTP_*` vrednosti.
7. Ograničite pristup na nalog kojim se tim prijavljuje:

   ```
   chmod 600 .env
   mkdir -p ~/explorer-backups
   chmod 700 ~/explorer-backups
   ```

8. Pokrenite prvi dnevni bekap ručno i proverite da se vidi i na serveru i van njega:

   ```
   bash backup/create-backup.sh daily
   bash backup/list-backups.sh
   ssh -p 23 <korisnik>@<host> ls explorer-backups
   ```

9. Zakažite dnevni bekap. Komanda `crontab -e` otvara raspored, u koji dodajte jedan red sa punom putanjom do kopije repozitorijuma:

   ```
   0 3 * * * bash <putanja>/backup/create-backup.sh daily >> "$HOME/explorer-backups/backup.log" 2>&1
   ```

   Bekap se tada pravi svake noći u 3 sata po satu servera, koji ispisuje komanda `date`.
10. Sutradan proverite da je na spisku nov dnevni bekap. Ako nije, razlog je u `~/explorer-backups/backup.log`.

## Spisak bekapa

```
bash backup/list-backups.sh
```

Za svaki bekap vidite datum, vreme, veličinu i ime. Nepotpun bekap nije na spisku. Kopije van servera ispisuje poslednja komanda iz koraka 8 podešavanja.

## Bekap na zahtev

```
bash backup/create-backup.sh on-demand
```

Komanda čeka kraj, pa ispisuje ime novog bekapa ili razlog neuspeha. Ako je u toku drugi bekap, prvo čeka da se on završi, najduže sat vremena. Ovi bekapi se ne brišu sami, pa nepotrebne obrišite:

```
rm -r ~/explorer-backups/<ime-bekapa>
```

Bekap vrste `pre-release` ne pokrećete vi, već [automatska isporuka](automatska-isporuka.md). Ako on ne uspe, nova verzija se ne postavlja.

## Vraćanje na prazno okruženje

Komanda za vraćanje odbija okruženje čija baza ima tabele ili čiji volumeni imaju datoteke. Zato aplikaciju **ne pokrećite** pre vraćanja: back-end bi u praznu bazu upisao demo sadržaj.

1. Pripremite server, kopiju repozitorijuma i `.env` prema protokolu [Postavljanje na server](postavljanje-na-server.md), ali stanite pre komande `docker compose ... up`. Oznaka u `VERSION` treba da bude verzija iz vremena bekapa ili novija. Lozinke za baze i `JWT_KEY` smeju da budu novi.
2. Napravite fasciklu za bekape:

   ```
   mkdir -p ~/explorer-backups
   chmod 700 ~/explorer-backups
   ```

3. Preuzmite bekap u tu fasciklu, sa jednog od dva mesta:
   - Sa starog servera, ako još radi:

     ```
     rsync -a <nalog>@<stari-server>:explorer-backups/<ime-bekapa> ~/explorer-backups/
     ```

   - Iz Storage Box-a. Prvo na novom serveru uradite korake 2–4 podešavanja, pa izaberite ime i preuzmite bekap:

     ```
     ssh -p 23 <korisnik>@<host> ls explorer-backups
     rsync -a -e "ssh -p 23" <korisnik>@<host>:explorer-backups/<ime-bekapa> ~/explorer-backups/
     ```

4. Vratite bekap:

   ```
   bash backup/restore-backup.sh <ime-bekapa>
   ```

   Komanda vraća bazu, pa slike i snimke naracije, i tek onda pokreće aplikaciju. Ako slike aplikacije još nisu na serveru, komanda ih preuzima, pa traje duže.
5. Kada se ispiše da je vraćanje završeno, otvorite aplikaciju u pregledaču i uradite proveru 1 iz odeljka „Ručne provere".
6. Ako je ovo nov javni server, završite podešavanje bekapa od koraka 5. Fascikla u Storage Box-u već postoji, pa korak 5 preskočite. Zatim povežite GitHub sa novim serverom prema protokolu [Automatska isporuka i rollback](automatska-isporuka.md).

Ako vraćanje ne uspe:

- **Baza nije vraćena** — baza je ostala prazna, a back-end nije pokrenut. Otklonite razlog iz ispisa ili izaberite drugi bekap, pa ponovite korak 4.
- **Baza je vraćena, ali datoteke nisu** — back-end nije pokrenut. Pre novog pokušaja ispraznite okruženje komandom ispod. Ona briše sve podatke, pa je pokrenite samo na okruženju na koje upravo vraćate bekap i na kome aplikacija još nije radila:

  ```
  docker compose -f compose.server.yaml down -v
  ```

- **Tura nema sliku ili snimak** — u bekapu nedostaje datoteka za taj zapis. Proverite da li je ima u nekom drugom bekapu.

Ovaj protokol ne pokriva vraćanje na server koji već ima podatke. U tom slučaju se prvo dogovorite sa platformskim timom i ne praznite javni server na svoju ruku.

## Ručne provere

Provere uradite posle prvog podešavanja i posle svake izmene skripti. Bekap za proveru 1 potiče sa javnog servera, ali se vraća na probno okruženje. Provere 2–4 rade se samo na probnom okruženju, **nikada na javnom serveru**.

### Probno okruženje

- To je poseban Linux računar ili virtuelna mašina sa Docker-om, a ne druga fascikla na javnom serveru: imena volumena su ista, pa bi se podaci pomešali.
- Napravite mu poseban podnalog (*sub-account*) u Storage Box-u, sa sopstvenom fasciklom i uključenim SSH pristupom. Njegove podatke upišite u probni `.env` i za njega ponovite korake 3–5 podešavanja. Sa podacima javnog servera provera 4 bi obrisala prave bekape.
- Ako računar nije u Hetzner mreži, za Storage Box uključite i *External Reachability*.
- Kada aplikaciju otvarate na samom tom računaru, za `DOMAIN` upišite `localhost`. Pregledač tada upozorava na sertifikat, što je na probnom okruženju očekivano.
- Dok vraćate bekap, u `.env` za `SMTP_HOST` upišite `localhost`, da probna aplikacija ne bi poslala mejlove pravim korisnicima. Pravu vrednost upišite tek pred proveru 2 i posle toga ne pokrećite `docker compose ... up`, jer bi je preuzeo i back-end.
- Raspored u `crontab` nije potreban.
- Posle provera obrišite podatke, jer su to podaci pravih korisnika: na probnom računaru pokrenite `docker compose -f compose.server.yaml down -v`, pa obrišite `~/explorer-backups` i podnalog.

### Provera 1: vraćanje daje celu aplikaciju

1. Na javnom serveru napravite bekap i zapamtite jednu turu sa slikama i snimkom naracije i jednog korisnika koji nekog prati.
2. Vratite taj bekap na probno okruženje.
3. Prijavite se postojećim nalogom.
4. Tura prikazuje svoje slike, snimak naracije se čuje, a praćenja su ista kao na javnom serveru.

### Provera 2: baza ne radi

1. Zapišite spisak bekapa, pa zaustavite bazu i pokrenite bekap:

   ```
   docker compose -f compose.server.yaml stop db
   bash backup/create-backup.sh daily
   ```

2. Komanda ispisuje razlog, mejl stiže, a spisak bekapa je isti kao pre.
3. Ponovo pokrenite bazu:

   ```
   docker compose -f compose.server.yaml start db
   ```

### Provera 3: kopija van servera ne uspeva

1. Zapišite spisak bekapa na serveru i u Storage Box-u.
2. U probnom `.env` za `STORAGE_BOX_HOST` upišite adresu koja ne postoji i pokrenite dnevni bekap.
3. Mejl kaže da bekap postoji samo na serveru. Na spisku je i taj nov bekap, a nijedan raniji nije obrisan, ni na serveru ni u Storage Box-u.
4. Vratite pravu vrednost u `.env`.

### Provera 4: čuva se sedam dnevnih bekapa

1. Napravite jedan bekap na zahtev, pa osam dnevnih:

   ```
   bash backup/create-backup.sh on-demand
   for i in 1 2 3 4 5 6 7 8; do bash backup/create-backup.sh daily; done
   ```

2. Na spisku je sedam najnovijih dnevnih bekapa, a bekap na zahtev i dalje postoji. U Storage Box-u je istih sedam dnevnih bekapa.
