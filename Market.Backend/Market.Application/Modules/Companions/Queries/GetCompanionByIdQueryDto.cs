using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Queries
{
    public sealed class GetCompanionByIdQueryDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string Relationship { get; set; } = string.Empty;
    }
}
