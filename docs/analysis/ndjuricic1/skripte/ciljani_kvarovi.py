import sys,re,pathlib,json
root=pathlib.Path(sys.argv[1])/"Modules/Payment"
D="Payment.Domain/";A="Payment.Application/"
SAVE="await _unitOfWork.SaveChangesAsync();"
M=[]
def m(id,file,after,old,new,desc): M.append((id,file,after,old,new,desc))
def save(id,file,method,desc): m(id,A+file,"Task "+method+"(" if "<" not in method else method+"(",SAVE,f'if (!global::Payment.Domain.Mut.On("{id}")) {SAVE}',desc)
def guard(id,file,after,cond,desc): m(id,D+file,after,f"if ({cond})",f'if (({cond}) && !global::Payment.Domain.Mut.On("{id}"))',desc)
# controls
save("K1","WalletAdministration/WalletAdministrationService.cs","DepositAsync","uplata se ne cuva")
save("K2","TopUpReviewing/TopUpReviewingService.cs","ApproveRequestAsync","odobrenje se ne cuva")
save("K3","SafePurchasing/SafePurchasingService.cs","AbandonSafePurchaseAsync","odustajanje se ne cuva")
guard("K4","Carts/ShoppingCart.cs","void AddItem","ownerId == UserId","kupovina sopstvene ture")
guard("K5","Checkout/CartCheckout.cs","Pay(","cart.TotalPrice() > buyerWallet.AvailableBalance()","provera stanja pri placanju (Spend i dalje stiti)")
guard("K6","Wallets/Transaction.cs","void Reverse","now - CreatedAt > TimeSpan.FromHours(24)","storno bez roka")
# application saves
for i,(f,me,d) in enumerate([
 ("TourPurchasing/TourPurchasingService.cs","AddToCartAsync","dodavanje u korpu se ne cuva"),
 ("TourPurchasing/TourPurchasingService.cs","RemoveFromCartAsync","uklanjanje iz korpe se ne cuva"),
 ("TourPurchasing/TourPurchasingService.cs","PayAsync","placanje korpe se ne cuva"),
 ("SafePurchasing/SafePurchasingService.cs","BuyTourSafelyAsync","sigurna kupovina se ne cuva"),
 ("SafePurchaseConclusion/SafePurchaseConclusionService.cs","ConcludeDueSafePurchasesAsync","zakljucenje sigurnih kupovina se ne cuva"),
 ("SafePurchaseManagement/SafePurchaseManagementService.cs","TurnOnSafePurchaseAsync","ukljucivanje sigurne kupovine se ne cuva"),
 ("SafePurchaseManagement/SafePurchaseManagementService.cs","TurnOffSafePurchaseAsync","iskljucivanje se ne cuva"),
 ("DiscountManagement/DiscountManagementService.cs","ChangeDiscountAsync","izmena popusta se ne cuva"),
 ("DiscountManagement/DiscountManagementService.cs","DeleteDiscountAsync","brisanje popusta se ne cuva"),
 ("CartRepricing/CartRepricingService.cs","StartDiscountAsync","pocetak popusta ne menja korpe"),
 ("CartRepricing/CartRepricingService.cs","EndDiscountAsync","kraj popusta ne menja korpe"),
],1): save(f"A{i}",f,me,d)
m("A12",A+"DiscountManagement/DiscountManagementService.cs","CreateDiscountAsync(",SAVE,f'if (!global::Payment.Domain.Mut.On("A12")) {SAVE}',"kreiranje popusta se ne cuva")
m("A13",A+"PromotionSuggesting/PromotionSuggestingService.cs","AcceptPromotionAsync(",SAVE,f'if (!global::Payment.Domain.Mut.On("A13")) {SAVE}',"prihvacena promocija se ne cuva")
# application wiring
P=A+"TourPurchasing/TourPurchasingService.cs"
m("W1",P,"AddToCartAsync(","boughtEntityIds, activeDiscount);",'boughtEntityIds, global::Payment.Domain.Mut.On("W1") ? null : activeDiscount);',"korpa ignorise aktivan popust")
m("W2",P,"GetBoughtEntityIdsAsync(Guid","purchase.GivesAccess()",'purchase.GivesAccess() && !global::Payment.Domain.Mut.On("W2")',"tura iz sigurne kupovine moze da se plati ponovo")
m("W3",A+"PaymentApi.cs","HasPurchasedAsync(","if (await _tokenReadRepository.ExistsAsync(userId, entityId))",'if (await _tokenReadRepository.ExistsAsync(userId, entityId) && !global::Payment.Domain.Mut.On("W3"))',"ugovor: obicno kupljena tura nije dostupna")
m("W4",A+"PaymentApi.cs","GetPurchasedEntityIdsAsync(","return boughtEntityIds",'return boughtEntityIds.Where(_ => !global::Payment.Domain.Mut.On("W4"))',"ugovor: lista kupljenih bez obicnih kupovina")
m("W5",A+"TopUpRequesting/TopUpRequestingService.cs","Task WithdrawRequestAsync","request.Withdraw(userId)",'request.Withdraw(global::Payment.Domain.Mut.On("W5") ? request.UserId : userId)',"bilo ko povlaci tudj zahtev")
m("W6",A+"DiscountManagement/DiscountManagementService.cs","Task EndDiscountEarlyAsync","discount.EndEarly(authorId, now)",'discount.EndEarly(global::Payment.Domain.Mut.On("W6") ? discount.AuthorId : authorId, now)',"bilo ko zavrsava tudj popust")
m("W7",A+"TourPurchasing/TourPurchasingQueries.cs","GetMyCartAsync(","cart.TotalPrice())",'global::Payment.Domain.Mut.On("W7") ? 0 : cart.TotalPrice())',"prikaz korpe: ukupna cena 0")
m("W8",A+"TourPurchasing/TourPurchasingQueries.cs","GetTourOfferAsync(","wallet?.AvailableBalance() ?? 0",'global::Payment.Domain.Mut.On("W8") ? 0 : wallet?.AvailableBalance() ?? 0',"ponuda: pogresno raspolozivo stanje")
# domain
guard("D1","Checkout/CartCheckout.cs","Pay(","cart.Items.Count == 0","placanje prazne korpe")
m("D2",D+"Checkout/CartCheckout.cs","Pay(","cart.TotalPrice() >",'cart.TotalPrice() + (global::Payment.Domain.Mut.On("D2") ? 1 : 0) >',"granica: tacno dovoljno EC se odbija")
m("D3",D+"Checkout/SafePurchaseCheckout.cs"," Buy(","purchase.FullPrice > buyer",'purchase.FullPrice + (global::Payment.Domain.Mut.On("D3") ? 1 : 0) > buyer',"granica: sigurna kupovina sa tacno dovoljno EC")
m("D4",D+"Wallets/Transaction.cs","void Reverse","TimeSpan.FromHours(24)",'TimeSpan.FromHours(global::Payment.Domain.Mut.On("D4") ? 1 : 24)',"granica: rok za storno 1h umesto 24h")
guard("D5","Discounts/Discount.cs","void Apply","percentage < 1 || percentage > 99","popust 0% ili 150%")
guard("D6","Discounts/Discount.cs","void Apply","period.Start < now","popust u proslosti")
guard("D7","Discounts/Discount.cs","void Apply","productIds.Count == 0","popust bez proizvoda")
for id,after,d in [("D8","public void Change(","bilo ko menja tudj popust"),("D9","void EnsureCanBeDeleted","bilo ko brise tudj popust"),("D10","void EndEarly","bilo ko prekida tudj popust")]:
    m(id,D+"Discounts/Discount.cs",after,"EnsureIsAuthor(authorId);",f'if (!global::Payment.Domain.Mut.On("{id}")) EnsureIsAuthor(authorId);',d)
