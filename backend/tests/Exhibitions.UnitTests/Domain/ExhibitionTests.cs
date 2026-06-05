using ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;
using ExhibitionPlatform.Modules.Exhibitions.Domain.Enums;
using ExhibitionPlatform.Modules.Exhibitions.Domain.Events;
using ExhibitionPlatform.SharedKernel.Exceptions;
using FluentAssertions;

namespace ExhibitionPlatform.Modules.Exhibitions.UnitTests.Domain;

public class ExhibitionTests
{
    private static Exhibition CreateValidExhibition() =>
        Exhibition.Create("canton-fair-2026", "Canton Fair 2026",
            "Largest trade fair in China.", "Furniture",
            "Canton Fair Complex", "Guangzhou, China",
            "Guangzhou", "China", "CN",
            new DateOnly(2026, 10, 15), new DateOnly(2026, 10, 20),
            Guid.NewGuid());

    [Fact]
    public void Create_SetsStatusToDraft()
    {
        var ex = CreateValidExhibition();
        ex.Status.Should().Be(ExhibitionStatus.Draft);
    }

    [Fact]
    public void Create_WhenEndDateBeforeStartDate_ThrowsDomainException()
    {
        var act = () => Exhibition.Create("slug", "title", "desc", "sector",
            "venue", "address", "city", "country", "CN",
            new DateOnly(2026, 10, 20), new DateOnly(2026, 10, 15),
            Guid.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("*End date*");
    }

    [Fact]
    public void Update_WhenPublished_RevertsStatusToDraft()
    {
        var ex = CreateValidExhibition();
        ex.Status = ExhibitionStatus.Published; // internal setter

        ex.Update("New Title", null, "desc", null, null, "Furniture",
            null, null, "venue", "address", "city", "country", "CN",
            null, null, null, null, null,
            new DateOnly(2026, 10, 15), new DateOnly(2026, 10, 20),
            null, null, null, null, false, Guid.NewGuid());

        ex.Status.Should().Be(ExhibitionStatus.Draft);
    }

    [Fact]
    public void Archive_WhenDraft_ThrowsDomainException()
    {
        var ex = CreateValidExhibition();
        var act = () => ex.Archive(Guid.NewGuid());
        act.Should().Throw<DomainException>().WithMessage("*draft*");
    }

    [Fact]
    public void Unarchive_WhenPublished_ThrowsDomainException()
    {
        var ex = CreateValidExhibition();
        ex.Status = ExhibitionStatus.Published;
        var act = () => ex.Unarchive(Guid.NewGuid());
        act.Should().Throw<DomainException>().WithMessage("*archived*");
    }

    [Fact]
    public void Archive_WhenPublished_RaisesExhibitionArchivedEvent()
    {
        var ex = CreateValidExhibition();
        ex.Status = ExhibitionStatus.Published;
        var adminId = Guid.NewGuid();

        ex.Archive(adminId);

        ex.DomainEvents.Should().ContainSingle()
          .Which.Should().BeOfType<ExhibitionArchived>()
          .Which.ArchivedBy.Should().Be(adminId);
    }

    [Fact]
    public void PackageRoomOption_WhenUnsupportedCurrency_ThrowsDomainException()
    {
        var act = () => PackageRoomOption.Create(Guid.NewGuid(),
            RoomType.Single, 1000m, "GBP", null);
        act.Should().Throw<DomainException>().WithMessage("*currency*");
    }

    [Fact]
    public void Enquiry_WhenNoUserIdAndNoGuestEmail_ThrowsDomainException()
    {
        var act = () => Enquiry.Create("Hello", EnquirySource.EnquireNow);
        act.Should().Throw<DomainException>().WithMessage("*email*");
    }
}
