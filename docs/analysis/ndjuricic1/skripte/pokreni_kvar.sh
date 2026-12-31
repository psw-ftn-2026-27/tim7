S=$1; id=$2
export MUT=$id EXPLORER_TEST_DATABASE="Host=localhost;Port=55432;Database=m-$(echo $id|tr A-Z a-z);Username=postgres;Password=admin"
cd $S/mut/backend; timeout 170 dotnet test Modules/Payment/Payment.Tests --no-build > $S/res/$id.txt 2>&1
echo "$id $(grep -oE '(Passed|Failed)! +- Failed: +[0-9]+, Passed: +[0-9]+' $S/res/$id.txt|head -1)"
