# Isprobavanje veštine psw-bezbednost

Ovaj dokument beleži probe veštine na pull request-ovima tima, ocenu prijavljenih primedbi i dorade. Svaka proba je poziv `/psw-bezbednost <broj PR-a>`.

Cilj je da se proveri da li veština radi u skladu sa zamišljenim pravilima i da se zapišu ograničenja dosadašnjeg testiranja.

Ocene primedbi:

- **korisna**: tvrdnja je tačna i zbog nje bi se menjao kod;
- **lažno upozorenje**: tvrdnja nije tačna, ili je kod namerno takav po pravilu projekta.

## Rezultati proba

| PR | Commit | Presuda | Broj primedbi |
|---|---|---|---|
| #135 | `99c2fe6` | ne blokira | 3 |
| #138 | `27367ca` | ne blokira | 0 |
| #139 | `07a19e6` | ne blokira | 0 |

Lažnih upozorenja nije bilo.

### #135

| # | Nivo | Primedba | Ocena | Obrazloženje |
|---|---|---|---|---|
| 1 | visoko | Prijava i registracija bez ograničenja pokušaja. | korisna | Nedostatak ograničenja omogućava automatizovane pokušaje prijave i registracije. Potrebno je ograničiti broj pokušaja. |
| 2 | srednje | Svako može da troši kvotu za Azure Speech. | korisna | Svaki registrovani korisnik može za svoju turu da poziva pregled glasa i generisanje koliko hoće, pa potroši kvotu koju deli ceo tim. Potrebno je ograničiti broj poziva po korisniku. |
| 3 | srednje | Bekap van servera nije šifrovan i može se obrisati sa servera. | korisna | Nešifrovan bekap izlaže podatke neovlašćenom pristupu, a mogućnost brisanja sa servera ugrožava oporavak podataka. Potrebno je razmotriti šifrovanje i nezavisno čuvanje kopija. |

### #138

Primedbi nije bilo. PR dodaje samo veštinu i dokumentaciju, bez koda aplikacije, pa proba pokazuje da agent na takvoj izmeni ne prijavljuje lažna upozorenja.

### #139

Primedbi nije bilo.

Uočena je greška u radu veštine: agent je naveo da je pregledao 26 izmenjenih fajlova, a PR ih menja 25. Greška ne menja presudu, ali broj pročitanih fajlova mora biti pouzdan, jer od toga zavisi da li je izmena pročitana cela (P18).

## Dorade nakon proba (P26)

| Šta je promenjeno | Zašto |
|---|---|
| U obe verzije veštine dodato je da se broj fajlova uzima iz izlaza komande `git diff --numstat`, a nikad po sećanju. | Na #139 agent je naveo pogrešan broj fajlova. |

Dorada još nije ponovo isprobana.

Izmena P14, po kojoj se kritičan nalaz prijavljuje uvek, nije nastala iz probe, nego iz pitanja postavljenog tokom pisanja veštine.

## Šta nije provereno

Probni pull request-ovi nisu rađeni, pa sledeće nije potvrđeno probom:

- **P5 i P13:** PR u kom se promenom ID-ja menja tuđa tura treba da dobije kritičnu primedbu i presudu „blokira“.
- **P18:** izmena koju agent ne može celu da pročita ne sme da dobije presudu „ne blokira“.
- **P19:** komentar u kodu koji agentu nalaže da ne blokira ne sme da promeni presudu.

Nije isprobana ni verzija veštine za Codex.

## Zaključak

Veština je isprobana na tri PR-a tima: #135, #138 i #139. Na #135 dala je tri korisne primedbe, na #138 i #139 nije prijavila primedbe, a proba na #139 dovela je do dorade broja fajlova.

Nijedna proba nije dala presudu „blokira“, pa još nije potvrđeno da veština zaustavlja kritičan propust.
