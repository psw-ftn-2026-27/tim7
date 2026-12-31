"""Ugradjuje 27 prekidaca za mutacije u modul Payment (kod sa commit-a 5616be6).

Pokretati SAMO u odvojenoj kopiji repozitorijuma (git worktree), iz direktorijuma
backend/Modules/Payment. Posle jednog build-a svako pokretanje testova ukljucuje jednu
mutaciju kroz promenljivu okruzenja, na primer MUT=M19 dotnet test --no-build.
Za paralelna pokretanja svakom dati svoju bazu kroz EXPLORER_TEST_DATABASE.
"""
import io
def sub(f,pairs):
    s=io.open(f,encoding='utf-8-sig',newline='').read().replace('\r\n','\n')
    for a,b,*n in pairs:
        c=s.count(a); want=n[0] if n else 1
        assert c==want,(f,a,c)
        s=s.replace(a,b)
    io.open(f,'w',encoding='utf-8',newline='\n').write(s)
io.open('Payment.Domain/Mut.cs','w').write('namespace Payment.Domain;\npublic static class Mut { private static readonly string? Id = System.Environment.GetEnvironmentVariable("MUT"); public static bool On(string id) => Id == id; }\n')
D='Payment.Domain/';A='Payment.Application/'
sub(D+'Promotions/PromotionAdvisor.cs',[
 ('public const int Percentage = 50;','public static int Percentage => Mut.On("M04") ? 40 : 50;'),
 ('now.AddDays(LengthInDays)','now.AddDays(Mut.On("M03") ? 7 : LengthInDays)'),
 ('.Take(MaxSuggestedProducts)','.Take(Mut.On("M01") ? 4 : MaxSuggestedProducts)'),
 ('OrderByDescending(candidate => candidate.Price)','OrderByDescending(candidate => Mut.On("M02") ? -candidate.Price : candidate.Price)'),
 ('transaction.Kind == TransactionKind.Earning','(Mut.On("M05") || transaction.Kind == TransactionKind.Earning)'),
 ('salesPeriod.Contains(transaction.CreatedAt)','(Mut.On("M06") || salesPeriod.Contains(transaction.CreatedAt))')])
sub(D+'Sales/SalesCalculator.cs',[
 ('            .Select(token => token.UserId)\n            .Distinct()','            .Select(token => Mut.On("M07") ? token.Id : token.UserId)\n            .Distinct()'),
 ('product.EntityId == sale.EntityId','(Mut.On("M08") || product.EntityId == sale.EntityId)'),
 ('transaction.Kind == TransactionKind.Earning','Mut.On("M10") || transaction.Kind == TransactionKind.Earning')])
sub(D+'Sales/SalesPeriod.cs',[('day <= End;','(Mut.On("M09") ? day < End : day <= End);')])
sub(D+'Discounts/Discount.cs',[
 ('if (authorId != AuthorId)','if (!Mut.On("M11") && authorId != AuthorId)'),
 ('if (productIds.Count == 0)','if (!Mut.On("M12") && productIds.Count == 0)'),
 ('percentage > 99','percentage > (Mut.On("M13") ? 100 : 99)'),
 ('if (period.Start < now)','if (!Mut.On("M14") && period.Start < now)')])
sub(D+'Discounts/DiscountPeriod.cs',[('if (end > start.AddDays(MaxLengthInDays))','if (Mut.On("M15") ? end >= start.AddDays(MaxLengthInDays) : end > start.AddDays(MaxLengthInDays))')])
sub(D+'Discounts/DiscountPlanning.cs',[
 ('other.Id != discount.Id','Mut.On("M16") || other.Id != discount.Id'),
 ('discounted.EntityId == product.EntityId','Mut.On("M17") || discounted.EntityId == product.EntityId'),
 ('percentage, period, now);\n        EnsureNoOverlap(discount, otherDiscounts);\n    }','percentage, period, now);\n        if (!Mut.On("M18")) EnsureNoOverlap(discount, otherDiscounts);\n    }')])
sub(A+'PromotionSuggesting/PromotionSuggestingService.cs',[
 ('using Payment.Domain.Discounts;','using Payment.Domain;\nusing Payment.Domain.Discounts;'),
 ('await _discountJobScheduler.ScheduleStartAsync','if (!Mut.On("M20")) await _discountJobScheduler.ScheduleStartAsync'),
 ('await _discountJobScheduler.ScheduleEndAsync','if (!Mut.On("M20")) await _discountJobScheduler.ScheduleEndAsync'),
 ('await _unitOfWork','if (!Mut.On("M19")) await _unitOfWork')])
f=A+'DiscountManagement/DiscountManagementService.cs'
s=io.open(f,encoding='utf-8-sig',newline='').read().replace('\r\n','\n')
s=s.replace('using Payment.Domain.Discounts;','using Payment.Domain;\nusing Payment.Domain.Discounts;')
p=s.split('    public async Task')
assert len(p)==5
sv='await _unitOfWork.SaveChangesAsync()'
for i,m in ((1,'M21'),(2,'M22'),(4,'M26')):
    assert p[i].count(sv)==1; p[i]=p[i].replace(sv,'if (!Mut.On("%s")) '%m+sv)
p[1]=p[1].replace('await _discountJobScheduler.ScheduleStart','if (!Mut.On("M24")) await _discountJobScheduler.ScheduleStart')
p[3]=p[3].replace('_discountRepository.Remove','if (!Mut.On("M23")) _discountRepository.Remove')
s='    public async Task'.join(p)
io.open(f,'w',encoding='utf-8',newline='\n').write(s)
sub(A+'PromotionSuggesting/PromotionSuggestingQueries.cs',[
 ('using Payment.Domain.Sales;','using Payment.Domain.Sales;\nusing Payment.Domain;'),
 ('tour.Amount.GetValueOrDefault()','Mut.On("M25") ? 1 : tour.Amount.GetValueOrDefault()')])
sub(A+'SalesAnalytics/SalesAnalyticsQueries.cs',[
 ('using Payment.Domain.Sales;','using Payment.Domain;\nusing Payment.Domain.Sales;'),
 ('transactions, tokens, discounts);','transactions, tokens, Mut.On("M27") ? [] : discounts);')])
