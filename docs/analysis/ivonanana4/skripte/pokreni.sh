#!/bin/bash
# Pokreće testove modula Social za svaki zadati kvar i ispisuje koji su testovi pali.
# Pokreće se iz korena kopije u kojoj je pokvari.py već pokrenut i kod preveden:
#   bash pokreni.sh "FullyQualifiedName~Social.Tests.Unit" bez K01 K02
# Reč "bez" pokreće testove bez kvara. Više kvarova odjednom se odvaja zarezom: K05,K06.
FILTER=$1
shift
cd backend || exit 1
# Posebna baza, da se ne sudari sa bazom običnih testova.
export EXPLORER_TEST_DATABASE="Host=localhost;Port=5432;Database=explorer-analiza;Username=postgres;Password=admin"
export ImageStorage__Folder="${TMPDIR:-/tmp}/slike-analiza"
for KVAROVI in "$@"; do
  ISPIS=$(KVAR=$KVAROVI dotnet test Modules/Social/Social.Tests --no-build -nologo --filter "$FILTER" 2>&1)
  ISHOD=$(echo "$ISPIS" | grep -E '^(Passed|Failed)! ' | sed -E 's/ +/ /g; s/, Duration.*//')
  PALI=$(echo "$ISPIS" | grep -E '^\s+Failed ' | sed -E 's/^\s+Failed //; s/ \[.*//' | sort -u | tr '\n' ';')
  echo "$KVAROVI | $ISHOD | $PALI"
done
