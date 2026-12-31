# Ubacuje 28 kvarova (K01 do K28) u KOPIJU koda. Kvar je uključen samo kad je njegova oznaka
# u promenljivoj okruženja KVAR, pa se kod prevodi jednom, a testovi pokreću za svaki kvar posebno.
# Kopija se pravi iz grane social/blog-na-mapi, a skripta se pokreće iz njenog korena:
#   git archive social/blog-na-mapi backend .config | tar -x -C <kopija>
import io

R='backend/Modules/Social/'

def patch(path, pairs):
    p=R+path
    s=io.open(p,encoding='utf-8-sig',newline='').read().replace('\r\n','\n')
    for old,new in pairs:
        assert s.count(old)==1,(path,s.count(old),old)
        s=s.replace(old,new)
    io.open(p,'w',encoding='utf-8',newline='\n').write(s)
io.open(R+'Social.Domain/Kvar.cs','w',encoding='utf-8').write('''namespace Social.Domain;

public static class Kvar
{
    private static readonly string[] Izabrani = (Environment.GetEnvironmentVariable("KVAR") ?? "").Split(',');
    public static bool Je(string oznaka) => Izabrani.Contains(oznaka);
}
''')
D='Social.Domain/PreparedTourBlogs/PreparedTourBlog.cs'
patch(D,[
 ('if (!_sections.Any(section => section.HasContent()))','if (!Kvar.Je("K01") && !_sections.Any(section => section.HasContent()))'),
 ('if (Status != PreparedTourBlogStatus.Waiting)','if (!Kvar.Je("K03") && Status != PreparedTourBlogStatus.Waiting)'),
 ('        Status = PreparedTourBlogStatus.Published;\n','        if (!Kvar.Je("K04")) Status = PreparedTourBlogStatus.Published;\n'),
 ('        section.PlaceImage(address, position);','        section.PlaceImage(address, Kvar.Je("K05") ? section.Images.Count : position);'),
 ('if (position < 0 || position > section','if (Kvar.Je("K06") ? false : position < 0 || position > section'),
 ('        foreach (var section in _sections)\n        {\n            section.RemoveImage(address);','        foreach (var section in _sections)\n        {\n            if (!Kvar.Je("K07")) section.RemoveImage(address);'),
 ('        TakeOutImage(address);\n        UnassignedImages.Add(address);','        TakeOutImage(address);\n        if (!Kvar.Je("K08")) UnassignedImages.Add(address);'),
 ('if (!UnassignedImages.Contains(address) &&','if (!Kvar.Je("K09") && !UnassignedImages.Contains(address) &&'),
 ('        UnassignedImages.AddRange(addresses);','        if (Kvar.Je("K10")) UnassignedImages = [.. addresses]; else UnassignedImages.AddRange(addresses);'),
 ('        _sections.Remove(GetSection(keyPointId));','        if (Kvar.Je("K12")) UnassignedImages.AddRange(GetSection(keyPointId).Images);\n        _sections.Remove(GetSection(keyPointId));'),
 ('            ?? throw new DomainException("The key point is not in the blog.");','            ?? (Kvar.Je("K13") ? _sections[0] : throw new DomainException("The key point is not in the blog."));'),
 ('        EnsureWaiting();\n        EnsureHasTitle(title);','        EnsureWaiting();\n        if (!Kvar.Je("K14")) EnsureHasTitle(title);'),
])
patch('Social.Domain/PreparedTourBlogs/TourBlogSection.cs',[
 ('return Images.Count > 0 || Sentence is not null;','return Kvar.Je("K02") ? Images.Count > 0 : Images.Count > 0 || Sentence is not null;'),
 ('Sentence = string.IsNullOrWhiteSpace(sentence) ? null : sentence;','Sentence = !Kvar.Je("K11") && string.IsNullOrWhiteSpace(sentence) ? null : sentence;'),
 ('var publicLocation = IsPublic ?','var publicLocation = IsPublic || Kvar.Je("K15") ?'),
])
patch('Social.Domain/Blogs/Blog.cs',[
 ('if (string.IsNullOrWhiteSpace(description) && _sections.Count == 0)','if (string.IsNullOrWhiteSpace(description) && (Kvar.Je("K16") || _sections.Count == 0))'),
])
patch('Social.Application/TourBlogPreparation/TourBlogPreparationService.cs',[
 ('using Social.Domain.Blogs;','using Social.Domain;\nusing Social.Domain.Blogs;'),
 ('if (stored.AuthorId != authorId)','if (!Kvar.Je("K17") && stored.AuthorId != authorId)'),
 ('        _preparedBlogRepository.Add(preparedBlog);','        if (!Kvar.Je("K18")) _preparedBlogRepository.Add(preparedBlog);'),
 ('        _blogRepository.Add(blog);','        if (!Kvar.Je("K19")) _blogRepository.Add(blog);'),
 ('                keyPoint.IsPublic))','                keyPoint.IsPublic || Kvar.Je("K20")))'),
])
patch('Social.Application/TourBlogPreparation/TourBlogPreparationQueries.cs',[
 ('using Social.Domain.PreparedTourBlogs;','using Social.Domain;\nusing Social.Domain.PreparedTourBlogs;'),
 ('if (stored.AuthorId != authorId)','if (!Kvar.Je("K21") && stored.AuthorId != authorId)'),
 ('.Where(execution => !publishedExecutionIds','.Where(execution => Kvar.Je("K22") || !publishedExecutionIds'),
 ('execution.TourName, PreparedTourBlogStatus.Waiting, [], sections);','execution.TourName, PreparedTourBlogStatus.Waiting, [], Kvar.Je("K24") ? [] : sections);'),
])
patch('Social.Infrastructure/Persistence/PreparedTourBlogs/PreparedTourBlogReadRepository.cs',[
 ('using Social.Domain.PreparedTourBlogs;','using Social.Domain;\nusing Social.Domain.PreparedTourBlogs;'),
 ('        return _dbContext.PreparedTourBlogs\n            .Where(blog => blog.AuthorId == authorId && blog.Status','        var bezStatusa = Kvar.Je("K23");\n        return _dbContext.PreparedTourBlogs\n            .Where(blog => blog.AuthorId == authorId && (bezStatusa || blog.Status'),
 ('== PreparedTourBlogStatus.Published)','== PreparedTourBlogStatus.Published))'),
 ('        return _dbContext.PreparedTourBlogs\n            .Where(blog => blog.TourExecutionId','        var znak = Kvar.Je("K25") ? -1 : 1;\n        return _dbContext.PreparedTourBlogs\n            .Where(blog => blog.TourExecutionId'),
 ('.OrderBy(section => section.Order)','.OrderBy(section => section.Order * znak)'),
])
patch('Social.Infrastructure/Persistence/Blogs/BlogReadRepository.cs',[
 ('using Social.Domain.Blogs;','using Social.Domain;\nusing Social.Domain.Blogs;'),
 ('        return (sections ?? [])\n','        if (Kvar.Je("K26")) sections = (sections ?? []).Reverse();\n        return (Kvar.Je("K27") ? sections! : sections ?? [])\n'),
])
patch('Social.Infrastructure/Images/SocialImageUsage.cs',[
 ('using Shared.Infrastructure.Images;','using Shared.Infrastructure.Images;\nusing Social.Domain;'),
 ('            .Concat(preparedSectionImages)\n','            .Concat(Kvar.Je("K28") ? [] : preparedSectionImages)\n'),
])
print('ok')
