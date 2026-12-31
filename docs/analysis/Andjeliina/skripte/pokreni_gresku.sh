# Pokrece testove za jednu gresku. Argumenti: greska, filter testova, prefiks izlazne datoteke.
# Pokrece se iz backend/ direktorijuma kopije; R je direktorijum za izlaz.
D=Modules/Exploration/Exploration.Tests/bin/Debug/net10.0/Exploration.Tests.dll
export MUT=$1 EXPLORER_TEST_DATABASE="Host=localhost;Port=5432;Database=mutcheck-$1;Username=postgres;Password=admin"
dotnet vstest $D --TestCaseFilter:"$2" > "$R/$3-$1.txt" 2>&1
echo "$1 | $(grep -E 'Total tests|Passed:|Failed:' "$R/$3-$1.txt" | tr -s ' \n' ' ') | $(grep -E '^ +Failed ' "$R/$3-$1.txt" | sed -E 's/ \[.*//; s/.*\.//' | tr '\n' ';' | cut -c1-260)"
