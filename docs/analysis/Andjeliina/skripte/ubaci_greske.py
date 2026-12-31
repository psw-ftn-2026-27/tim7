import sys
B=sys.argv[1]+'/backend/'
E=B+'Modules/Exploration/Exploration.'
open(B+'Shared/Shared.Domain/Mut.cs','w').write('''namespace Shared.Domain;
public static class Mut
{
    private static readonly string[] Active = (System.Environment.GetEnvironmentVariable("MUT") ?? "").Split(',');
    public static bool On(string id) => Active.Contains(id);
}
''')
M='Shared.Domain.Mut.On("%s")'
def r(f,a,b,*ids):
    p=E+f; s=open(p,encoding='utf-8-sig').read()
    assert s.count(a)==1,(f,a,s.count(a))
    for i,x in enumerate(ids): b=b.replace('@%d'%i, M%x)
    open(p,'w',encoding='utf-8').write(s.replace(a,b))
P='Domain/Postcards/'
r(P+'PostcardMaker.cs','execution.TouristId == touristId','(@0 || execution.TouristId == touristId)','maker-tourist')
r(P+'PostcardMaker.cs','execution.TourId == tour.Id','(@0 || execution.TourId == tour.Id)','maker-tour')
r(P+'PostcardMaker.cs','if (!hasCompleted)','if (!hasCompleted && !@0)','maker-completed')
r(P+'PostcardMaker.cs','photo ?? keyPoint.Image','(@0 ? null : photo) ?? keyPoint.Image','maker-photo-ignored')
r(P+'PostcardMaker.cs','selection is null','selection is null || @0','maker-selection-ignored')
r(P+'PostcardMaker.cs','excerpt, message);','excerpt, @0 ? null : message);','maker-message-lost')
r(P+'Excerpt.cs','StringComparison.Ordinal)','@0 ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)','excerpt-ignorecase')
r(P+'Excerpt.cs','if (!story.Contains','if (!@0 && !story.Contains','excerpt-contains')
r(P+'Excerpt.cs','if (selection.Length > MaximumLength)','if (@0 ? selection.Length >= MaximumLength : selection.Length > MaximumLength)','excerpt-boundary')
r(P+'Excerpt.cs','char.IsHighSurrogate','!@0 && char.IsHighSurrogate','excerpt-emoji')
r(P+'Postcard.cs','if (message?.Length > MaximumMessageLength)','if (@0 ? message?.Length >= MaximumMessageLength : message?.Length > MaximumMessageLength)','message-boundary')
r(P+'Postcard.cs','OpenedAt is not null || viewerId == TouristId','(OpenedAt is not null && !@0) || (viewerId == TouristId && !@1)','open-overwrite','open-own')
r(P+'StatisticsPeriod.cs','return Start <= day && day <= End;','return (@0 ? Start < day : Start <= day) && (@1 ? day < End : day <= End);','period-start-excl','period-end-excl')
r(P+'StatisticsPeriod.cs','(7 - (int)Start.DayOfWeek) % 7','@0 ? 7 - (int)Start.DayOfWeek : (7 - (int)Start.DayOfWeek) % 7','weeks-sunday-start')
r(P+'StatisticsPeriod.cs','daysUntilSunday = 6;','daysUntilSunday = @0 ? 7 : 6;','weeks-8-days')
r(P+'StatisticsPeriod.cs','> daysUntilSunday)','> daysUntilSunday - (@0 ? 1 : 0))','weeks-end-on-sunday')
r(P+'PostcardStatisticsCalculator.cs','.GroupBy(postcard => postcard.KeyPointId)','.GroupBy(postcard => @0 ? (object)postcard.KeyPointName : postcard.KeyPointId)','top-group-by-name')
r(P+'PostcardStatisticsCalculator.cs','.ThenBy(keyPoint => keyPoint.KeyPointName)','.ThenBy(keyPoint => @0 ? "" : keyPoint.KeyPointName)','top-tie')
r('Domain/TourExecutions/TourExecutionStarter.cs','postcard.TouristId != touristId','(@0 || postcard.TouristId != touristId)','start-own-postcard')
R='Infrastructure/Persistence/Postcards/PostcardReadRepository.cs'
r(R,'''        return _dbContext.Postcards
            .Where(postcard => postcard.TouristId == touristId)
            .OrderByDescending(''','''        var all = @1;
        var mine = _dbContext.Postcards.Where(postcard => all || postcard.TouristId == touristId);
        return (@0 ? mine.OrderBy(postcard => postcard.CreatedAt) : mine.OrderByDescending(postcard => postcard.CreatedAt))
            .OrderByDescendingX(''','mine-order','mine-everyones')
p=E+R; s=open(p,encoding='utf-8').read()
s=s.replace('\n            .OrderByDescendingX(postcard => postcard.CreatedAt)',''); 
s=s.replace('        return _dbContext.Postcards\n            .Where(postcard => postcard.Id == id)','        var anyStatus = Shared.Domain.Mut.On("link-unpublished");\n        return _dbContext.Postcards\n            .Where(postcard => postcard.Id == id)')
assert 'tour.Status == TourStatus.Published' in s and 'anyStatus =' in s
s=s.replace('tour.Status == TourStatus.Published','(anyStatus || tour.Status == TourStatus.Published)')
open(p,'w',encoding='utf-8').write(s)
r('Infrastructure/Images/ExplorationImageUsage.cs','.Concat(postcardImages)','.Concat(@0 ? [] : postcardImages)','cleanup-forgets-postcards')
r('Application/PostcardSending/PostcardSendingQueries.cs','        _postcardMaker.EnsureCanMake(','        if (!@0) _postcardMaker.EnsureCanMake(','draft-without-completion')
r('Application/PostcardSending/PostcardSendingService.cs','photo is null ? null','photo is null || @0 ? null','service-photo-dropped')
r('Application/PostcardAnalytics/PostcardAnalyticsQueries.cs','tour.AuthorId != authorId','(tour.AuthorId != authorId && !@0)','stats-foreign-author')
r('Api/PostcardSendingController.cs','if (file is null)','if (file is null || @0)','api-photo-dropped')
