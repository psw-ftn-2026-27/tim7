# Automatska isporuka i rollback

## Kada se primenjuje

Kada platformski tim povezuje GitHub sa serverom, kada spojena verzija treba da stigne do korisnika, kada nova verzija ne radi kako treba i kada na serveru tražite uzrok greške. Prvo postavljanje aplikacije na server opisuje protokol [Postavljanje na server](postavljanje-na-server.md).

## Kako isporuka radi

Isporuku pokreće spajanje u granu `main`. Tok pratite na stranici *Actions*, u pokretanju `CI`:

1. Prolaze build i testovi back-end-a i build front-end-a.
2. Nastaju dve Docker slike sa punom oznakom commit-a i objavljuju se u registru `ghcr.io`.
3. GitHub se posebnim SSH ključem povezuje na server i traži isporuku te oznake.
4. Server preuzima slike i postavku iz istog commit-a: `compose.server.yaml`, `Caddyfile`, `backup/` i `delivery/`. Datoteku `.env` ne dira, osim reda `VERSION`.
5. Server pravi bekap vrste `pre-release`.
6. Server zamenjuje verziju. Aplikacija tada kratko ne radi.
7. GitHub proverava health check na domenu, dok aplikacija ne bude ispravna i ne javi novu oznaku, najduže pet minuta.

Pokretanje je zeleno samo ako su svi koraci uspeli. Kada neki korak ne uspe, koraci posle njega se preskaču, a tim dobija mejl sa razlogom i vezom do pokretanja. Ako je greška nastala pre koraka 6, dosadašnja verzija nastavlja da radi. Kada ne uspe bekap, stiže i drugi mejl, koji šalje sam server.

Repozitorijum je javan, pa su javni i ispisi na stranici *Actions*. Zato tamo stižu samo kratke poruke, a pun ispis isporuke ostaje na serveru, u `~/explorer-delivery/delivery.log`.

Isporuka i rollback se ne izvršavaju istovremeno, već čekaju jedno drugo. GitHub pri tom čuva samo jedno pokretanje u redu: ako stigne još jedno, ranije koje čeka se otkazuje.

## Podešavanje, jednom po serveru

Komande se pokreću na serveru, nalogom u čijoj je fascikli `~/explorer` aplikacija, osim gde piše drugačije. Taj nalog mora da sme da pokreće `docker`. Zamenite `<nalog>` i `<domen>` svojim vrednostima.

Tajne repozitorijuma (korak 7) može da menja samo neko sa administratorskim pravom na repozitorijumu. Ako ga nemate, na vreme se dogovorite sa njim. Dok tajne ne postoje, svako spajanje u `main` daje crveno pokretanje.

1. Proverite programe. Prva komanda ispisuje četiri putanje, a druga jedan red; ako nema drugog, ažurirajte Docker Compose:

   ```
   command -v curl tar flock journalctl
   docker compose pull --help | grep -- --policy
   ```

2. Pripremite logove. Fascikla čuva logove i posle ponovnog pokretanja servera, a grupa vašem nalogu dozvoljava da ih čita. Posle toga se odjavite i ponovo prijavite:

   ```
   sudo mkdir -p /var/log/journal
   sudo systemctl restart systemd-journald
   sudo usermod -aG systemd-journal <nalog>
   ```

3. Kopirajte skripte za isporuku. Ovu komandu pokrenite na svom računaru, iz korena repozitorijuma, na najnovijoj grani `main` ili `development`:

   ```
   scp -r delivery <nalog>@<domen>:explorer/
   ```

   Kopirajte samo tu fasciklu. Ostalo donosi prva isporuka, koja sama dodaje i red `VERSION` u `.env`, pa u `.env` ne upisujete ništa.

4. Napravite SSH ključ za GitHub, bez lozinke:

   ```
   ssh-keygen -t ed25519 -N "" -C github-delivery -f ~/github-delivery
   ```

5. Dozvolite tom ključu samo isporuku i rollback:

   ```
   echo "restrict,command=\"bash ~/explorer/delivery/github-command.sh\" $(cat ~/github-delivery.pub)" >> ~/.ssh/authorized_keys
   chmod 600 ~/.ssh/authorized_keys
   ```

   Proverite ograničenje. Umesto spiska datoteka treba da dobijete poruku koja počinje sa „Odbijeno":

   ```
   ssh -i ~/github-delivery -o IdentitiesOnly=yes <nalog>@localhost ls
   ```

