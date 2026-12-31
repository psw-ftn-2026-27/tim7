# Skripte za namerne kvarove

Skripte menjaju kod, pa se pokreću samo nad **privremenom kopijom** repozitorijuma, nikad nad radnim folderom.

1. Kopiraj `backend/` u `<folder>/mut/backend`, a skripte u `<folder>`. Napravi i `<folder>/res`.
2. `python ciljani_kvarovi.py <folder>/mut/backend <folder>/list.tsv` ugrađuje kvarove iza prekidača (promenljiva `MUT`).
3. `dotnet build Modules/Payment/Payment.Tests`, iz `<folder>/mut/backend`.
4. `bash pokreni_kvar.sh <folder> A3` uključuje jedan kvar i pokreće testove. Ako svi prođu, kvar je preživeo.
5. `python iskljuci_svaki_if.py` zatim isključuje redom svaki jednolinijski `if` u domenu. Oslanja se na korak 2.

`pokreni_kvar.sh` očekuje PostgreSQL na portu 55432. Tokom analize Neo4j nije bio pokrenut, pa je u kopiji uklonjeno njegovo učitavanje iz `IdentityModuleInitializer`.
`python pokrivenost.py <folder>` čita `coverage.cobertura.xml` i sabira pokrivenost po sloju.
