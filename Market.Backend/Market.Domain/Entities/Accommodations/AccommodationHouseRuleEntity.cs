using Market.Domain.Common;

namespace Market.Domain.Entities.Accommodations;

public enum HouseRuleKind { Smoking = 1, Pets, Parties, QuietHours, Children }
public enum HouseRuleDecision { Allowed = 1, NotAllowed, OnRequest }

public sealed class AccommodationHouseRuleEntity : BaseEntity
{
    public const int NoteMaxLength = 300;

    public int AccommodationId { get; set; }
    public HouseRuleKind RuleKind { get; set; }
    public HouseRuleDecision Decision { get; set; }
    public string? GuestNote { get; set; }
}
