using ExhibitionPlatform.Modules.Exhibitions.Domain.Enums;
using ExhibitionPlatform.SharedKernel.Entities;
using ExhibitionPlatform.SharedKernel.Exceptions;

namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class PackageRoomOption : BaseEntity
{
    public Guid PackageId { get; private set; }
    public RoomType RoomType { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!;
    public int? Capacity { get; private set; }
    public int BookedCount { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public int? SpotsLeft => Capacity.HasValue ? Math.Max(0, Capacity.Value - BookedCount) : null;
    public bool HasAvailability => !Capacity.HasValue || BookedCount < Capacity.Value;

    private PackageRoomOption() { }

    public static PackageRoomOption Create(
        Guid packageId, RoomType roomType, decimal amount, string currency, int? capacity)
    {
        if (amount < 0) throw new DomainException("Amount cannot be negative.");
        if (!new[] { "INR", "USD", "EUR" }.Contains(currency))
            throw new DomainException($"Unsupported currency: {currency}.");
        return new PackageRoomOption
        {
            PackageId = packageId, RoomType = roomType,
            Amount = amount, Currency = currency, Capacity = capacity
        };
    }

    public void DecrementCapacity(int count)
    {
        if (Capacity.HasValue && BookedCount + count > Capacity.Value)
            throw new DomainException("Insufficient capacity.");
        BookedCount += count;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(decimal amount, string currency, int? capacity)
    {
        Amount = amount; Currency = currency; Capacity = capacity;
        UpdatedAt = DateTime.UtcNow;
    }
}