6. Ispišite javni ključ servera, po kome GitHub prepoznaje pravi server:

   ```
   echo "<domen> $(cut -d ' ' -f 1,2 /etc/ssh/ssh_host_ed25519_key.pub)"
   ```

7. Na GitHub-u otvorite *Settings → Secrets and variables → Actions* i dodajte tajne (*New repository secret*):

   | Tajna | Vrednost |
   |---|---|
   | `SERVER_DOMAIN` | domen aplikacije bez `https://`, isti kao `DOMAIN` u `.env`; koristi se i za SSH |
   | `SERVER_SSH_USER` | `<nalog>` na serveru |
   | `SERVER_SSH_KEY` | ceo ispis komande `cat ~/github-delivery`, zajedno sa prvim i poslednjim redom |
   | `SERVER_SSH_KNOWN_HOSTS` | red ispisan u koraku 6 |
   | `SMTP_HOST`, `SMTP_PORT`, `SMTP_SENDER`, `SMTP_USERNAME`, `SMTP_PASSWORD` | iste vrednosti kao u `.env` na serveru, bez navodnika oko njih |
   | `ALERT_EMAIL` | adresa tima, ista kao `BACKUP_ALERT_EMAIL` u `.env` |

   Token za registar slika ne dodajete, jer GitHub za svako pokretanje pravi privremeni.

8. Obrišite ključ sa servera, jer je privatni deo sada samo na GitHub-u:

   ```
   rm ~/github-delivery ~/github-delivery.pub
   ```

9. Spojite `development` u `main` i sačekajte zeleno pokretanje. Ako je dosadašnja verzija izgrađena na serveru, ona nema oznaku, pa posle **prve** isporuke rollback nije moguć. Tada uklonite i njene slike:

   ```
   docker image rm explorer-server-backend explorer-server-frontend
   ```

10. Uradite proveru 1 iz odeljka „Ručne provere".

Port 22 mora da bude dostupan spolja, jer se adrese sa kojih se GitHub povezuje menjaju. Ako se server ili njegov SSH ključ promeni, ponovite korake 3–8.

## Health check

Otvorite `https://<domen>/api/platform/health`:

```
{"version":"<oznaka commit-a>","isHealthy":true}
```

`isHealthy` je `true` samo kada back-end radi i kada odgovaraju i PostgreSQL i Neo4j. Inače je `false`, uz status 503. Razlog se namerno ne vidi, jer adresu može da otvori svako; potražite ga u logovima. Ako umesto toga dobijete grešku 502, back-end uopšte ne radi. Lokalno pokrenuta aplikacija za verziju javlja `lokalna`.

## Logovi

Logove čuva `journald` na serveru, zajedno i za kontejnere koji su u međuvremenu zamenjeni. Vide ih samo članovi tima koji imaju pristup serveru:

```
cd ~/explorer
bash delivery/show-logs.sh
bash delivery/show-logs.sh --since "2 hours ago"
bash delivery/show-logs.sh --follow
```

Prva komanda prikazuje sve od početka, druga samo novije, a treća prati nove poruke dok je ne prekinete sa `Ctrl+C`. Kada logovi zauzmu predviđeni prostor, `journald` briše najstarije.

## Rollback

Kada nova verzija ne valja, prvo vratite prethodnu, a tek onda pravite ispravku:

1. Na stranici *Actions* izaberite `rollback`, pa *Run workflow*. Ponuđenu granu ne menjajte. Dugme postoji tek kada je `rollback.yml` i u podrazumevanoj grani repozitorijuma.
2. Sačekajte zeleno pokretanje. Prethodna verzija tada radi na domenu i prošla je health check.
3. Ispravku spojite u `main` kao novu verziju.

Rollback pokreće prethodne slike sa njihovom postavkom. Slike ne pravi i ne preuzima ponovo, a podatke ne menja. Vraća samo neposredno prethodnu verziju, pa drugi rollback zaredom odbija, i to važi dok ne stigne nova isporuka. Zato posle neuspele isporuke uradite rollback pre sledeće; u suprotnom je „prethodna" upravo ta neispravna verzija.

