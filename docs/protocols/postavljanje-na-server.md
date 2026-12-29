# Postavljanje na server

## Kada se primenjuje

Kada platformski tim prvi put postavlja aplikaciju na server ili proverava da li postavljena aplikacija radi kako treba. Lokalno pokretanje kroz Docker je opisano u `README.md` u korenu repozitorijuma i ne zavisi od ovog protokola.

## Šta je potrebno pre početka

1. Linux server sa instaliranim Docker-om i pristupom kroz SSH.
2. Domen čiji DNS zapis vodi na javnu adresu servera.
3. Zaštitni zid (engl. *firewall*) koji spolja propušta samo portove 80 i 443, i port 22 za SSH.
4. Nalog na servisu za slanje mejlova, sa potvrđenom adresom pošiljaoca.

## Kako je server složen

`compose.server.yaml` pokreće pet kontejnera. Spolja je dostupan samo `caddy`, koji pribavlja i obnavlja sertifikat, preusmerava HTTP na HTTPS i prosleđuje zahteve: `/api` i `/images` back-endu, a sve ostalo front-endu. Pravila su u datoteci `Caddyfile`. Baze nemaju otvoren port.

Baze, slike, snimci naracije i sertifikat žive u imenovanim volumenima, pa preživljavaju ponovno pravljenje kontejnera. Komanda `docker compose -f compose.server.yaml down -v` briše i njih, zato je na serveru **ne pokrećite**.

## Prvo postavljanje

1. Na serveru klonirajte repozitorijum i pređite u njegov koren.
2. Napravite `.env` od šablona i popunite ga:

   ```
   cp .env.server.example .env
   chmod 600 .env
   ```

3. Pokrenite aplikaciju:

   ```
   docker compose -f compose.server.yaml up -d --build
   ```

4. Ako se back-end ne pokrene, razlog je u njegovom logu, na primer podešavanje za administratora koje nedostaje:

   ```
   docker compose -f compose.server.yaml logs backend
   ```

5. Prođite kroz spisak provera u nastavku.
6. Podesite dnevni bekap prema protokolu [Bekap i vraćanje podataka](bekap-i-vracanje.md).

Ako na nov server vraćate podatke iz bekapa, stanite pre koraka 3 i pređite na isti protokol.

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
