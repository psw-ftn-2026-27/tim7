# Skripte analize

Greške se ubacuju **samo u kopiju** koda, nikad u radni direktorijum. Sve su u jednom prevođenju, a uključuje ih promenljiva okruženja `MUT`.

- `ubaci_greske.py`: ubacuje 28 grešaka u kopiju. Odgovara kodu sa komita `d612f7e` i prekida rad ako ne nađe očekivani red.
- `pokreni_gresku.sh`: pokreće izabrane testove sa jednom uključenom greškom.
- `greske.txt`: nazivi grešaka; `none` je pokretanje bez greške.

Iz korena repozitorijuma, u Git Bash-u:

```bash
K=../kopija-za-analizu
mkdir -p $K/izlaz $K/skripte
for f in ubaci_greske.py pokreni_gresku.sh greske.txt; do tr -d '\r' < docs/analysis/Andjeliina/skripte/$f > $K/skripte/$f; done
git archive d612f7e backend .config | tar -x -C $K
python $K/skripte/ubaci_greske.py $K
cd $K/backend && export R=../izlaz
dotnet build Modules/Exploration/Exploration.Tests
xargs -P4 -I{} bash ../skripte/pokreni_gresku.sh {} "FullyQualifiedName~Unit.Postcards|FullyQualifiedName~Unit.TourExecutions" unit < ../skripte/greske.txt
```

Za integracione testove moraju da rade PostgreSQL i Neo4j. Svako takvo pokretanje pravi bazu `mutcheck-<greška>-exploration`, koju posle treba obrisati.
