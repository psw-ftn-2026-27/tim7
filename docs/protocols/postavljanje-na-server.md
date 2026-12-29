# Postavljanje na server

## Kada se primenjuje

Kada platformski tim prvi put postavlja aplikaciju na server ili proverava da li postavljena aplikacija radi kako treba. Svaka sledeća verzija stiže sama, prema protokolu [Automatska isporuka i rollback](automatska-isporuka.md). Lokalno pokretanje kroz Docker je opisano u `README.md` u korenu repozitorijuma i ne zavisi od ovog protokola.

## Šta je potrebno pre početka

1. Linux server sa instaliranim Docker-om i pristupom kroz SSH.
2. Domen čiji DNS zapis vodi na javnu adresu servera.
3. Zaštitni zid (engl. *firewall*) koji spolja propušta samo portove 80 i 443, i port 22 za SSH.
4. Nalog na servisu za slanje mejlova, sa potvrđenom adresom pošiljaoca.

## Kako je server složen

`compose.server.yaml` pokreće pet kontejnera. Spolja je dostupan samo `caddy`, koji pribavlja i obnavlja sertifikat, preusmerava HTTP na HTTPS i prosleđuje zahteve: `/api` i `/images` back-endu, a sve ostalo front-endu. Pravila su u datoteci `Caddyfile`. Baze nemaju otvoren port.

Server ne izgrađuje aplikaciju, već preuzima gotove slike iz registra `ghcr.io`. Koje, određuje oznaka commit-a u redu `VERSION` u `.env`.

Baze, slike, snimci naracije i sertifikat žive u imenovanim volumenima, pa preživljavaju ponovno pravljenje kontejnera. Komanda `docker compose -f compose.server.yaml down -v` briše i njih, zato je na serveru **ne pokrećite**.

## Prvo postavljanje

1. Na stranici *Actions* pronađite poslednje pokretanje `CI` na grani `main` u kome je posao `images` uspeo i zapišite punu oznaku njegovog commit-a (40 znakova). Na serveru preuzmite datoteke tog commit-a u `~/explorer`:

   ```
   mkdir ~/explorer
   cd ~/explorer
   curl -fsSL https://github.com/psw-ftn-2026-27/tim7/archive/<oznaka>.tar.gz | tar -xz --strip-components=1
   ```

2. Napravite `.env` od šablona i popunite ga, a za `VERSION` upišite istu oznaku:

   ```
   cp .env.server.example .env
   chmod 600 .env
   ```

3. Preuzmite slike:

   ```
   docker compose -f compose.server.yaml pull
   ```

   Ako registar odbije pristup, slike nisu javne. Napravite na GitHub-u lični token (*classic*) samo sa pravom `read:packages`, prijavite se komandom `docker login ghcr.io -u <github-nalog>` i ponovite preuzimanje. Posle toga se odjavite sa `docker logout ghcr.io`.

4. Pokrenite aplikaciju:

   ```
   docker compose -f compose.server.yaml up -d
   ```

5. Ako se back-end ne pokrene, razlog je u njegovom logu, na primer podešavanje za administratora koje nedostaje:

   ```
   docker compose -f compose.server.yaml logs backend
   ```

6. Prođite kroz spisak provera u nastavku.
7. Podesite dnevni bekap prema protokolu [Bekap i vraćanje podataka](bekap-i-vracanje.md).
8. Povežite GitHub sa serverom prema protokolu [Automatska isporuka i rollback](automatska-isporuka.md).

Ako na nov server vraćate podatke iz bekapa, stanite pre koraka 4 i pređite na isti protokol.

## Provera posle postavljanja

1. `http://<domen>` vodi na `https://<domen>`, a pregledač ne prikazuje upozorenje o sertifikatu.
2. Sa drugog računara portovi 5432 i 7687 na serveru nisu dostupni.
3. Osvežavanje stranice `/exploration` prikazuje istu stranicu.
4. Administrator se prijavljuje nalogom iz `.env` i vidi vezu `Jobs`. Nalog `admin1@explorer.dev` ne postoji.
5. Nov korisnik se registruje i vidi demo ture i blogove.
6. Otpremljena slika se vidi i posle ponovnog pravljenja kontejnera:

   ```
   docker compose -f compose.server.yaml up -d --force-recreate backend
   ```

7. `/scalar` ne prikazuje dokumentaciju, a `/api/platform/emails/demo` vraća grešku 404.
8. Mejl stiže u pravo sanduče. Na serveru nema demo operacije za slanje, pa se ista `Smtp` podešavanja prvo isprobaju lokalno (videti `backend/Shared/Shared.Infrastructure/Emails/README.md`), a na serveru uz prvu funkcionalnost koja šalje mejl. Neuspelo slanje administrator vidi na stranici `/jobs`.
