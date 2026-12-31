// Prototip iz analize, nije deo projekta. Naziv testa je oznaka kvara koji hvata (vidi analiza-testova-bloga.md).
using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Blogs;
using Social.Domain.PreparedTourBlogs;
using Xunit;

namespace Social.Tests.Proba;

public class ProbaPravila
{
    private static readonly Guid Trg = Guid.NewGuid();
    private static readonly Guid Kej = Guid.NewGuid();

    private static PreparedTourBlog Blog()
    {
        var blog = new PreparedTourBlog(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Tura",
        [
            new TourBlogSection(Trg, 1, "Trg", new KeyPointLocation(45.1, 19.1), true),
            new TourBlogSection(Kej, 2, "Kej", new KeyPointLocation(45.2, 19.2), true)
        ]);
        blog.AddImages(["a", "b"]);
        return blog;
    }

    // Slika stavljena na prvo mesto ide ispred ranije slike.
    [Fact]
    public void K05()
    {
        var blog = Blog();
        blog.PlaceImage("a", Trg, 0);
        blog.PlaceImage("b", Trg, 0);
        blog.Sections[0].Images.Should().Equal("b", "a");
    }

    // Mesto izvan odeljka odbija domen, a ne opšta greška servera.
    [Fact]
    public void K06()
    {
        var blog = Blog();
        var placing = () => blog.PlaceImage("a", Trg, 5);
        placing.Should().Throw<DomainException>();
    }

    // Slika premeštena na drugu tačku nestaje sa stare.
    [Fact]
    public void K07()
    {
        var blog = Blog();
        blog.PlaceImage("a", Trg, 0);
        blog.PlaceImage("a", Kej, 0);
        blog.Sections[0].Images.Should().BeEmpty();
        blog.Sections[1].Images.Should().Equal("a");
    }

    // Slika skinuta sa tačke vraća se među neraspoređene.
    [Fact]
    public void K08()
    {
        var blog = Blog();
        blog.PlaceImage("a", Trg, 0);
        blog.UnplaceImage("a");
        blog.UnassignedImages.Should().Equal("b", "a");
    }

    // Na tačku ne može da se stavi adresa slike koju blog nema.
    [Fact]
    public void K09()
    {
        var blog = Blog();
        var placing = () => blog.PlaceImage("https://nepoznato.example/x.jpg", Trg, 0);
        placing.Should().Throw<DomainException>();
    }

    // Nove slike se dodaju na postojeće.
    [Fact]
    public void K10()
    {
        var blog = Blog();
        blog.AddImages(["c"]);
        blog.UnassignedImages.Should().Equal("a", "b", "c");
    }

    // Rečenica od samih razmaka nije sadržaj bloga.
    [Fact]
    public void K11()
    {
        var blog = Blog();
        blog.WriteSentence(Trg, "   ");
        var publishing = () => blog.Publish();
        publishing.Should().Throw<DomainException>();
    }

    // Naslov ne može da bude prazan.
    [Fact]
    public void K14()
    {
        var blog = Blog();
        var renaming = () => blog.Rename("  ");
        renaming.Should().Throw<DomainException>();
    }
}
