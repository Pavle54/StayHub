using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Companions
{
    public class CompanionEntity:BaseEntity
    {
        public int GuestId { get; set; }
        public MarketUserEntity? Guest { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string Relationship { get; set; }=string.Empty;

        public static class Constraints
        {
            public const int FirstNameMaxLength = 50;
            public const int LastNameMaxLength = 50;
            public const int RelationshipMaxLength = 50;
        }
    }
    
}
