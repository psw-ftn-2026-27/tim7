#!/bin/bash
# Upotreba: pokreni_mutant.sh <koren kopije repozitorijuma> <mutant ili NONE> <deo punog imena testa>
export MUT=$2
# Svaki mutant dobija svoju bazu, pa više njih može da radi istovremeno.
export EXPLORER_TEST_DATABASE="Host=localhost;Port=5432;Database=explorer-mut-$2;Username=postgres;Password=admin"
cd "$1/backend/Modules/Exploration/Exploration.Tests/bin/Debug/net10.0" || exit 1
dotnet vstest Exploration.Tests.dll --TestCaseFilter:"FullyQualifiedName~$3"
