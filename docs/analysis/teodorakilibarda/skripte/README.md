# Skripte za mutante

Radi isključivo u kopiji repozitorijuma, jer skripta menja kod. PostgreSQL i Neo4j moraju da rade.

1. Napravi kopiju: `mkdir ../mut && git archive cd8d2d5 | tar -x -C ../mut`
2. Ubaci sve mutante: `perl ubaci_mutante.pl ../mut/backend/Modules/Exploration`
3. Prevedi jednom: `dotnet build ../mut/backend/Modules/Exploration/Exploration.Tests`
4. Pokreni jedan mutant: `bash pokreni_mutant.sh ../mut D09 Exploration.Tests.Unit.`

Putanje su primeri i prilagođavaju se mestu sa kog se komanda pokreće. Mutant se uključuje promenljivom
okruženja `MUT`, a `NONE` znači kod bez izmena. Za integracione testove filter je `Exploration.Tests.Integration.`.
Oznake mutanata su u `../rezultati.md`. Posle rada obriši baze čije ime počinje sa `explorer-mut-`.