Posle rollback-a ne pokrećite ponovo (*Re-run*) staro pokretanje `CI`, jer bi ono ponovo postavilo svoju verziju.

### Kada ni rollback ne uspe

Rollback ne vraća šemu baze. Ako je nova verzija obrisala ili preimenovala nešto što prethodna koristi, prethodna se ne pokreće ili prijavljuje greške. Zato migracija sme samo da dodaje (videti [Migracije: lokalni rad](migracije-lokalni-rad.md)). Ako se to ipak dogodi:

1. U logovima pronađite šta back-end-u nedostaje.
2. Napravite novu migraciju koja to vraća ili ispravite kod da radi sa novom šemom, i spojite ispravku u `main` kao novu verziju.
3. Ako su podaci izgubljeni, dogovorite se sa platformskim timom. Vraćanje iz bekapa je posebna radnja, a protokol [Bekap i vraćanje podataka](bekap-i-vracanje.md) pokriva samo prazno okruženje.

## Ručne provere

Provere uradite posle prvog podešavanja i posle svake izmene workflow-a ili skripti u `delivery/`. Provere 1 i 4 rade se na javnom serveru, a 2 i 3 **samo na probnom okruženju**.

### Provera 1: uspešna isporuka

1. Zapišite oznaku iz health check-a i jedan podatak iz aplikacije, na primer turu sa slikom.
2. Spojite izmenu u `main`.
3. Pokretanje je zeleno, health check javlja oznaku novog commit-a, a zapisani podatak i dalje postoji.

### Probno okruženje za provere 2 i 3

- To je poseban server sa sopstvenim domenom, na kome je aplikacija postavljena prema protokolu [Postavljanje na server](postavljanje-na-server.md) i na kome su urađeni koraci 1–6 podešavanja. U njegov `.env` ne upisujte Storage Box javnog servera.
- Dogovorite se sa timom da niko ne spaja u `main` dok provere traju. Zatim tajne `SERVER_DOMAIN`, `SERVER_SSH_USER`, `SERVER_SSH_KEY` i `SERVER_SSH_KNOWN_HOSTS` zamenite vrednostima probnog servera, pa isporuke ne stižu na javni.
- Pre provera isporučite ispravnu verziju: kod poslednjeg pokretanja `CI` na grani `main` izaberite *Re-run all jobs*.
- Posle provera prvo proverite da je u `main` ponovo ispravna verzija, pa vratite tajne javnog servera.

### Provera 2: bekap ne uspe

1. Na probnom serveru pokvarite aktivnu skriptu za bekap:

   ```
   sed -i '2i exit 1' ~/explorer/backup/create-backup.sh
   ```

2. Spojite novu izmenu u `main`.
3. Pokretanje je crveno, mejl kaže da verzija nije postavljena, a health check i dalje javlja staru oznaku.
4. Ispravite skriptu komandom `sed -i '2d' ~/explorer/backup/create-backup.sh`, pa kod istog pokretanja izaberite *Re-run failed jobs*. Sada je zeleno.

### Provera 3: neispravna verzija i rollback

1. Zapišite oznaku iz health check-a i jedan podatak iz aplikacije.
2. U `main` spojite izmenu koja kvari verziju, na primer pogrešan `Neo4j__Uri` u `compose.server.yaml`.
3. Pokretanje je crveno i stiže mejl.
4. Pokrenite `rollback`. Pokretanje je zeleno, health check javlja zapisanu oznaku, a podatak i dalje postoji.
5. Pokrenite `rollback` još jednom. Odbijen je, a verzija je ostala ista.
6. Poništite izmenu iz koraka 2 novim spajanjem u `main`.

### Provera 4: logovi zamenjenog kontejnera

Uradite je posle druge isporuke, jer dosadašnji kontejneri pišu u `journald` tek od prve.

1. Zapišite vreme na serveru pre isporuke (komanda `date`), pa sačekajte da se isporuka završi.
2. Pokrenite `bash delivery/show-logs.sh` i pronađite poruke kontejnera `explorer-server-backend-1` starije od zapisanog vremena.