m("D11",D+"Discounts/DiscountPlanning.cs","void Change(","EnsureNoOverlap(",'if (!global::Payment.Domain.Mut.On("D11")) EnsureNoOverlap(',"izmena popusta dozvoljava preklapanje")
m("D12",D+"Discounts/DiscountPlanning.cs","static void EnsureNoOverlap","other.Id != discount.Id",'(other.Id != discount.Id || global::Payment.Domain.Mut.On("D12"))',"izmena popusta se sudara sama sa sobom")
m("D13",D+"SafePurchases/SafePurchase.cs","bool IsExpiring","TimeSpan.FromHours(24)",'TimeSpan.FromHours(global::Payment.Domain.Mut.On("D13") ? 1 : 24)',"upozorenje 1h umesto 24h pre roka")
m("D14",D+"Sales/SalesCalculator.cs","IEnumerable<Transaction> Earnings","transaction.Kind == TransactionKind.Earning",'(transaction.Kind == TransactionKind.Earning || (global::Payment.Domain.Mut.On("D14") && transaction.Kind == TransactionKind.Purchase))',"autorove kupovine se broje kao prodaja")
m("D15",D+"Promotions/PromotionAdvisor.cs","static int CountSales","transaction.Kind == TransactionKind.Earning",'(transaction.Kind == TransactionKind.Earning || global::Payment.Domain.Mut.On("D15"))',"predlog promocije broji i kupovine")
(root/D/"Mut.cs").write_text('namespace Payment.Domain;\npublic static class Mut { private static readonly string? Id = System.Environment.GetEnvironmentVariable("MUT"); public static bool On(string id) => Id == id; }\n')
for id,f,after,old,new,desc in M:
    p=root/f; t=p.read_text(encoding="utf-8-sig")
    i=t.find(after); assert i>=0,(id,"after")
    j=t.find(old,i); assert j>=0,(id,"old")
    p.write_text(t[:j]+new+t[j+len(old):],encoding="utf-8",newline="")
(pathlib.Path(sys.argv[2])).write_text("\n".join(f"{x[0]}\t{x[5]}" for x in M)+"\n",encoding="utf-8")
print(len(M))
