import sys,glob,collections,xml.etree.ElementTree as E
f=[x for x in glob.glob(sys.argv[1]+"/**/coverage.cobertura.xml",recursive=True)][0]
L=collections.defaultdict(dict)
for c in E.parse(f).iter("class"):
    fn=c.get("filename").replace("\\","/")
    if "Payment/Payment." not in fn or "Migrations" in fn or "Tests" in fn or "Dto" in fn: continue
    k=fn.split("Payment/Payment.")[-1]
    for l in c.iter("line"):
        n=int(l.get("number")); L[k][n]=max(L[k].get(n,0),int(l.get("hits")))
g=collections.defaultdict(lambda:[0,0])
for k,v in L.items():
    for key in (k.split("/")[0],"SVE"): g[key][0]+=sum(h>0 for h in v.values()); g[key][1]+=len(v)
for k,(a,b) in g.items(): print(f"{k:15}{a}/{b} {100*a/b:.0f}%")
for k,v in sorted(L.items()):
    a=sum(h>0 for h in v.values())
    if a/len(v)<.9 or any(s in k for s in("Discount.cs","TourPurchasingService","CartCheckout")): print(f"  {100*a/len(v):3.0f}% {k}")
